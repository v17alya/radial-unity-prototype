# Radial Prototype

A portrait mobile prototype: you steer a vortex that swallows obstacles in front of a rising balloon.

## Getting started
- Unity 6000.3.30f1 with Android build support.
- Run `git lfs install` before cloning: art and audio live in LFS.
- Open `Assets/_Project/Content/Scenes/Main.unity` and press Play.

## Stack
- Unity 6000.3 LTS with URP, the Input System and 3D physics.
- UI Toolkit for the screens and for the text in the world.
- Reflex for dependency injection, PrimeTween for tweens.

## Project layout
- Code sits in `Assets/_Project/Code/`, one assembly per area. `Shared` is the base layer, `Game` holds the gameplay, `UI` the screens, and `App` wires everything together. An EditMode test keeps the references between areas one-way.
- Content sits in `Assets/_Project/Content/`, grouped by type.

## Checks
Every push runs the repository checks in `scripts/ci/`: meta files, GUIDs, LFS, namespaces, code policy and formatting. Unity tests run locally from the Test Runner.

## Docs
Third-party packages and their licences are listed in `docs/dependencies.md`.

## Credits
- Sounds: Kenney (https://kenney.nl), CC0.
- Music: "Happy Lullaby (song17)" by cynicmusic, CC0 (https://opengameart.org/content/happy-lullaby-song17).
- Font: Montserrat, SIL Open Font License 1.1; the licence sits next to the font.
