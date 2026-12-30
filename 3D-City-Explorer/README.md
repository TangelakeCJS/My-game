# 3D City Explorer — Unity project

A small, original 3D city-exploration prototype for Android. It includes a procedural modern city, a controllable character, walking/running/jumping, and first-/third-person camera switching.

## Requirements
- Unity **2022.3 LTS** (or a compatible newer Unity version)
- Android Build Support installed in Unity Hub (SDK, NDK and OpenJDK)
- The built-in Unity UI module (included with Unity)

## Create the demo scene
1. Open this folder as a Unity project.
2. Wait for Unity to import scripts.
3. In the Unity menu choose **City Explorer → Create Demo Scene**.
4. Open `Assets/Scenes/CityExplorer.unity`.
5. Press Play to test with keyboard (WASD / arrow keys, Shift to run, Space to jump, C to switch camera).

The city and its objects are generated from primitives at runtime, so no paid assets are required.

## Android build
1. In Unity Hub, install Android Build Support for your Unity editor.
2. In Unity open **File → Build Settings**, select **Android**, then **Switch Platform**.
3. Make sure `Assets/Scenes/CityExplorer.unity` is in Scenes In Build.
4. Set orientation to Landscape in Player Settings.
5. Connect an Android device with USB debugging enabled, or choose Build to create an APK.

## Mobile controls
- Left virtual joystick: move.
- RUN: hold to run.
- JUMP: tap to jump.
- CAMERA: switch between third-person and first-person views.

## Scope
This is a first playable foundation, not a finished commercial open-world game. It does not yet include vehicles, missions, pedestrians, traffic, or detailed interiors. The scene is generated procedurally and can be expanded with original models, animations, sound, and more city districts.

## Project layout
- `Assets/Scripts/CityExplorer/`: runtime gameplay and procedural city.
- `Assets/Editor/CityExplorer/`: editor menu command that creates the demo scene.
- `ProjectSettings/ProjectVersion.txt`: suggested Unity editor version.
- `Packages/manifest.json`: minimal package manifest.
