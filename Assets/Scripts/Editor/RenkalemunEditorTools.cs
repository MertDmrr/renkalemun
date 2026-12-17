using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.TextCore.LowLevel;

namespace Renkalemun.EditorTools
{
    /// <summary>
    /// Yeni eklenen gorsel ve seslere ILK iceri aktarmada uygun ayarlari verir.
    /// Sonradan Inspector'dan yaptigin degisikliklere dokunmaz.
    /// </summary>
    public class RenkalemunImportProcessor : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetImporter.importSettingsMissing) return;
            string p = assetPath.Replace('\\', '/');
            if (!p.StartsWith("Assets/Art/")) return;
            var ti = (TextureImporter)assetImporter;
            string file = Path.GetFileNameWithoutExtension(p);

            if (p.StartsWith("Assets/Art/Paintings/"))
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.isReadable = true;
                ti.mipmapEnabled = false;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.maxTextureSize = 2048;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.alphaSource = TextureImporterAlphaSource.None;
                ti.sRGBTexture = true;
                return;
            }
            if (p.StartsWith("Assets/Art/"))
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.maxTextureSize = 2048;
                ti.textureCompression = TextureImporterCompression.CompressedHQ;
                if (file == "ui_rounded") ti.spriteBorder = new Vector4(20, 20, 20, 20);
                if (file == "ui_frame")
                {
                    ti.spriteBorder = new Vector4(30, 30, 30, 30);
                    ti.spritePixelsPerUnit = 30f / 0.38f;
                }
                Vector4 border;
                if (MuseumBorders.TryGetValue(file, out border)) ti.spriteBorder = border;
                if (p.Contains("/Art/UI/Base/") || p.Contains("/Art/UI/Icons/") || p.Contains("/Art/UI/Museum/") || p.Contains("/Art/Logo/") || p.Contains("/Art/UI/Kit/"))
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                if (p.Contains("/Art/UI/Kit/"))
                {
                    // 9 dilim ve doseme icin tam dikdortgen ag
                    var st = new TextureImporterSettings();
                    ti.ReadTextureSettings(st);
                    st.spriteMeshType = SpriteMeshType.FullRect;
                    ti.SetTextureSettings(st);
                    if (file == "kit_grid") ti.wrapMode = TextureWrapMode.Repeat;
                }
            }
        }

        /// <summary>Muze arayuzu parcalarinin 9 dilim kenarlari (sol, alt, sag, ust - piksel).</summary>
        public static readonly Dictionary<string, Vector4> MuseumBorders = new Dictionary<string, Vector4>
        {
            { "ui_panel", new Vector4(44, 44, 44, 44) },
            { "ui_plaque", new Vector4(30, 30, 30, 30) },
            { "ui_framesmall", new Vector4(22, 22, 22, 22) },
            { "ui_label", new Vector4(14, 14, 14, 14) },
            // Atolye kiti (Kenney UI Pack Adventure, Double boyut)
            { "kit_panel", new Vector4(28, 28, 28, 28) },
            { "kit_panel_fancy", new Vector4(36, 36, 36, 36) },
            { "kit_panel_dark", new Vector4(28, 28, 28, 28) },
            { "kit_button", new Vector4(14, 14, 14, 14) },
            { "kit_banner", new Vector4(110, 0, 110, 0) },
            { "kit_banner_green", new Vector4(110, 0, 110, 0) },
            { "kit_bar_back", new Vector4(16, 0, 16, 0) },
            { "kit_bar_fill", new Vector4(16, 0, 16, 0) },
        };

        void OnPreprocessAudio()
        {
            if (!assetImporter.importSettingsMissing) return;
            string p = assetPath.Replace('\\', '/');
            if (!p.StartsWith("Assets/Audio/")) return;
            var ai = (AudioImporter)assetImporter;
            var s = ai.defaultSampleSettings;
            bool music = p.Contains("/Audio/Music/");
            s.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = music ? 0.6f : 0.75f;
            ai.defaultSampleSettings = s;
            ai.forceToMono = !music; // muzikler stereo kalsin, efektler mono
            if (music) ai.loadInBackground = true;
        }
    }

    /// <summary>Renkalemun menusu: projeyi kuran ve yeniden olusturan araclar.</summary>
    public static class RenkalemunSetup
    {
        const string Root = "Assets";
        const string GameScenePath = Root + "/Scenes/Game.unity";
        const string LevelSceneDir = Root + "/Scenes/Bolumler";
        const string MenuScenePath = Root + "/Scenes/MainMenu.unity";
        const string SettingsPath = Root + "/Resources/OyunAyarlari.asset";
        const string LibraryPath = Root + "/Resources/VarlikKutuphanesi.asset";
        const string PrefabDir = Root + "/Prefabs";

        // ================================================================== menu

        [MenuItem("Renkalemun/Projeyi Kur (Hepsi)", false, 0)]
        public static void SetupAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            CreateDataAssets();
            CreateLevels();
            CreatePrefabs();
            BuildScenesInternal();
            Debug.Log("Renkalemun: proje kuruldu. Ayarlar: " + SettingsPath + ", gorseller ve sesler: " + LibraryPath);
        }

        [MenuItem("Renkalemun/1 - Ayar ve Kutuphane Dosyalari", false, 20)]
        public static void CreateDataAssetsMenu()
        {
            CreateDataAssets();
        }

        [MenuItem("Renkalemun/2 - Bolumleri Olustur (eksikleri)", false, 21)]
        public static void CreateLevelsMenu()
        {
            CreateLevels();
        }

        [MenuItem("Renkalemun/3 - Prefablari Yeniden Olustur", false, 22)]
        public static void CreatePrefabsMenu()
        {
            CreatePrefabs();
        }

        [MenuItem("Renkalemun/4 - Sahneleri Yeniden Kur (MainMenu ve Game)", false, 23)]
        public static void BuildScenes()
        {
            if (!EditorUtility.DisplayDialog("Renkalemun", "MainMenu ve Game (sablon) sahneleri sifirdan kurulacak; bu iki sahnede elle yaptigin degisiklikler silinir. Bolum sahnelerine (Scenes/Bolumler) dokunulmaz. Devam edilsin mi?", "Kur", "Vazgec"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildScenesInternal();
        }

        [MenuItem("Renkalemun/5 - Bolum Sahnelerini Olustur (eksikleri)", false, 24)]
        public static void BuildLevelScenesMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string current = EditorSceneManager.GetActiveScene().path;
            int made = BuildMissingLevelScenes();
            UpdateBuildSettings();
            if (!string.IsNullOrEmpty(current)) EditorSceneManager.OpenScene(current);
            Debug.Log("Renkalemun: " + made + " bolum sahnesi olusturuldu. Var olan sahnelere dokunulmadi.");
        }

        [MenuItem("Renkalemun/6 - Bolum Sahnelerinin Arayuzunu Yenile", false, 25)]
        public static void RefreshLevelSceneUIMenu()
        {
            if (!EditorUtility.DisplayDialog("Renkalemun", "Her bolum sahnesindeki OyunArayuzu yeniden kurulacak (arayuzde elle yaptigin degisiklikler gider). Galeri, duvar, kamera ve Renk'in yeri oldugu gibi kalir. Devam edilsin mi?", "Yenile", "Vazgec"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string current = EditorSceneManager.GetActiveScene().path;
            RefreshLevelSceneUI();
            if (!string.IsNullOrEmpty(current)) EditorSceneManager.OpenScene(current);
        }

        [MenuItem("Renkalemun/7 - Hikaye Metinlerini Yenile (varsayilan)", false, 26)]
        public static void ResetStoryTexts()
        {
            var s = GameSettings.I;
            FillStory(s.introStory, StoryTexts.IntroTitle, StoryTexts.Intro);
            FillStory(s.galleryStory, StoryTexts.GalleryTitle, StoryTexts.Gallery);
            FillStory(s.endingStory, StoryTexts.EndingTitle, StoryTexts.Ending);
            AssetDatabase.SaveAssets();
        }

        static void FillStory(StorySequence seq, string title, string[][] pages)
        {
            if (seq == null) return;
            seq.title = title;
            seq.pages.Clear();
            foreach (var p in pages)
            {
                StorySpeaker sp = p[1] == "renk" ? StorySpeaker.Renk : (p[1] == "bilge" ? StorySpeaker.Bilge : (p[1] == "kutu" ? StorySpeaker.Kutu : StorySpeaker.Anlatici));
                seq.pages.Add(new StoryPage { image = Spr("Art/Story/" + p[0] + ".png"), speaker = sp, text = p[2] });
            }
            EditorUtility.SetDirty(seq);
        }

        [MenuItem("Renkalemun/Build Listesini Guncelle", false, 27)]
        public static void UpdateBuildSettingsMenu()
        {
            UpdateBuildSettings();
        }

        [MenuItem("Renkalemun/Ayarlari Sec", false, 40)]
        public static void SelectSettings()
        {
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameSettings>(SettingsPath);
        }

        [MenuItem("Renkalemun/Varlik Kutuphanesini Sec", false, 41)]
        public static void SelectLibrary()
        {
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<AssetLibrary>(LibraryPath);
        }

        [MenuItem("Renkalemun/Yazi Tiplerini Olustur", false, 60)]
        public static void CreateFonts()
        {
            EnsureFolder(Root + "/Fonts/TMP");
            string chars = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
                           "ÇçĞğİıÖöŞşÜüÂâÎîÛû·—–…’‘“”«»›";
            foreach (string name in new[] { "Nunito-SemiBold", "Nunito-ExtraBold", "Baloo2-ExtraBold", "PlayfairDisplay-Bold", "PatrickHand-Regular" })
            {
                string dst = Root + "/Fonts/TMP/" + name + " SDF.asset";
                if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(dst) != null) continue;
                var font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fonts/" + name + ".ttf");
                if (font == null) continue;
                var fa = TMP_FontAsset.CreateFontAsset(font, 72, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                fa.name = name + " SDF";
                AssetDatabase.CreateAsset(fa, dst);
                fa.atlasTextures[0].name = name + " Atlas";
                AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
                fa.material.name = name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
                fa.TryAddCharacters(chars);
                EditorUtility.SetDirty(fa);
            }
            AssetDatabase.SaveAssets();
        }

        // ================================================================== ayarlar, kutuphane, hikaye

        static T Load<T>(string path) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }

        static Sprite Spr(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/" + path);
        }

        static void Fill(ref Sprite field, string path)
        {
            if (field == null) field = Spr(path);
        }

        /// <summary>Muze arayuzu gorsellerinin 9 dilim kenarlari hic ayarlanmamissa ayarlar.</summary>
        static void FixMuseumBorders()
        {
            foreach (var kv in RenkalemunImportProcessor.MuseumBorders)
            {
                string folder = kv.Key.StartsWith("kit_") ? "/Art/UI/Kit/" : "/Art/UI/Museum/";
                string path = Root + folder + kv.Key + ".png";
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null || ti.spriteBorder.sqrMagnitude > 0f) continue;
                var set = new TextureImporterSettings();
                ti.ReadTextureSettings(set);
                set.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(set);
                ti.spriteBorder = kv.Value;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            // kareli kagit deseni dosenir: tekrar eden doku
            var grid = AssetImporter.GetAtPath(Root + "/Art/UI/Kit/kit_grid.png") as TextureImporter;
            if (grid != null && grid.wrapMode != TextureWrapMode.Repeat)
            {
                var set = new TextureImporterSettings();
                grid.ReadTextureSettings(set);
                set.spriteMeshType = SpriteMeshType.FullRect;
                grid.SetTextureSettings(set);
                grid.wrapMode = TextureWrapMode.Repeat;
                grid.textureCompression = TextureImporterCompression.Uncompressed;
                grid.SaveAndReimport();
            }
        }

        /// <summary>Ayar ve kutuphane dosyalarini olusturur; yalnizca BOS alanlari doldurur.</summary>
        public static void CreateDataAssets()
        {
            EnsureFolder(Root + "/Resources");
            EnsureFolder(Root + "/Data/Story");
            CreateFonts();
            ConvertPaintingsToSprites();

            // ---- Varlik kutuphanesi
            var lib = Load<AssetLibrary>(LibraryPath);
            if (lib == null)
            {
                lib = ScriptableObject.CreateInstance<AssetLibrary>();
                AssetDatabase.CreateAsset(lib, LibraryPath);
            }
            Fill(ref lib.logo, "Art/Logo/faber_castell_logo.png");
            Fill(ref lib.logoWhite, "Art/Logo/faber_castell_logo_white.png");
            Fill(ref lib.menuBackground, "Art/Backgrounds/menu_bg.png");
            Fill(ref lib.galleryWall, "Art/Backgrounds/wall.png");
            Fill(ref lib.figureColorful, "Art/Character/renk_renkli.png");
            Fill(ref lib.figureWhite, "Art/Character/renk_beyaz.png");
            Fill(ref lib.characterPreview, "Art/Character/renk_onizleme.png");
            if (lib.poseThumbnails == null || lib.poseThumbnails.Length != CharacterArt.PoseCount)
                lib.poseThumbnails = new Sprite[CharacterArt.PoseCount];
            for (int i = 0; i < CharacterArt.PoseCount; i++) Fill(ref lib.poseThumbnails[i], "Art/Character/Poses/pose_" + i + ".png");
            Fill(ref lib.rounded, "Art/UI/Base/ui_rounded.png");
            Fill(ref lib.circle, "Art/UI/Base/ui_circle.png");
            Fill(ref lib.star, "Art/UI/Base/ui_star.png");
            Fill(ref lib.ring, "Art/UI/Base/ui_ring.png");
            Fill(ref lib.dot, "Art/UI/Base/ui_dot.png");
            Fill(ref lib.frame, "Art/UI/Base/ui_frame.png");
            Fill(ref lib.lens, "Art/UI/Base/ui_lens.png");

            // muze menusu
            FixMuseumBorders();
            Fill(ref lib.gameLogo, "Art/Logo/logo_renkalemun.png");
            Fill(ref lib.museumBackground, "Art/Backgrounds/menu_bg_muze.png");
            Fill(ref lib.renkMenu, "Art/Character/renk_menu.png");
            Fill(ref lib.bilgeFull, "Art/Character/bilge_full.png");
            Fill(ref lib.bilgeBlink, "Art/Character/bilge_full_blink.png");
            Fill(ref lib.bilgeGlow, "Art/Character/bilge_glow.png");
            Fill(ref lib.bilgeSearch, "Art/Character/bilge_search.png");
            Fill(ref lib.bilgeSearchBlink, "Art/Character/bilge_search_blink.png");

            // atolye arayuz kiti (Kenney, CC0)
            Fill(ref lib.kitPanel, "Art/UI/Kit/kit_panel.png");
            Fill(ref lib.kitPanelFancy, "Art/UI/Kit/kit_panel_fancy.png");
            Fill(ref lib.kitPanelDark, "Art/UI/Kit/kit_panel_dark.png");
            Fill(ref lib.kitGrid, "Art/UI/Kit/kit_grid.png");
            Fill(ref lib.kitButton, "Art/UI/Kit/kit_button.png");
            Fill(ref lib.kitClose, "Art/UI/Kit/kit_close.png");
            Fill(ref lib.kitBanner, "Art/UI/Kit/kit_banner.png");
            Fill(ref lib.kitBannerGreen, "Art/UI/Kit/kit_banner_green.png");
            Fill(ref lib.kitRound, "Art/UI/Kit/kit_round.png");
            Fill(ref lib.kitBarBack, "Art/UI/Kit/kit_bar_back.png");
            Fill(ref lib.kitBarFill, "Art/UI/Kit/kit_bar_fill.png");
            Fill(ref lib.kitKnob, "Art/UI/Kit/kit_knob.png");
            Fill(ref lib.pencilButtonBody, "Art/UI/Museum/pencilbtn_body.png");
            Fill(ref lib.pencilButtonOverlay, "Art/UI/Museum/pencilbtn_overlay.png");
            Fill(ref lib.pencilButtonOverlayPlain, "Art/UI/Museum/pencilbtn_overlay_plain.png");
            Fill(ref lib.panel, "Art/UI/Museum/ui_panel.png");
            Fill(ref lib.plaque, "Art/UI/Museum/ui_plaque.png");
            Fill(ref lib.closeButton, "Art/UI/Museum/ui_close.png");
            Fill(ref lib.frameSmall, "Art/UI/Museum/ui_framesmall.png");
            Fill(ref lib.label, "Art/UI/Museum/ui_label.png");
            Fill(ref lib.drape, "Art/UI/Museum/ui_drape.png");
            Fill(ref lib.lockIcon, "Art/UI/Museum/ui_lock.png");
            Fill(ref lib.ticket, "Art/UI/Museum/ui_ticket.png");
            Fill(ref lib.visitorCard, "Art/UI/Museum/ui_visitor.png");
            Fill(ref lib.rays, "Art/UI/Museum/ui_rays.png");

            foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { Root + "/Art/UI/Icons" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path).Replace("icon_", "");
                if (lib.Icon(name) == null)
                {
                    lib.icons.RemoveAll(n => n.name == name);
                    lib.icons.Add(new NamedSprite { name = name, sprite = Load<Sprite>(path) });
                }
            }
            AddSounds(lib.music, Root + "/Audio/Music", "music_");
            AddSounds(lib.sfx, Root + "/Audio/SFX", "sfx_");
            if (lib.bodyFont == null) lib.bodyFont = Load<TMP_FontAsset>(Root + "/Fonts/TMP/Nunito-SemiBold SDF.asset");
            if (lib.heavyFont == null) lib.heavyFont = Load<TMP_FontAsset>(Root + "/Fonts/TMP/Nunito-ExtraBold SDF.asset");
            if (lib.titleFont == null) lib.titleFont = Load<TMP_FontAsset>(Root + "/Fonts/TMP/Baloo2-ExtraBold SDF.asset");
            if (lib.displayFont == null) lib.displayFont = Load<TMP_FontAsset>(Root + "/Fonts/TMP/PlayfairDisplay-Bold SDF.asset");
            if (lib.dialogFont == null) lib.dialogFont = Load<TMP_FontAsset>(Root + "/Fonts/TMP/PatrickHand-Regular SDF.asset");
            if (lib.loadingScreenPrefab == null) lib.loadingScreenPrefab = Load<GameObject>(PrefabDir + "/YuklemeEkrani.prefab");
            if (lib.storyPlayerPrefab == null) lib.storyPlayerPrefab = Load<GameObject>(PrefabDir + "/HikayeOynatici.prefab");
            EditorUtility.SetDirty(lib);

            // ---- Oyun ayarlari
            var s = Load<GameSettings>(SettingsPath);
            if (s == null)
            {
                s = ScriptableObject.CreateInstance<GameSettings>();
                s.FillDefaults();
                AssetDatabase.CreateAsset(s, SettingsPath);
            }
            if (s.palette.Count == 0 || s.tools.Count == 0)
            {
                var d = ScriptableObject.CreateInstance<GameSettings>();
                d.FillDefaults();
                if (s.palette.Count == 0) s.palette = d.palette;
                if (s.tools.Count == 0) s.tools = d.tools;
                if (s.badges.Count == 0) s.badges = d.badges;
                if (s.loadingTips.Count == 0) s.loadingTips = d.loadingTips;
                Object.DestroyImmediate(d);
            }
            var toolArt = new Dictionary<PaintTool, string[]>
            {
                { PaintTool.KuruBoya, new[] { "pencil", "KuruBoya/pencil_body", "KuruBoya/pencil_overlay" } },
                { PaintTool.PastelBoya, new[] { "pastel", "PastelBoya/pastel_body", "PastelBoya/pastel_overlay" } },
                { PaintTool.KeceliKalem, new[] { "marker", "KeceliKalem/marker_body", "KeceliKalem/marker_overlay" } },
                { PaintTool.SuluBoya, new[] { "brush", "SuluBoya/brush_body", "SuluBoya/brush_overlay" } },
                { PaintTool.Silgi, new[] { "eraser", null, null } },
                { PaintTool.Damlalik, new[] { "dropper", null, null } }
            };
            foreach (var kv in toolArt)
            {
                var c = s.Tool(kv.Key);
                Fill(ref c.icon, "Art/UI/Icons/icon_" + kv.Value[0] + ".png");
                if (kv.Value[1] != null)
                {
                    Fill(ref c.trayBody, "Art/UI/Tools/" + kv.Value[1] + ".png");
                    Fill(ref c.trayOverlay, "Art/UI/Tools/" + kv.Value[2] + ".png");
                }
            }
            foreach (var b in s.badges) Fill(ref b.icon, "Art/UI/Badges/badge_" + b.id + ".png");
            Fill(ref s.renk.portrait, "Art/Story/portrait_renk.png");
            Fill(ref s.bilge.portrait, "Art/Story/portrait_bilge.png");
            Fill(ref s.kutu.portrait, "Art/Story/portrait_kutu.png");

            if (s.introStory == null) s.introStory = CreateStory("Sekans1_RenksizManken", StoryTexts.IntroTitle, StoryTexts.Intro);
            if (s.galleryStory == null) s.galleryStory = CreateStory("Sekans2_UnluTablolarGalerisi", StoryTexts.GalleryTitle, StoryTexts.Gallery);
            if (s.endingStory == null) s.endingStory = CreateStory("Sekans3_RenkUstasi", StoryTexts.EndingTitle, StoryTexts.Ending);
            EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
        }

        static void AddSounds(List<SoundEntry> list, string folder, string prefix)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path).Replace(prefix, "");
                bool exists = false;
                foreach (var e in list)
                {
                    if (e.name != name) continue;
                    exists = true;
                    if (e.clip == null) e.clip = Load<AudioClip>(path);
                }
                if (!exists) list.Add(new SoundEntry { name = name, clip = Load<AudioClip>(path), volume = 1f });
            }
        }

        static StorySequence CreateStory(string file, string title, string[][] pages)
        {
            string path = Root + "/Data/Story/" + file + ".asset";
            var seq = Load<StorySequence>(path);
            if (seq != null) return seq;
            seq = ScriptableObject.CreateInstance<StorySequence>();
            seq.title = title;
            foreach (var p in pages)
            {
                StorySpeaker sp = p[1] == "renk" ? StorySpeaker.Renk : (p[1] == "bilge" ? StorySpeaker.Bilge : (p[1] == "kutu" ? StorySpeaker.Kutu : StorySpeaker.Anlatici));
                seq.pages.Add(new StoryPage { image = Spr("Art/Story/" + p[0] + ".png"), speaker = sp, text = p[2] });
            }
            AssetDatabase.CreateAsset(seq, path);
            return seq;
        }

        /// <summary>Tablolari Sprite + okunabilir yapar (sahnede onizleme icin). Bir kez calisir.</summary>
        static void ConvertPaintingsToSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Art/Paintings" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null || ti.textureType == TextureImporterType.Sprite) continue;
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.isReadable = true;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.alphaIsTransparency = false;
                ti.SaveAndReimport();
            }
        }

        // ================================================================== bolumler

        class Spec
        {
            public string asset, image, name, artist, year, fact, desc;
            public bool famous;
            public float time, threshold, scale;
            public int difficulty;
        }

        static Spec S(string asset, string image, string name, bool famous, string artist, string year, string fact, string desc,
            float time, float threshold, int difficulty, float scale)
        {
            return new Spec
            {
                asset = asset, image = image, name = name, famous = famous, artist = artist, year = year, fact = fact, desc = desc,
                time = time, threshold = threshold, difficulty = difficulty, scale = scale
            };
        }

        static List<Spec> Specs()
        {
            return new List<Spec>
            {
                S("Bolum01_RenkliKoy", "01_renkli_koy.png", "Renkli Köy", false, "", "", "",
                    "Isınma turu! Renk'i bir renk alanına yerleştir, damlalıkla o rengi al ve boya.", 120, 0.60f, 1, 0.85f),
                S("Bolum02_Mondrian", "02_mondrian.png", "Kırmızı, Mavi ve Sarı ile Kompozisyon II", true, "Piet Mondrian", "1930",
                    "Mondrian yalnızca düz siyah çizgiler ve ana renklerle (kırmızı, mavi, sarı) resim yapmayı seçti.", "", 110, 0.65f, 2, 0.85f),
                S("Bolum03_Monet", "03_izlenim_gun_dogumu.png", "İzlenim, Gün Doğumu", true, "Claude Monet", "1872",
                    "Bu tablo 'Empresyonizm' akımına adını verdi. Sisli limanda güneş turuncu bir top gibi parlıyor.", "", 105, 0.70f, 2, 0.9f),
                S("Bolum04_YatakOdasi", "04_yatak_odasi.png", "Arles'taki Yatak Odası", true, "Vincent van Gogh", "1888",
                    "Van Gogh kendi odasını canlı renklerle boyadı ve bu resmin insanı dinlendirmesini istedi.", "", 100, 0.68f, 3, 0.9f),
                S("Bolum05_BuyukDalga", "05_buyuk_dalga.png", "Kanagawa Açıklarında Büyük Dalga", true, "Katsushika Hokusai", "yaklaşık 1831",
                    "Bu bir ahşap baskı. Dev dalganın arkasında küçücük Fuji Dağı'nı görebiliyor musun?", "", 100, 0.68f, 3, 0.9f),
                S("Bolum06_KaplumbagaTerbiyecisi", "06_kaplumbaga_terbiyecisi.png", "Kaplumbağa Terbiyecisi", true, "Osman Hamdi Bey", "1906",
                    "Türk resim sanatının en ünlü eserlerinden biri. Bugün İstanbul'daki Pera Müzesi'nde sergileniyor.", "", 95, 0.68f, 4, 0.8f),
                S("Bolum07_Aycicekleri", "07_aycicekleri.png", "Ayçiçekleri", true, "Vincent van Gogh", "1888",
                    "Van Gogh ayçiçeklerini arkadaşının odasını süslemek için resmetti. Sarının onlarca tonunu bul!", "", 95, 0.68f, 4, 0.9f),
                S("Bolum08_GrandeJatte", "08_grande_jatte.png", "La Grande Jatte Adasında Bir Pazar Öğleden Sonrası", true, "Georges Seurat", "1884-1886",
                    "Seurat bu dev tabloyu sayısız minik renkli noktayla yaptı. Bu tekniğe noktacılık denir.", "", 90, 0.66f, 5, 0.9f),
                S("Bolum09_YildizliGece", "09_yildizli_gece.png", "Yıldızlı Gece", true, "Vincent van Gogh", "1889",
                    "Van Gogh bu gökyüzünü kaldığı odanın penceresinden gördüğü manzaradan ilham alarak boyadı. Kıvrım kıvrım fırça izlerine dikkat!", "", 90, 0.64f, 5, 0.9f),
                S("Bolum10_Opucuk", "10_opucuk.png", "Öpücük", true, "Gustav Klimt", "1907-1908",
                    "Klimt bu tabloda gerçek altın yaprak kullandı. Desenler çok küçük, büyüteci kullan!", "", 85, 0.64f, 6, 0.9f),
                S("Bolum11_Kandinsky", "11_kandinsky_daireler.png", "Eş Merkezli Dairelerle Kareler", true, "Vassily Kandinsky", "1913",
                    "Kandinsky renklerin müzik gibi duygular uyandırdığına inanırdı. Her kare ayrı bir renk şarkısı!", "", 85, 0.60f, 6, 0.95f)
            };
        }

        /// <summary>Eksik bolum dosyalarini olusturur. Var olan bolumlerin ayarlarina dokunmaz.</summary>
        public static void CreateLevels()
        {
            EnsureFolder(Root + "/Data/Levels");
            string dbPath = Root + "/Resources/LevelDatabase.asset";
            var db = Load<LevelDatabase>(dbPath);
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<LevelDatabase>();
                AssetDatabase.CreateAsset(db, dbPath);
            }
            foreach (var s in Specs())
            {
                string path = Root + "/Data/Levels/" + s.asset + ".asset";
                var ld = Load<LevelData>(path);
                if (ld != null)
                {
                    if (!db.levels.Contains(ld)) db.levels.Add(ld);
                    continue;
                }
                var tex = Load<Texture2D>(Root + "/Art/Paintings/" + s.image);
                if (tex == null) continue;
                ld = ScriptableObject.CreateInstance<LevelData>();
                ld.levelName = s.name;
                ld.description = s.desc;
                ld.painting = tex;
                ld.isFamousPainting = s.famous;
                ld.artist = s.artist;
                ld.paintingTitle = s.name;
                ld.year = s.year;
                ld.funFact = s.fact;
                ld.timeLimit = s.time;
                ld.passThreshold = s.threshold;
                ld.difficulty = s.difficulty;
                ld.characterScale = s.scale;
                AssetDatabase.CreateAsset(ld, path);
                db.levels.Add(ld);
            }
            db.levels.RemoveAll(l => l == null);
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
        }

        // ================================================================== prefablar

        public static void CreatePrefabs()
        {
            EnsureFolder(PrefabDir);

            var loadingCanvas = UIFactory.CreateCanvas("YuklemeEkrani", 500);
            loadingCanvas.gameObject.AddComponent<LoadingScreen>().Build();
            var loading = SavePrefab(loadingCanvas.gameObject, "YuklemeEkrani");

            var story = NewUI("HikayeOynatici");
            story.AddComponent<StoryPlayer>().Build();
            var storyPrefab = SavePrefab(story, "HikayeOynatici");

            var card = NewUI("BolumKarti");
            card.AddComponent<LevelCardView>().Build();
            SavePrefab(card, "BolumKarti");

            var badge = NewUI("RozetKarti");
            badge.AddComponent<BadgeCardView>().Build();
            SavePrefab(badge, "RozetKarti");

            var row = NewUI("LiderSatiri");
            row.AddComponent<LeaderRowView>().Build();
            SavePrefab(row, "LiderSatiri");

            var player = NewUI("OyuncuButonu");
            player.AddComponent<PlayerRowView>().Build();
            SavePrefab(player, "OyuncuButonu");

            var lib = Load<AssetLibrary>(LibraryPath);
            if (lib != null)
            {
                lib.loadingScreenPrefab = loading;
                lib.storyPlayerPrefab = storyPrefab;
                EditorUtility.SetDirty(lib);
            }
            AssetDatabase.SaveAssets();
        }

        static GameObject NewUI(string name)
        {
            return new GameObject(name, typeof(RectTransform));
        }

        static GameObject SavePrefab(GameObject go, string name)
        {
            string path = PrefabDir + "/" + name + ".prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        // ================================================================== sahneler

        static void BuildScenesInternal()
        {
            EnsureFolder(Root + "/Scenes");
            BuildMenuScene();
            BuildGameplayScene(GameScenePath, null, 0);
            BuildMissingLevelScenes();
            UpdateBuildSettings();
            EditorSceneManager.OpenScene(MenuScenePath);
            Debug.Log("Renkalemun: sahneler kuruldu (MainMenu, Game sablonu ve bolum sahneleri).");
        }

        /// <summary>Bolumun sahne adi: Bolum05_BuyukDalga gibi (sira + bolum dosyasinin adi).</summary>
        static string LevelSceneName(int index, LevelData lv)
        {
            string tail = lv.name;
            int us = tail.IndexOf('_');
            if (us >= 0) tail = tail.Substring(us + 1);
            tail = UIFactory.Clean(tail);
            return "Bolum" + (index + 1).ToString("00") + (string.IsNullOrEmpty(tail) ? "" : "_" + tail);
        }

        static string LevelScenePath(LevelData lv)
        {
            if (lv == null || string.IsNullOrEmpty(lv.sceneName)) return null;
            string path = LevelSceneDir + "/" + lv.sceneName + ".unity";
            return File.Exists(path) ? path : null;
        }

        /// <summary>Sahnesi olmayan her bolum icin Scenes/Bolumler altinda bir sahne kurar. Var olanlara dokunmaz.</summary>
        static int BuildMissingLevelScenes()
        {
            var db = LevelDatabase.Instance;
            if (db == null) return 0;
            EnsureFolder(LevelSceneDir);
            int made = 0;
            for (int i = 0; i < db.Count; i++)
            {
                var lv = db.Get(i);
                if (lv == null) continue;
                if (LevelScenePath(lv) != null) continue;
                string name = LevelSceneName(i, lv);
                string path = LevelSceneDir + "/" + name + ".unity";
                if (!File.Exists(path))
                {
                    BuildGameplayScene(path, lv, i);
                    made++;
                }
                lv.sceneName = name;
                EditorUtility.SetDirty(lv);
            }
            AssetDatabase.SaveAssets();
            return made;
        }

        /// <summary>Build listesi: MainMenu, bolum sahneleri (sirayla), Game sablonu.</summary>
        static void UpdateBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>();
            list.Add(new EditorBuildSettingsScene(MenuScenePath, true));
            var db = LevelDatabase.Instance;
            if (db != null)
                for (int i = 0; i < db.Count; i++)
                {
                    string path = LevelScenePath(db.Get(i));
                    if (path != null) list.Add(new EditorBuildSettingsScene(path, true));
                }
            list.Add(new EditorBuildSettingsScene(GameScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
            Debug.Log("Renkalemun: Build listesinde " + list.Count + " sahne var.");
        }

        /// <summary>Bolum sahnelerinde yalnizca OyunArayuzu'nu yeniden kurar.</summary>
        static void RefreshLevelSceneUI()
        {
            var db = LevelDatabase.Instance;
            if (db == null) return;
            for (int i = 0; i < db.Count; i++)
            {
                string path = LevelScenePath(db.Get(i));
                if (path == null) continue;
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var gc = UnityEngine.Object.FindAnyObjectByType<GameplayController>();
                if (gc == null) continue;
                var old = UnityEngine.Object.FindAnyObjectByType<GameHUD>();
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
                var uiCanvas = UIFactory.CreateCanvas("OyunArayuzu", 10);
                var hud = uiCanvas.gameObject.AddComponent<GameHUD>();
                hud.Build(gc);
                gc.hud = hud;
                EditorUtility.SetDirty(gc);
                EditorSceneManager.SaveScene(scene);
            }
        }

        static GameObject Group(string name)
        {
            return new GameObject(name);
        }

        static void Managers(Transform parent)
        {
            var audio = new GameObject("SesYoneticisi");
            audio.transform.SetParent(parent, false);
            audio.AddComponent<AudioSource>();
            audio.AddComponent<AudioSource>();
            var am = audio.AddComponent<AudioManager>();
            var so = new SerializedObject(am);
            var sources = audio.GetComponents<AudioSource>();
            so.FindProperty("music").objectReferenceValue = sources[0];
            so.FindProperty("sfx").objectReferenceValue = sources[1];
            so.ApplyModifiedPropertiesWithoutUndo();
            sources[0].playOnAwake = false;
            sources[0].loop = true;
            sources[1].playOnAwake = false;

            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.transform.SetParent(parent, false);
        }

        /// <summary>
        /// Menu sahnesi yeniden kurulmadan once, ziyaretci kartina elle konmus fotografi Varlik Kutuphanesi'ne kaydeder.
        /// Boylece kullanicinin vesikalik fotografi sahne yeniden kurulsa da kaybolmaz.
        /// </summary>
        static void CaptureVisitorPhoto()
        {
            var lib = Load<AssetLibrary>(LibraryPath);
            if (lib == null || !File.Exists(MenuScenePath)) return;
            EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
            foreach (var img in Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (img.name != "Resim" || img.sprite == null) continue;
                bool inCard = false;
                for (Transform t = img.transform; t != null; t = t.parent) if (t.name == "ZiyaretciKarti") inCard = true;
                if (!inCard) continue;
                bool isThumb = false;
                for (int i = 0; i < 6; i++) if (img.sprite == lib.PoseThumb(i)) isThumb = true;
                if (isThumb || img.sprite == lib.visitorPhoto) continue;
                lib.visitorPhoto = img.sprite;
                EditorUtility.SetDirty(lib);
                AssetDatabase.SaveAssets();
                Debug.Log("Renkalemun: ziyaretci kartindaki fotograf korundu: " + img.sprite.name);
            }
        }

        static void BuildMenuScene()
        {
            CaptureVisitorPhoto();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGroup = Group("Kamera");
            var cam = NewCamera(camGroup.transform);
            cam.orthographicSize = 5f;
            cam.gameObject.AddComponent<AudioListener>();

            var managers = Group("Yoneticiler");
            Managers(managers.transform);

            var canvas = UIFactory.CreateCanvas("MenuArayuzu", 10);
            var menu = canvas.gameObject.AddComponent<MainMenuController>();
            menu.levelCardPrefab = Load<GameObject>(PrefabDir + "/BolumKarti.prefab").GetComponent<LevelCardView>();
            menu.badgeCardPrefab = Load<GameObject>(PrefabDir + "/RozetKarti.prefab").GetComponent<BadgeCardView>();
            menu.leaderRowPrefab = Load<GameObject>(PrefabDir + "/LiderSatiri.prefab").GetComponent<LeaderRowView>();
            menu.playerRowPrefab = Load<GameObject>(PrefabDir + "/OyuncuButonu.prefab").GetComponent<PlayerRowView>();
            menu.Build();
            EditorSceneManager.SaveScene(scene, MenuScenePath);
        }

        /// <summary>
        /// Oyun sahnesi kurar. sceneLevel bos ise sablon sahne (menude secilen bolumu oynatir),
        /// dolu ise o bolumun kendi sahnesi (tablo, cerceve ve Renk sahnede yerlestirilmis olarak).
        /// </summary>
        static void BuildGameplayScene(string path, LevelData sceneLevel, int previewIndex)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lib = AssetLibrary.I;

            var camGroup = Group("Kamera");
            var cam = NewCamera(camGroup.transform);
            cam.gameObject.AddComponent<AudioListener>();
            var zoom = cam.gameObject.AddComponent<CameraZoom>();

            var managers = Group("Yoneticiler");
            var gc = new GameObject("OyunYoneticisi").AddComponent<GameplayController>();
            gc.transform.SetParent(managers.transform, false);
            Managers(managers.transform);

            var gallery = Group("Galeri");
            var wall = NewSprite("GaleriDuvari", gallery.transform, lib.galleryWall, -20);
            var frame = NewSprite("Cerceve", gallery.transform, lib.frame, -5);
            var paintGo = new GameObject("Tablo");
            paintGo.transform.SetParent(gallery.transform, false);
            var paintSr = paintGo.AddComponent<SpriteRenderer>();
            var canvasComp = paintGo.AddComponent<PaintingCanvas>();

            var renkGo = new GameObject("Renk");
            renkGo.transform.SetParent(gallery.transform, false);
            var renkSr = renkGo.AddComponent<SpriteRenderer>();
            renkSr.sprite = lib.characterPreview;
            renkSr.sortingOrder = 10;
            var shade = NewSprite("Golge", renkGo.transform, null, 11);
            var heat = NewSprite("IsiHaritasi", renkGo.transform, null, 12);
            var lines = NewSprite("Cizgiler", renkGo.transform, null, 13);
            var ch = renkGo.AddComponent<PaintableCharacter>();
            var cso = new SerializedObject(ch);
            cso.FindProperty("shadeRenderer").objectReferenceValue = shade;
            cso.FindProperty("outlineRenderer").objectReferenceValue = lines;
            cso.FindProperty("heatmapRenderer").objectReferenceValue = heat;
            cso.ApplyModifiedPropertiesWithoutUndo();

            var cursor = NewSprite("FircaImleci", gallery.transform, lib.ring, 50);
            cursor.enabled = false;
            var dot = NewSprite("RenkNoktasi", gallery.transform, lib.dot, 51);
            dot.enabled = false;
            var lens = NewSprite("Buyutec", gallery.transform, lib.lens, 60);
            lens.enabled = false;

            gc.paintingCanvas = canvasComp;
            gc.character = ch;
            gc.cameraZoom = zoom;
            gc.wall = wall;
            gc.frame = frame;
            gc.brushCursor = cursor;
            gc.colorDot = dot;
            gc.searchLens = lens;

            gc.sceneLevel = sceneLevel;
            gc.useSceneLayout = sceneLevel != null;

            // Duzenleme gorunumu: tablo, cerceve ve Renk oyundaki boylariyla sahnede gorunsun
            var db = LevelDatabase.Instance;
            LevelData lv = sceneLevel != null ? sceneLevel : (db != null && db.Count > previewIndex ? db.Get(previewIndex) : null);
            Sprite preview = lv != null && lv.painting != null ? Load<Sprite>(AssetDatabase.GetAssetPath(lv.painting)) : null;
            Vector2 ps = gc.paintingWorldSize;
            if (preview != null)
            {
                paintSr.sprite = preview;
                Vector2 size = preview.bounds.size;
                float k = Mathf.Min(gc.paintingWorldSize.x / size.x, gc.paintingWorldSize.y / size.y);
                paintGo.transform.localScale = new Vector3(k, k, 1f);
                ps = size * k;
            }
            frame.drawMode = SpriteDrawMode.Sliced;
            frame.size = ps + Vector2.one * gc.frameWorldBorder * 2f;
            frame.transform.position = new Vector3(0, 0, 0.1f);
            if (wall.sprite != null)
            {
                Vector2 ws = wall.sprite.bounds.size;
                float s = Mathf.Max(34f / ws.x, 20f / ws.y);
                wall.transform.localScale = new Vector3(s, s, 1f);
                wall.transform.position = new Vector3(0, 1.2f, 0.5f);
            }
            float charScale = lv != null ? lv.characterScale : 0.85f;
            renkGo.transform.localScale = Vector3.one * charScale;
            // Renk'in baslangic yeri: tablonun sol-orta kismi (bolum sahnesinde istedigin yere tasiyabilirsin)
            renkGo.transform.position = new Vector3(-ps.x * 0.22f, -ps.y * 0.05f, 0f);

            var uiCanvas = UIFactory.CreateCanvas("OyunArayuzu", 10);
            var hud = uiCanvas.gameObject.AddComponent<GameHUD>();
            hud.Build(gc);
            gc.hud = hud;

            EditorSceneManager.SaveScene(scene, path);
        }

        static SpriteRenderer NewSprite(string name, Transform parent, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        static Camera NewCamera(Transform parent)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0, 0, -10);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Theme.Wall;
            return cam;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }

    /// <summary>Ilk kurulumda hikaye sekanslarina yazilan metinler. Sonra Data/Story altindaki dosyalardan duzenlenir.</summary>
    public static class StoryTexts
    {
        public const string IntroTitle = "Sekans 1: Renksiz Manken";
        public const string GalleryTitle = "Sekans 2: Ünlü Tablolar Galerisi";
        public const string EndingTitle = "Sekans 3: Renk Ustası";

        public static readonly string[][] Intro =
        {
            new[] { "s_museum", "", "Gece yarısı olmuştu. Müzenin son ziyaretçisi de gitmiş, ışıklar tek tek sönmüştü. Salonlarda yalnızca tablolar ve ay ışığı kalmıştı." },
            new[] { "s_workshop", "", "Müzenin resim atölyesinde, ressamların çizim yaparken kullandığı ahşap bir manken duruyordu. Bembeyazdı. O gece mankenin gözleri yavaşça açıldı." },
            new[] { "s_workshop", "renk", "Neredeyim ben? Duvardaki tablolar rengarenk ama ben bembeyazım! Bana Renk diyebilirsiniz. Belki bir gün bu isme layık olurum." },
            new[] { "s_owl", "bilge", "Hu hu! Ben müzenin gece bekçisi Baykuş Bilge'yim. Her gece fenerimi yakar, tablolarla saklambaç oynarım. Ebe hep benim, büyütecimden hiçbir şey kaçmaz!" },
            new[] { "s_owl", "renk", "Ben de oynamak istiyorum! Ama bu kadar beyazken nereye saklansam beni hemen bulursun." },
            new[] { "s_pencils", "kutu", "Psst! Rafa bak, buradayım! Ben bir Faber-Castell kutusuyum. Ailemiz 1761'den beri ressamlara renk taşıyor. İçimde kuru boyalar, pastel boyalar, keçeli kalemler ve sulu boyalar var." },
            new[] { "s_pencils", "kutu", "Kuru boya ince ayrıntılar içindir, pastel boya yumuşak geçişler. Keçeli kalem canlı ve net boyar, sulu boya ise kat kat koyulaşır. Hangisini ne zaman kullanacağını bilen en iyi saklanır!" },
            new[] { "s_paintself", "renk", "Buldum! Kendimi tablonun renkleriyle boyarsam onun bir parçası olurum. O zaman Baykuş Bilge beni asla göremez!" },
            new[] { "s_paintself", "bilge", "Cesur bir fikir! Kural basit: Tabloda bir yere saklan, poz seç ve kendini boya. Süre bitince büyütecimle arayacağım. Tabloya yeterince benzersen kazanırsın, benzemezsen seni yakalarım!" }
        };

        public static readonly string[][] Gallery =
        {
            new[] { "s_gallery", "bilge", "İlk turu sen kazandın! Doğrusu seni hiç göremedim. Ama asıl oyun şimdi başlıyor." },
            new[] { "s_gallery", "", "Bilge fenerini kaldırdı ve Renk'i Ünlü Tablolar Galerisi'ne götürdü. Duvarlarda Mondrian'ın çizgileri, Monet'nin gün doğumu, Hokusai'nin dalgası ve Van Gogh'un ayçiçekleri vardı." },
            new[] { "s_gallery", "bilge", "Bu tabloları dünyanın en ünlü ressamları yaptı. Her tablo bir öncekinden daha karışık, süre ise daha kısa. Bakalım bunlarda da saklanabilecek misin?" },
            new[] { "s_pencils", "kutu", "Unutma, usta ressamlar renklerini önce dikkatle seçer. Damlalıkla tablodan rengi al, sonra benim kalemlerimden en uygununu kullan. Kenarlarını boyamayı da unutma!" },
            new[] { "s_paintself", "renk", "Büyüteçle yaklaşıp en küçük ayrıntıyı bile boyayacağım. Kalemlerim hazır, ben de hazırım!" }
        };

        public static readonly string[][] Ending =
        {
            new[] { "s_medal", "", "Son tabloda da Bilge'nin büyüteci Renk'in üzerinden geçip gitti. Renk bütün gece on tabloda saklanmış, bir kez bile yakalanmamıştı." },
            new[] { "s_medal", "bilge", "Hu hu! Yıllardır bu müzenin ebesiyim, ilk kez yenildim. Bu altın fırça madalyası artık senin. Sen gerçek bir Renk Ustasısın!" },
            new[] { "s_medal", "renk", "Teşekkürler Bilge! Ama sabah olmak üzere. Müze açılınca ne olacağım? Yine atölyede unutulmuş beyaz bir manken mi?" },
            new[] { "s_pencils", "kutu", "Artık beyaz değilsin ki! Saklandığın her tablodan üzerinde bir renk kaldı. O renkler artık senin. Onlarla ne yapacağına sen karar ver." },
            new[] { "s_own", "", "Renk atölyeye koştu ve boş bir tuval aldı. Bu kez saklanmak için değil, kendini anlatmak için boyadı: ay ışığını, Bilge'nin fenerini ve on tablonun renklerini." },
            new[] { "s_own", "bilge", "Gün doğuyor! Bu tablo ana salondaki boş duvara çok yakışır. Sen de yanında dur; artık bu müzenin bir parçasısın." },
            new[] { "s_final", "", "Sabah kapılar açıldığında ziyaretçiler ana salonda iki yenilik gördü: duvarda Renk Ustası adlı bir tablo, kaidenin üstünde de rengarenk bir manken. Altındaki plakada tek kelime yazıyordu: RENK." },
            new[] { "s_final", "", "Renk o günden sonra hiç beyaz kalmadı. Gündüzleri müzenin en renkli heykeli oldu, geceleri Bilge'yle saklambaç oynadı. SON. Şimdi sıra sende: Kalemlerini al ve kendi resmini yap!" }
        };
    }
}
