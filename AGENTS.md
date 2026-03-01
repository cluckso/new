# AGENTS.md

## Cursor Cloud specific instructions

### Project Overview

This is **The Quiet Machine**, a Unity 2022.3.62f3 VR melee combat dungeon crawler targeting Meta Quest. The project is built on Unity's FPS Microgame template with custom VR gameplay in `Assets/TheQuietMachine/`.

### Unity Editor

- **Required version**: Unity 2022.3.62f3 (exact match required)
- **Installation path**: `/home/ubuntu/Unity/Hub/Editor/2022.3.62f3/Editor/Unity`
- Unity Hub is installed via apt (`unityhub` package); use `xvfb-run unityhub --headless` for CLI operations
- **License required**: Unity needs a valid Personal/Plus/Pro license to open the project or build. Without a license, use the `.build-verify/` project for C# compilation checks (see below)

### C# Compilation Verification (without Unity license)

A `.build-verify/TheQuietMachine.Verify.csproj` exists for verifying C# compilation using `dotnet build` against Unity's managed assemblies. This compiles all 108 C# scripts (24 TheQuietMachine + 84 FPS template) with OVR SDK stubs:

```
cd /workspace/.build-verify && dotnet build TheQuietMachine.Verify.csproj
```

This does NOT replace a full Unity compilation but catches syntax errors, type mismatches, and missing references.

### Linting

- `dotnet format` is available for C# style checking on TheQuietMachine scripts:
  ```
  cd /workspace/.build-verify && dotnet format TheQuietMachine.Verify.csproj --verify-no-changes --include ../Assets/TheQuietMachine/
  ```
- `roslynator` CLI is installed for deeper Roslyn-based code analysis
- Formatting issues in FPS template and Drakkar (third-party) code are pre-existing and should not be fixed

### Key Caveats

- **No automated tests exist** in this project. The `com.unity.test-framework` package is included but no test assemblies or scripts have been created
- **Meta XR SDK** (`com.meta.xr.sdk.all` v85.0.0) assemblies are only available after Unity resolves packages (requires license). The `.build-verify` project uses stubs for `OVRCameraRig` and `OVRInput` types
- **Scene setup is manual**: See `Assets/TheQuietMachine/SETUP_INSTRUCTIONS.txt` for the 8-step scene/prefab setup required in the Unity Editor
- TheQuietMachine scripts compile into the default `Assembly-CSharp` (no `.asmdef`); they depend on `fps.Game` and `fps.AI` assemblies from the FPS template
- Do not commit files in `.build-verify/` — the `.gitignore` already covers `*.csproj` and `[Oo]bj/` patterns
