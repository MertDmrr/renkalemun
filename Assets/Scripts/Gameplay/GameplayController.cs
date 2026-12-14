using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Renkalemun
{
    public enum Phase
    {
        Story,
        Intro,
        Placement,
        Painting,
        Evaluating,
        Result
    }

    /// <summary>
    /// Oyun sahnesinin beyni: bolumu yukler, yerlestirme ve boyama girdilerini isler,
    /// sure dolunca ya da "Hazirim" denince Baykus Bilge'nin aramasini oynatir, kamuflaji puanlar, ilerlemeyi kaydeder.
    /// Arayuzdeki butonlar buradaki public metodlara baglidir (Inspector > OnClick).
    /// </summary>
    public class GameplayController : MonoBehaviour
    {
        [Header("Sahne baglantilari")]
        public PaintingCanvas paintingCanvas;
        public PaintableCharacter character;
        public CameraZoom cameraZoom;
        public GameHUD hud;
        public SpriteRenderer wall;
        public SpriteRenderer frame;
        public SpriteRenderer brushCursor;
        public SpriteRenderer colorDot;
        [Tooltip("Degerlendirmede tablo uzerinde gezen buyutec")]
        public SpriteRenderer searchLens;

        [Header("Bu sahnenin bolumu")]
        [Tooltip("Bu sahne hangi bolumu oynatir. Bos ise menude secilen bolum oynanir (Game sablon sahnesindeki gibi).")]
        public LevelData sceneLevel;
        [Tooltip("Acikken duvar gorseli, cerceve gorseli ve Renk'in baslangic yeri/boyu sahnede biraktigin gibi kalir. Kapaliyken kod yerlestirir.")]
        public bool useSceneLayout = true;
        [Tooltip("Bu sahnede calacak muzik (VarlikKutuphanesi > Muzikler listesindeki ad: menu, game, story)")]
        public string music = "game";

        [Header("Tablo yerlesimi")]
        [Tooltip("Tablonun sigacagi en buyuk alan (dunya birimi). Tablonun yerini sahnede Galeri/Tablo nesnesini tasiyarak degistirebilirsin.")]
        public Vector2 paintingWorldSize = new Vector2(10.5f, 6.125f);
        public float frameWorldBorder = 0.38f;
        [Tooltip("Buyutecin dunya birimindeki capi")]
        public float lensWorldSize = 1.9f;

        [Header("Sahneler")]
        public string menuSceneName = "MainMenu";

        LevelData level;
        LevelData fallbackLevel;
        Vector3 sceneCharacterPos;
        float sceneCharacterScale = 1f;
        int levelIndex;
        int levelCount;
        Phase phase;
        bool paused;
        PaintTool tool;
        PaintTool lastBrush;
        PaintTool lastColoring;
        readonly Dictionary<PaintTool, float> toolSize = new Dictionary<PaintTool, float>();
        readonly Dictionary<PaintTool, float> toolOpacity = new Dictionary<PaintTool, float>();
        int pencil;
        Color32 customColor = new Color32(255, 255, 255, 255);
        bool hasCustom;
        float tone;
        float timeLeft;
        int eyedropperUses;
        int lastTick;
        bool detailsVisible = true;
        bool warnedTime;
        bool evaluating;
        float brushSfxTime;
        float lastZoomShown = -1f;

        bool dragging;
        Vector2 dragOffset;
        bool stroking;
        Vector2 lastStroke;
        bool panning;
        Vector2 lastPan;
        float lastScrollTime;
        int lastW, lastH;

        static GameSettings S => GameSettings.I;

        public Phase CurrentPhase => phase;
        public LevelData Level => level;
        public int LevelIndex => levelIndex;
        public PaintTool Tool => tool;
        public Color32 BaseColor => pencil == GameHUD.CustomPencil ? customColor : Palette.Get(pencil);
        public Color32 CurrentColor => Palette.Adjust(BaseColor, tone);
        PaintTool SettingsTool => ToolInfo.IsBrush(tool) ? tool : lastBrush;

        /// <summary>Sahnede duzenlenmis yerlesim bu bolum icin kullaniliyor mu?</summary>
        bool SceneLayoutFor(LevelData lv)
        {
            return useSceneLayout && sceneLevel != null && lv == sceneLevel;
        }

        void Awake()
        {
            if (character != null)
            {
                sceneCharacterPos = character.transform.position;
                sceneCharacterScale = Mathf.Abs(character.transform.localScale.x);
            }
        }

        void Start()
        {
            Time.timeScale = 1f;
            AudioManager.PlayMusic(string.IsNullOrEmpty(music) ? "game" : music);
            if (hud == null) hud = FindAnyObjectByType<GameHUD>();
            if (hud == null) hud = GameHUD.CreateRuntime(this);
            hud.Init(this);
            UIFactory.EnsureEventSystem();

            var lib = AssetLibrary.I;
            if (brushCursor != null)
            {
                if (lib.ring != null) brushCursor.sprite = lib.ring;
                else if (brushCursor.sprite == null) brushCursor.sprite = ProceduralArt.RingSprite();
                brushCursor.sortingOrder = 50;
                brushCursor.enabled = false;
            }
            if (colorDot == null)
            {
                colorDot = new GameObject("RenkNoktasi").AddComponent<SpriteRenderer>();
                colorDot.sprite = lib.dot != null ? lib.dot : ProceduralArt.DotSprite();
            }
            colorDot.sortingOrder = 51;
            colorDot.enabled = false;
            if (searchLens != null)
            {
                searchLens.sortingOrder = 60;
                searchLens.enabled = false;
            }
            bool authored = useSceneLayout && sceneLevel != null;
            if (wall != null)
            {
                if (lib.galleryWall != null && (!authored || wall.sprite == null)) wall.sprite = lib.galleryWall;
                wall.sortingOrder = -20;
            }
            character.SetSortingOrder(10);

            int start = GameSession.SelectedLevel;
            var db = LevelDatabase.Instance;
            if (sceneLevel != null && db != null)
            {
                int idx = db.levels.IndexOf(sceneLevel);
                if (idx >= 0) start = idx;
            }
            LoadLevel(start);
        }

        LevelData Fallback()
        {
            if (fallbackLevel == null)
            {
                fallbackLevel = ScriptableObject.CreateInstance<LevelData>();
                fallbackLevel.levelName = "Renkli Köy";
                fallbackLevel.description = "Tablodaki renklere bürün, Ebe seni fark etmesin!";
                fallbackLevel.painting = ProceduralArt.TestPainting();
                fallbackLevel.timeLimit = 120f;
                fallbackLevel.passThreshold = 0.6f;
                fallbackLevel.difficulty = 1;
                fallbackLevel.characterScale = 0.85f;
            }
            return fallbackLevel;
        }

        // ================================================================== bolum akisi

        void LoadLevel(int index)
        {
            StopAllCoroutines();
            evaluating = false;
            paused = false;
            Time.timeScale = 1f;
            stroking = dragging = panning = false;
            if (searchLens != null) searchLens.enabled = false;

            LevelDatabase db = LevelDatabase.Instance;
            levelCount = db != null ? db.Count : 0;
            if (levelCount > 0)
            {
                levelIndex = Mathf.Clamp(index, 0, levelCount - 1);
                level = db.Get(levelIndex);
            }
            else
            {
                levelIndex = 0;
                levelCount = 1;
                level = Fallback();
            }
            GameSession.SelectedLevel = levelIndex;
            SaveSystem.EnsureSize(SaveSystem.Current, levelCount);

            Texture2D tex = level.painting != null ? level.painting : Fallback().painting;
            paintingCanvas.SetPainting(tex, paintingWorldSize);
            Bounds pb = paintingCanvas.WorldBounds;

            bool layout = SceneLayoutFor(level);
            if (frame != null)
            {
                Sprite fs = AssetLibrary.I.frame;
                if (!layout || frame.sprite == null) frame.sprite = fs != null ? fs : ProceduralArt.FrameSprite(frameWorldBorder);
                frame.drawMode = SpriteDrawMode.Sliced;
                frame.size = new Vector2(pb.size.x + frameWorldBorder * 2f, pb.size.y + frameWorldBorder * 2f);
                frame.transform.position = new Vector3(pb.center.x, pb.center.y, 0.1f);
                frame.sortingOrder = -5;
            }
            if (!layout && wall != null && wall.sprite != null)
            {
                Vector2 ws = wall.sprite.bounds.size;
                float s = Mathf.Max(34f / ws.x, 20f / ws.y);
                wall.transform.localScale = new Vector3(s, s, 1f);
                wall.transform.position = new Vector3(pb.center.x, pb.center.y + 1.2f, 0.5f);
            }

            character.transform.rotation = Quaternion.identity;
            character.transform.localScale = Vector3.one * (layout ? sceneCharacterScale : level.characterScale);
            character.SetPose(0);
            character.Highlight = false;
            character.HeatmapVisible = false;
            detailsVisible = true;
            character.DetailsVisible = true;
            character.transform.position = layout ? new Vector3(sceneCharacterPos.x, sceneCharacterPos.y, 0f) : new Vector3(pb.center.x, pb.center.y, 0f);
            ClampCharacter();

            timeLeft = level.timeLimit;
            eyedropperUses = 0;
            warnedTime = false;
            lastTick = -1;
            pencil = Mathf.Clamp(S.startPencil, 0, Mathf.Max(0, Palette.Count - 1));
            hasCustom = false;
            tone = 0f;
            tool = S.startTool;
            lastBrush = ToolInfo.IsBrush(tool) ? tool : PaintTool.KeceliKalem;
            lastColoring = ToolInfo.IsColoring(tool) ? tool : PaintTool.KeceliKalem;
            foreach (PaintTool t in ToolInfo.All)
            {
                toolSize[t] = ToolInfo.DefaultSize(t);
                toolOpacity[t] = ToolInfo.DefaultOpacity(t);
            }

            lastW = Screen.width;
            lastH = Screen.height;
            cameraZoom.Frame(pb, hud.PlayAreaScreenRect(false), frameWorldBorder + 0.1f, true);

            hud.SetLevelTitle("Bölüm " + (levelIndex + 1) + ": " + level.levelName, level.passThreshold);
            hud.SetTime(timeLeft);
            RefreshTool();
            RefreshColor();
            hud.SetUndo(false, false);
            hud.SetDetails(true);
            hud.SetPose(0);

            var prof = SaveSystem.Current;
            if (levelIndex == 0 && (prof.storyFlags & SaveSystem.StoryIntro) == 0 && S.introStory != null)
            {
                phase = Phase.Story;
                hud.ShowStory(S.introStory, () =>
                {
                    prof.storyFlags |= SaveSystem.StoryIntro;
                    SaveSystem.Save();
                    ShowIntroCard();
                });
            }
            else if (levelIndex == 1 && (prof.storyFlags & SaveSystem.StoryGallery) == 0 && S.galleryStory != null)
            {
                phase = Phase.Story;
                hud.ShowStory(S.galleryStory, () =>
                {
                    prof.storyFlags |= SaveSystem.StoryGallery;
                    SaveSystem.Save();
                    ShowIntroCard();
                });
            }
            else ShowIntroCard();

            StartCoroutine(ReframeNextFrame());
        }

        void ShowIntroCard()
        {
            phase = Phase.Intro;
            hud.ShowIntro(level, levelIndex, levelCount);
        }

        IEnumerator ReframeNextFrame()
        {
            yield return null;
            Reframe(true);
        }

        void Reframe(bool snap)
        {
            bool resultLayout = phase == Phase.Evaluating || phase == Phase.Result;
            cameraZoom.Frame(paintingCanvas.WorldBounds, hud.PlayAreaScreenRect(resultLayout), frameWorldBorder + 0.1f, snap);
        }

        public void BeginLevel()
        {
            if (phase != Phase.Intro) return;
            phase = Phase.Placement;
            hud.ShowPlacement();
        }

        public void SetPose(int pose)
        {
            if (phase != Phase.Placement) return;
            character.SetPose(pose);
            ClampCharacter();
            hud.SetPose(pose);
            AudioManager.Sfx("pick", 0.4f);
        }

        public void RotateLeft()
        {
            Rotate(15f);
        }

        public void RotateRight()
        {
            Rotate(-15f);
        }

        void Rotate(float deg)
        {
            if (phase != Phase.Placement) return;
            character.transform.Rotate(0f, 0f, deg);
            ClampCharacter();
        }

        public void Flip()
        {
            if (phase != Phase.Placement) return;
            Vector3 s = character.transform.localScale;
            s.x = -s.x;
            character.transform.localScale = s;
            ClampCharacter();
        }

        public void StartPainting()
        {
            if (phase != Phase.Placement) return;
            dragging = false;
            phase = Phase.Painting;
            timeLeft = level.timeLimit;
            hud.ShowPainting();
            hud.SetTime(timeLeft);
            hud.SetUndo(false, false);
            character.Highlight = false;
            RefreshTool();
            RefreshColor();
            hud.Toast("Kalemini seç ve boya! Süre işliyor.");
            AudioManager.Sfx("whoosh", 0.5f);
        }

        public void Ready()
        {
            if (phase != Phase.Painting || evaluating) return;
            StartCoroutine(EvaluateRoutine());
        }

        IEnumerator EvaluateRoutine()
        {
            evaluating = true;
            phase = Phase.Evaluating;
            stroking = dragging = panning = false;
            HideCursor();
            character.DetailsVisible = false;
            character.Highlight = false;
            hud.ShowEvaluating();
            AudioManager.Sfx("search");
            Reframe(false);
            // once "Baykus ariyor" seridi ekrana gelsin, sonra hesap yapilsin (hesap bir an surebilir)
            yield return null;

            CamoResult r = CamoScorer.Evaluate(character, paintingCanvas);
            bool passed = r.camo >= level.passThreshold;
            int stars = passed ? CamoScorer.Stars(r.camo, level.passThreshold) : 0;

            yield return SearchAnimation(r, passed);

            character.ShowHeatmap(r.pixelScores);
            ScoreBreakdown s = CalcScore(r, passed);

            var prof = SaveSystem.Current;
            SaveSystem.EnsureSize(prof, levelCount);
            bool record = false;
            if (passed)
            {
                if (s.total > prof.bestScores[levelIndex])
                {
                    record = prof.bestScores[levelIndex] > 0;
                    prof.bestScores[levelIndex] = s.total;
                }
                if (stars > prof.stars[levelIndex]) prof.stars[levelIndex] = stars;
                if (r.camo > prof.bestCamo[levelIndex]) prof.bestCamo[levelIndex] = r.camo;
                prof.unlocked = Mathf.Max(prof.unlocked, Mathf.Min(levelCount, levelIndex + 2));
            }
            prof.levelsPlayed++;

            var info = new LevelResultInfo
            {
                levelIndex = levelIndex,
                levelCount = levelCount,
                passed = passed,
                camo = r.camo,
                complexity = r.complexity,
                timeUsedRatio = 1f - Mathf.Clamp01(timeLeft / Mathf.Max(1f, level.timeLimit)),
                eyedropperUses = eyedropperUses,
                stars = stars,
                pose = character.Pose
            };
            int quest = DailyQuest.TryComplete(prof, info);
            List<BadgeDef> badges = Badges.Evaluate(prof, info);
            SaveSystem.Save();

            phase = Phase.Result;
            evaluating = false;
            if (searchLens != null) searchLens.enabled = false;
            var view = new ResultView
            {
                camo = r,
                score = s,
                passed = passed,
                stars = stars,
                level = level,
                hasNext = levelIndex + 1 < levelCount,
                isLast = passed && levelIndex == levelCount - 1 && levelCount > 1,
                newRecord = record,
                questDone = quest > 0,
                questCount = quest,
                badges = badges
            };
            hud.ShowResult(view);
        }

        /// <summary>Buyutec tablo uzerinde gezer; yakalanirsa en goze batan bolgede durur.</summary>
        IEnumerator SearchAnimation(CamoResult r, bool passed)
        {
            if (searchLens == null)
            {
                yield return new WaitForSecondsRealtime(1.6f);
                yield break;
            }
            Bounds pb = paintingCanvas.WorldBounds;
            Vector3 charPos = character.transform.position;
            float sz = searchLens.sprite != null ? searchLens.sprite.bounds.size.x : 2.56f;
            float scale = lensWorldSize / Mathf.Max(0.01f, sz * 0.7f);
            searchLens.transform.localScale = new Vector3(scale, scale, 1f);
            searchLens.color = new Color(1f, 1f, 1f, 0f);
            searchLens.enabled = true;

            float total = Mathf.Max(1f, S.searchDuration);
            int hops = 3;
            float hopTime = total / (hops + 1);
            var pts = new List<Vector3>();
            for (int i = 0; i < hops; i++)
            {
                Vector3 p = Vector3.zero;
                for (int tries = 0; tries < 8; tries++)
                {
                    p = new Vector3(Random.Range(pb.min.x + 1f, pb.max.x - 1f), Random.Range(pb.min.y + 1f, pb.max.y - 1f), -2f);
                    if (Vector2.Distance(p, charPos) > 1.6f) break;
                }
                pts.Add(p);
            }
            Vector3 final;
            if (!passed)
            {
                final = character.PixelToWorld(r.weakestCenterPixel.x, r.weakestCenterPixel.y);
                final.z = -2f;
            }
            else
            {
                // Karakterin yanindan gecer ama farkina varmaz
                Vector3 off = new Vector3(Random.value < 0.5f ? -1.4f : 1.4f, 0.6f, 0f);
                final = charPos + off;
                final.x = Mathf.Clamp(final.x, pb.min.x + 0.8f, pb.max.x - 0.8f);
                final.y = Mathf.Clamp(final.y, pb.min.y + 0.8f, pb.max.y - 0.8f);
                final.z = -2f;
            }
            pts.Add(final);

            Vector3 from = pts[0] + new Vector3(0f, -1.5f, 0f);
            searchLens.transform.position = from;
            for (int i = 0; i < pts.Count; i++)
            {
                Vector3 to = pts[i];
                float t = 0f;
                while (t < hopTime)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Mathf.SmoothStep(0f, 1f, t / hopTime);
                    searchLens.transform.position = Vector3.Lerp(from, to, k) + new Vector3(0f, Mathf.Sin(k * Mathf.PI) * 0.35f, 0f);
                    if (i == 0) searchLens.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t / 0.25f));
                    yield return null;
                }
                from = to;
                yield return new WaitForSecondsRealtime(0.12f);
            }

            if (!passed)
            {
                hud.SetEvalText("Buldum seni!");
                float t = 0f;
                Vector3 baseScale = searchLens.transform.localScale;
                while (t < 0.5f)
                {
                    t += Time.unscaledDeltaTime;
                    float s = 1f + Mathf.Sin(t / 0.5f * Mathf.PI) * 0.18f;
                    searchLens.transform.localScale = baseScale * s;
                    yield return null;
                }
                searchLens.transform.localScale = baseScale;
                yield return new WaitForSecondsRealtime(0.35f);
            }
            else
            {
                hud.SetEvalText("Hmm... Neredesin? Göremiyorum!");
                yield return new WaitForSecondsRealtime(0.6f);
                float t = 0f;
                while (t < 0.3f)
                {
                    t += Time.unscaledDeltaTime;
                    searchLens.color = new Color(1f, 1f, 1f, 1f - t / 0.3f);
                    yield return null;
                }
            }
            searchLens.enabled = false;
        }

        ScoreBreakdown CalcScore(CamoResult r, bool passed)
        {
            var c = S.scoring;
            var s = new ScoreBreakdown();
            s.camoPoints = Mathf.RoundToInt(r.camo * c.camoPoints);
            if (passed)
            {
                s.levelBonus = level.difficulty * c.levelBonusPerDifficulty;
                s.timeBonus = Mathf.RoundToInt(Mathf.Max(0f, timeLeft)) * c.timeBonusPerSecond;
                s.detailBonus = Mathf.RoundToInt(r.complexity * c.detailBonus);
                s.total = s.camoPoints + s.levelBonus + s.timeBonus + s.detailBonus;
            }
            return s;
        }

        public void PlayEnding()
        {
            var prof = SaveSystem.Current;
            phase = Phase.Story;
            character.HeatmapVisible = false;
            hud.ShowStory(S.endingStory, () =>
            {
                prof.storyFlags |= SaveSystem.StoryEnding;
                SaveSystem.Save();
                GoToMenu();
            });
        }

        public void TogglePause()
        {
            if (phase != Phase.Placement && phase != Phase.Painting) return;
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            stroking = dragging = panning = false;
            HideCursor();
            hud.ShowPause(paused);
        }

        public void RestartLevel()
        {
            LoadLevel(levelIndex);
        }

        public void Retry()
        {
            LoadLevel(levelIndex);
        }

        public void NextLevel()
        {
            int next = levelIndex + 1;
            // sonraki bolumun kendi sahnesi varsa o sahneye gec, yoksa bu sahnede devam et
            string scene = GameSession.SceneFor(next, "");
            if (!string.IsNullOrEmpty(scene) && scene != gameObject.scene.name)
            {
                Time.timeScale = 1f;
                GameSession.SelectedLevel = next;
                LoadingScreen.Load(scene);
                return;
            }
            LoadLevel(next);
        }

        public void GoToMenu()
        {
            Time.timeScale = 1f;
            Cursor.visible = true;
            if (Application.CanStreamedLevelBeLoaded(menuSceneName)) LoadingScreen.Load(menuSceneName);
            else LoadLevel(levelIndex);
        }

        public void ToggleHeatmap()
        {
            if (phase != Phase.Result) return;
            bool on = !character.HeatmapVisible;
            character.HeatmapVisible = on;
            character.DetailsVisible = !on;
            hud.SetHeatmap(on);
        }

        // ================================================================== araclar

        /// <summary>Arac butonlari icin (0 Kuru Boya, 1 Pastel, 2 Keceli, 3 Sulu, 4 Silgi, 5 Damlalik).</summary>
        public void SelectToolIndex(int index)
        {
            if (index < 0 || index >= ToolInfo.All.Length) return;
            SelectTool(ToolInfo.All[index]);
        }

        public void SelectTool(PaintTool t)
        {
            if (phase != Phase.Painting) return;
            if (t == tool) return;
            tool = t;
            if (ToolInfo.IsBrush(t)) lastBrush = t;
            if (ToolInfo.IsColoring(t)) lastColoring = t;
            AudioManager.Sfx("pick", 0.35f);
            RefreshTool();
            RefreshColor();
        }

        void RefreshTool()
        {
            PaintTool st = SettingsTool;
            hud.SetTool(tool, lastColoring, toolSize[st], toolOpacity[st]);
        }

        void RefreshColor()
        {
            hud.SetColor(pencil, BaseColor, tone, tool == PaintTool.Silgi ? new Color32(255, 255, 255, 255) : CurrentColor, hasCustom, customColor);
        }

        /// <summary>Kalem kutusundan bir kalem secer (18 = damlalikla alinan ozel renk).</summary>
        public void PickPencil(int index)
        {
            if (phase != Phase.Painting) return;
            if (index == GameHUD.CustomPencil && !hasCustom)
            {
                hud.Toast("Özel kalem boş. Damlalıkla tablodan bir renk al.");
                SelectTool(PaintTool.Damlalik);
                return;
            }
            pencil = index;
            tone = 0f;
            AudioManager.Sfx("pick", 0.45f);
            if (!ToolInfo.IsColoring(tool)) SelectTool(lastColoring);
            RefreshColor();
        }

        public void SetTone(float v)
        {
            tone = Mathf.Clamp(v, -0.8f, 0.8f);
            RefreshColor();
        }

        public void SetBrushSize(float v)
        {
            if (toolSize.Count == 0) return;
            PaintTool st = SettingsTool;
            toolSize[st] = Mathf.Clamp(v, ToolInfo.MinSize, ToolInfo.MaxSize);
            hud.SetBrushValues(toolSize[st], toolOpacity[st]);
        }

        public void SetBrushOpacity(float v)
        {
            if (toolOpacity.Count == 0) return;
            PaintTool st = SettingsTool;
            toolOpacity[st] = Mathf.Clamp(v, 0.1f, 1f);
            hud.SetBrushValues(toolSize[st], toolOpacity[st]);
        }

        public void UndoStroke()
        {
            if (phase != Phase.Painting) return;
            stroking = false;
            if (character.Undo()) AudioManager.Sfx("click", 0.4f);
            hud.SetUndo(character.UndoCount > 0, character.RedoCount > 0);
        }

        public void RedoStroke()
        {
            if (phase != Phase.Painting) return;
            stroking = false;
            if (character.Redo()) AudioManager.Sfx("click", 0.4f);
            hud.SetUndo(character.UndoCount > 0, character.RedoCount > 0);
        }

        public void ToggleDetails()
        {
            if (phase != Phase.Painting && phase != Phase.Placement) return;
            detailsVisible = !detailsVisible;
            character.DetailsVisible = detailsVisible;
            hud.SetDetails(detailsVisible);
        }

        public void ZoomIn()
        {
            cameraZoom.ZoomCenter(0.7f);
        }

        public void ZoomOut()
        {
            cameraZoom.ZoomCenter(1f / 0.7f);
        }

        public void ZoomReset()
        {
            cameraZoom.ResetView();
        }

        // ================================================================== girdi

        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH)
            {
                lastW = Screen.width;
                lastH = Screen.height;
                Reframe(true);
            }

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) TogglePause();
            if (paused) return;

            if (phase == Phase.Painting)
            {
                timeLeft -= Time.deltaTime;
                hud.SetTime(timeLeft);
                int sec = Mathf.CeilToInt(timeLeft);
                if (sec <= S.tickSeconds && sec > 0 && sec != lastTick)
                {
                    lastTick = sec;
                    AudioManager.Sfx("tick", 0.7f);
                }
                if (!warnedTime && timeLeft <= S.warningSeconds)
                {
                    warnedTime = true;
                    hud.Toast("Son " + Mathf.RoundToInt(S.warningSeconds) + " saniye!");
                }
                if (timeLeft <= 0f)
                {
                    timeLeft = 0f;
                    Ready();
                    return;
                }
            }

            HandleKeyboard(kb);
            HandleMouse();
        }

        void HandleKeyboard(Keyboard kb)
        {
            if (kb == null) return;
            if (phase == Phase.Placement)
            {
                if (kb.qKey.wasPressedThisFrame) RotateLeft();
                if (kb.eKey.wasPressedThisFrame) RotateRight();
                if (kb.fKey.wasPressedThisFrame) Flip();
                if (kb.digit1Key.wasPressedThisFrame) SetPose(0);
                if (kb.digit2Key.wasPressedThisFrame) SetPose(1);
                if (kb.digit3Key.wasPressedThisFrame) SetPose(2);
                if (kb.digit4Key.wasPressedThisFrame) SetPose(3);
                if (kb.digit5Key.wasPressedThisFrame) SetPose(4);
                if (kb.digit6Key.wasPressedThisFrame) SetPose(5);
                if (kb.enterKey.wasPressedThisFrame) StartPainting();
                if (kb.equalsKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame) ZoomIn();
                if (kb.minusKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame) ZoomOut();
                if (kb.digit0Key.wasPressedThisFrame) ZoomReset();
                return;
            }
            if (phase == Phase.Result)
            {
                if (kb.hKey.wasPressedThisFrame) ToggleHeatmap();
                return;
            }
            if (phase != Phase.Painting) return;
            bool ctrl = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed || kb.leftCommandKey.isPressed || kb.rightCommandKey.isPressed;
            bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
            if (kb.zKey.wasPressedThisFrame)
            {
                if (shift) RedoStroke();
                else UndoStroke();
            }
            if (kb.yKey.wasPressedThisFrame) RedoStroke();
            if (kb.hKey.wasPressedThisFrame) ToggleDetails();
            if (!ctrl)
            {
                if (kb.digit1Key.wasPressedThisFrame) SelectToolIndex(0);
                if (kb.digit2Key.wasPressedThisFrame) SelectToolIndex(1);
                if (kb.digit3Key.wasPressedThisFrame) SelectToolIndex(2);
                if (kb.digit4Key.wasPressedThisFrame) SelectToolIndex(3);
                if (kb.digit5Key.wasPressedThisFrame) SelectToolIndex(4);
                if (kb.digit6Key.wasPressedThisFrame) SelectToolIndex(5);
            }
            if (kb.leftBracketKey.wasPressedThisFrame) SetBrushSize(toolSize[SettingsTool] / 1.2f);
            if (kb.rightBracketKey.wasPressedThisFrame) SetBrushSize(toolSize[SettingsTool] * 1.2f);
            if (kb.equalsKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame) ZoomIn();
            if (kb.minusKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame) ZoomOut();
            if (kb.digit0Key.wasPressedThisFrame) ZoomReset();
        }

        void HandleMouse()
        {
            float zl = cameraZoom.ZoomLevel;
            if (Mathf.Abs(zl - lastZoomShown) > 0.02f)
            {
                lastZoomShown = zl;
                hud.SetZoom(zl);
            }
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 sp = mouse.position.ReadValue();
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            Vector2 world = cameraZoom.Cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, 10f));
            bool interactive = phase == Phase.Placement || phase == Phase.Painting;

            if (interactive)
            {
                float sy = mouse.scroll.ReadValue().y;
                if (!overUI && Mathf.Abs(sy) > 0.01f && Time.unscaledTime - lastScrollTime > 0.035f)
                {
                    cameraZoom.ZoomAtScreen(sp, sy > 0f ? 0.87f : 1f / 0.87f);
                    lastScrollTime = Time.unscaledTime;
                }
                if ((mouse.rightButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame) && !overUI)
                {
                    panning = true;
                    lastPan = sp;
                }
                if (panning)
                {
                    if (mouse.rightButton.isPressed || mouse.middleButton.isPressed)
                    {
                        cameraZoom.PanScreen(sp - lastPan);
                        lastPan = sp;
                    }
                    else panning = false;
                }
            }

            if (phase == Phase.Placement) HandlePlacement(mouse, world, overUI);
            else if (phase == Phase.Painting) HandlePainting(mouse, world, overUI);
            else HideCursor();
        }

        void HideCursor()
        {
            if (brushCursor != null) brushCursor.enabled = false;
            if (colorDot != null) colorDot.enabled = false;
            Cursor.visible = true;
        }

        void HandlePlacement(Mouse mouse, Vector2 world, bool overUI)
        {
            HideCursor();
            bool hover = !overUI && character.ContainsWorldPoint(world);
            character.Highlight = hover || dragging;

            if (mouse.leftButton.wasPressedThisFrame && !overUI)
            {
                if (hover)
                {
                    dragging = true;
                    dragOffset = (Vector2)character.transform.position - world;
                }
                else if (InsidePainting(world, 0f))
                {
                    dragging = true;
                    dragOffset = Vector2.zero;
                    character.transform.position = new Vector3(world.x, world.y, 0f);
                    ClampCharacter();
                }
            }

            if (dragging)
            {
                if (mouse.leftButton.isPressed)
                {
                    Vector2 p = world + dragOffset;
                    character.transform.position = new Vector3(p.x, p.y, 0f);
                    ClampCharacter();
                }
                else dragging = false;
            }
        }

        void HandlePainting(Mouse mouse, Vector2 world, bool overUI)
        {
            Keyboard kb = Keyboard.current;
            bool eyedrop = tool == PaintTool.Damlalik || (kb != null && kb.spaceKey.isPressed);
            float unitsPerRefPixel = 2f * cameraZoom.Cam.orthographicSize / 720f;
            PaintTool st = SettingsTool;
            float worldRadius = toolSize[st] * unitsPerRefPixel;
            BrushKind kind = ToolInfo.Kind(st);
            float opacity = toolOpacity[st];

            if (mouse.leftButton.wasPressedThisFrame && !overUI)
            {
                if (eyedrop)
                {
                    Color32 c;
                    if (paintingCanvas.SampleAverage(world, 1, out c))
                    {
                        customColor = c;
                        hasCustom = true;
                        pencil = GameHUD.CustomPencil;
                        tone = 0f;
                        eyedropperUses++;
                        AudioManager.Sfx("pick", 0.8f);
                        if (tool == PaintTool.Damlalik) SelectTool(lastColoring);
                        RefreshColor();
                    }
                }
                else if (InsidePainting(world, 0.3f))
                {
                    stroking = true;
                    character.BeginStroke();
                    lastStroke = world;
                    character.StrokeSegment(world, world, worldRadius, CurrentColor, kind, opacity);
                    hud.SetUndo(true, false);
                    if (Time.unscaledTime - brushSfxTime > 0.15f)
                    {
                        brushSfxTime = Time.unscaledTime;
                        AudioManager.Sfx(tool == PaintTool.Silgi ? "erase" : "brush", 0.4f);
                    }
                }
            }

            if (stroking)
            {
                if (mouse.leftButton.isPressed)
                {
                    if ((world - lastStroke).sqrMagnitude > 1e-8f)
                    {
                        character.StrokeSegment(lastStroke, world, worldRadius, CurrentColor, kind, opacity);
                        lastStroke = world;
                    }
                }
                else stroking = false;
            }

            // Firca imleci: yalnizca kontur halkasi (gercek firca boyutu). Secili renk yandaki kucuk noktada.
            if (brushCursor != null)
            {
                bool show = !overUI && InsidePainting(world, 0.3f);
                brushCursor.enabled = show;
                if (colorDot != null) colorDot.enabled = show;
                Cursor.visible = !show;
                if (show)
                {
                    float r = eyedrop ? 7f * unitsPerRefPixel : worldRadius;
                    brushCursor.transform.position = new Vector3(world.x, world.y, -1f);
                    float ringUnits = brushCursor.sprite != null ? brushCursor.sprite.bounds.size.x : 1f;
                    brushCursor.transform.localScale = Vector3.one * (r * 2f / Mathf.Max(0.0001f, ringUnits));
                    if (colorDot != null)
                    {
                        float dotR = 9f * unitsPerRefPixel;
                        float off = r + dotR + 4f * unitsPerRefPixel;
                        float dotUnits = colorDot.sprite != null ? colorDot.sprite.bounds.size.x : 1f;
                        colorDot.transform.position = new Vector3(world.x + off * 0.72f, world.y - off * 0.72f, -1f);
                        colorDot.transform.localScale = Vector3.one * (dotR * 2f / Mathf.Max(0.0001f, dotUnits));
                        colorDot.color = tool == PaintTool.Silgi ? Color.white : (Color)CurrentColor;
                    }
                }
            }
        }

        bool InsidePainting(Vector2 world, float pad)
        {
            Bounds b = paintingCanvas.WorldBounds;
            return world.x >= b.min.x - pad && world.x <= b.max.x + pad &&
                   world.y >= b.min.y - pad && world.y <= b.max.y + pad;
        }

        void ClampCharacter()
        {
            Bounds mb = character.MaskWorldBounds();
            Bounds cb = paintingCanvas.WorldBounds;
            Vector3 shift = Vector3.zero;

            if (mb.size.x > cb.size.x) shift.x = cb.center.x - mb.center.x;
            else if (mb.min.x < cb.min.x) shift.x = cb.min.x - mb.min.x;
            else if (mb.max.x > cb.max.x) shift.x = cb.max.x - mb.max.x;

            if (mb.size.y > cb.size.y) shift.y = cb.center.y - mb.center.y;
            else if (mb.min.y < cb.min.y) shift.y = cb.min.y - mb.min.y;
            else if (mb.max.y > cb.max.y) shift.y = cb.max.y - mb.max.y;

            character.transform.position += shift;
        }

        void OnDisable()
        {
            Cursor.visible = true;
            Time.timeScale = 1f;
        }
    }
}
