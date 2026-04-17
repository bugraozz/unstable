# UNSTABLE

UNSTABLE is a Unity game project. This repository contains the full Unity project including project settings, packages and game assets.

## What this project is

- A Unity-based game project with block-related gameplay features (see `Assets/BlockBlastFeatures`).
- The repository includes source scripts, assets, and ProjectSettings so the project can be opened directly in Unity Editor.

## Technologies

- Unity Editor (see `ProjectSettings/ProjectVersion.txt` for the exact editor version: `m_EditorVersion: 6000.3.6f1`).
- Universal Render Pipeline (URP)
- TextMesh Pro
- Unity Input System
- C# for gameplay scripts

## Prerequisites

- Unity Editor (use the version shown in `ProjectSettings/ProjectVersion.txt` or a compatible Unity Hub installation).
- Git (and Git LFS recommended if you plan to store large binary assets).

## Quick start (open & run)

1. Clone the repository:

```bash
git clone https://github.com/bugraozz/unstable.git
```

2. (Optional) If the repository uses large files, install and fetch LFS objects:

```bash
git lfs install
git lfs pull
```

3. Open Unity Hub and add/open the cloned project folder.
4. Wait for Unity to resolve packages and import assets.
5. Open the sample scene: `Assets/Scenes/SampleScene.unity`.
6. Press Play in the Unity Editor to run the project.

## Building

- In Unity: File → Build Settings → choose your target platform, add required scenes, then click Build.

## Project structure (high level)

- `Assets/` — game assets, scripts, scenes and prefabs.
- `Packages/` — Unity package manifest used by the project.
- `ProjectSettings/` — project-wide editor settings (contains `ProjectVersion.txt`).

## Notes

- Do NOT commit the `Library/`, `Temp/`, or `Logs/` directories — these are ignored with `.gitignore`.
- If Unity prompts to upgrade the project to a different editor version, back up the project before confirming.
- Use small feature branches and open pull requests for collaborative work.

## Contact

Add contact or maintainer information here if desired.
