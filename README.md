# Cake Puzzle Unity Project (Updated Unity Ads IDs)

This project template is updated with your new **Unity Ads IDs** (Rewarded, Interstitial, and Banner), **Organization Core ID**, **Android Package Name**, and **`testMode = false`** for **real (live) ads**.

## Project Configuration
- **Android Package Name:** `com.bp.cakepuzzle`
- **Organization Core ID:** `13470010647683`
- **Android Game ID:** `800570858`
- **Rewarded Placement ID:** `BP_Rewarded_Android`
- **Interstitial Placement ID:** `BP_Interstitial_Android`
- **Banner Placement ID:** `BP_Banner_Android`
- **Test Mode:** `false` (Live/Real Ads ON)

## Folder Structure
- `Assets/Scripts/CakeAdsManager.cs` – Initializes Unity Ads (`800570858`) in live mode (`testMode = false`), loads/shows **Rewarded**, **Interstitial**, and **Banner** ads.
- `Assets/Scripts/CakePuzzleGame.cs` – Cake Puzzle game logic (score, moves, target score, reward moves, interstitial on level complete).
- `Assets/Editor/CakeBuildScript.cs` – Editor build script used by GitHub Actions. Automatically sets the Android package name to `com.bp.cakepuzzle` and outputs `build/Android/CakePuzzle.apk`.
- `.github/workflows/build-android-apk.yml` – GitHub Actions workflow using GameCI to build the Android APK.

## Important Before Going Live
1. Upload these files to your GitHub repository along with Unity's `ProjectSettings/`, `Packages/`, and an enabled Scene.
2. Note: `Organization Core ID` (`13470010647683`) is used in Unity Dashboard / Cloud APIs, not inside the runtime `Advertisement.Initialize` call.
3. In Unity Dashboard, verify that:
   - Game ID `800570858` is active for **Android** and matches package name `com.bp.cakepuzzle`.
   - Placements `BP_Rewarded_Android`, `BP_Interstitial_Android`, and `BP_Banner_Android` are active.
   - Test mode is turned **off** at the dashboard level if you want real ads to serve.
4. Avoid clicking your own real ads while testing—repeated self-clicks can trigger invalid traffic flags or account restrictions.
