<p align="center"><img src="docs/TemplateData/logo_renkalemun.png" alt="Renkalemun" width="440"></p>

**English** | [Türkçe](README.tr.md)

A 2D painting and hiding game made with Unity 6. Place Renk, a blank mannequin, inside a famous painting, paint it to match and stay hidden from Bilge the owl.

### [▶ Play on itch.io](https://mertdmr.itch.io/renkalemun) or [on GitHub Pages](https://mertdmrr.github.io/renkalemun/)

| | |
|---|---|
| ![Main menu](Gorseller/ana_menu.jpg) | ![Painting](Gorseller/boya.jpg) |
| ![Badges](Gorseller/rozetler.jpg) | ![Result screen](Gorseller/sonuc.jpg) |

## Features

- **10 levels** based on works by Mondrian, Monet, Van Gogh, Hokusai, Osman Hamdi Bey, Seurat, Klimt and Kandinsky.
- **Painting tools:** colored pencil, pastel, felt-tip, watercolor, eraser and color picker, with undo and redo.
- **Camouflage scoring:** compares the painted character with the artwork by color, texture, distance view and edges, then shows the weak spots on a heat map.
- **Progression:** stars, 9 badges, daily quests, a leaderboard and a three-part story.

## Where to look in the code

| File | What it does |
|---|---|
| [`CamoScorer.cs`](Assets/Scripts/Gameplay/CamoScorer.cs) | Camouflage scoring in Lab color space |
| [`PaintableCharacter.cs`](Assets/Scripts/Gameplay/PaintableCharacter.cs) | Paint texture, brushes, undo/redo and heat map |
| [`GameSettings.cs`](Assets/Scripts/Data/GameSettings.cs) | All tuning values in one ScriptableObject |
| [`SaveSystem.cs`](Assets/Scripts/Core/SaveSystem.cs) | Player profiles saved as JSON |

## Run it

Open the project with Unity 6000.2.11f1, load `Assets/Scenes/MainMenu.unity` and press Play. The web build is in `docs/`; the design document (Turkish) is in `Belgeler/`.

## About

Final project for a gamification course at Istanbul Beykent University, December 2026. Design, direction and testing by Mert Demir. Code, visuals and documentation were made with AI assistance (Claude).

Faber-Castell is used as an example brand for a course assignment. This is not an official or commercial Faber-Castell product.

## Credits

- Paintings: Wikimedia Commons (public domain)
- Music: "Sheep May Safely Graze", "Easy Lemon" and "Enchanted Valley" by Kevin MacLeod ([incompetech.com](https://incompetech.com)), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- Owl sound: [Strix aluco male](https://commons.wikimedia.org/wiki/File:Strix_aluco_male.oga), Wikimedia Commons, [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/)
- UI kit and sounds: [Kenney](https://kenney.nl) (CC0), pencil sounds: [OpenGameArt](https://opengameart.org/node/132692) (CC0)
- Fonts: Nunito, Baloo 2, Patrick Hand (SIL Open Font License)
