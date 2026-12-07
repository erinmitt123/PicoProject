# Palette Room

A mixed reality interior design app for PICO headsets. Place true-scale furniture in your real room, pick a color palette, and watch every piece restyle using the 60-30-10 design rule. Then fine-tune any piece by hand.

## Features

- **Passthrough room:** finds the floor and walls, and keeps virtual furniture out of your real furniture. If no floor is found, you can tap the floor to set its height.
- **Furniture catalog:** about 50 piece types (sofas, beds, wardrobes, desks, lamps, plants, wall art, decor and more), most in several sizes. Pieces are built in code from rounded meshes, plus a few scanned models.
- **Palettes:** 24 preset palettes (8 curated, 16 generated from color-harmony rules) plus your own. Switching palettes sends a ripple of color across the room, and each piece takes its 60-30-10 role (dominant, secondary or accent).
- **Styles follow the palette:** each palette implies a furniture style (Scandinavian, Mid-Century, Japandi, Industrial or Boho) that sets the wood tone, metal finish and leg shape.
- **Color wheel:** build a palette from a color and its harmonies (complementary, analogous, triadic and more).
- **Per-part colors:** recolor any part of a piece, such as a sofa's cushions or a lamp's shade.
- **Hands, eyes or controllers:** grab to move, two hands to rotate (snaps in 15° steps), and look-and-pinch to select on headsets with eye tracking.
- **Room matching:** samples the colors of your real room and suggests a matching palette.
- **Lookbook and shopping list:** save looks to compare, and get a list of the pieces in the room.
- **Lighting:** a warm key light with soft shadows cast onto the real floor.
- **Spoken tutorial** and **English / Simplified Chinese** text.

## Requirements

- Unity **6000.3.24f1** with Android Build Support
- URP, XR Interaction Toolkit 3.6, PICO Unity Integration SDK (installed through `Packages/manifest.json`)
- A PICO headset (tested on a PICO Space Pro; eye-tracking selection needs a headset with eye tracking)

## Getting started

1. Open the project in Unity Hub with the version above. The build target should be **Android**.
2. Open `Assets/Scenes/PaletteRoom.unity`.
3. Press Play to try it in the Editor with the XR simulator, or build to a headset.

## Building

From the Editor: **File ▸ Build Profiles ▸ Android ▸ Build**.

From the command line (Unity must be closed):

```sh
Unity.exe -batchmode -quit -projectPath . -buildTarget Android \
  -executeMethod PaletteRoom.EditorTools.BatchBuild.Android
```

The APK is written to `Builds/PaletteRoom_<MM-DD-HHmm>.apk` and the result to `Builds/build_status.txt`. Install it with:

```sh
adb install -r Builds/PaletteRoom_<MM-DD-HHmm>.apk
```

## Editor tools

Under the **Palette Room** menu:

| Menu item | What it does |
| --- | --- |
| Rebuild Furniture Assets | Rebuilds the furniture library, scanned models and icons. |
| Rebake Furniture Icons | Re-renders only the shopping-list pictures. Run after adding or changing a piece. |
| Apply App Name and Icon | Sets the app name and icon in Player Settings. |
| Redraw App Icon | Redraws the app icon, then applies it. |

`tools/generate_narration.py` regenerates the tutorial voice clips from `Assets/PaletteRoom/Resources/Tutorial/tutorial.json` with offline text-to-speech (Kokoro or Piper). See the comment at the top of the script for setup.

## Project layout

```
Assets/PaletteRoom/
  Scripts/
    PaletteRoomApp.cs   App entry point; wires the systems together
    Furniture/          Catalog, code-built pieces, styles, grabbing
    Palette/            Palettes, presets, color harmony, room color scan
    Room/               Furniture layout, lighting and shadows
    Floor/              Floor, wall and obstacle detection
    Input/              Eye-gaze selection and hand/controller helpers
    UI/                 Panels: welcome, palette dock, color wheel, shopping list, settings
    Lookbook/           Saved looks and the reveal sequence
    Localization/       English source text and Chinese translations
    Audio/, Save/, Briefs/, Dev/
  Editor/               Build script and asset tools
  Resources/            Shaders, tutorial text and voice clips
  Icons/                Baked shopping-list pictures
Builds/                 APKs and build logs (not committed)
tools/                  Narration generator
```

## Adding a furniture piece

1. Add the kind to `FurnitureKind` in `FurnitureFactory.cs` and a builder in `FurnitureFactory.More.cs`. Name its paintable zones; zone names are what the user sees.
2. Add catalog entries (sizes, category, real-world dimensions) and a size range in `FurnitureCatalog.cs`.
3. Add Chinese translations for the new names, categories, sizes and zone names in `Localization/Strings.Zh.cs`. Keys must be unique.
4. Run **Palette Room ▸ Rebake Furniture Icons**.

See `PALETTE_ROOM_SPEC.md` for the original design spec.
