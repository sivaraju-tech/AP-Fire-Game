# AP FIRE GAME

An original battle-royale-style Unity prototype set around Guntur, Andhra Pradesh.
It is not a copy of Free Fire and uses no third-party game assets.

## Play in a browser

Download the [browser game ZIP](downloads/AP_FIRE_GAME_Web.zip), extract it, and
open `AP-FIRE-GAME-Web/index.html` in a modern browser. This is single-player
practice against bots; it does not provide online multiplayer. The Three.js
runtime is bundled locally, so the game does not need a third-party CDN to start.

The GitHub Pages deployment workflow is included. To activate a hosted play link,
the repository owner must enable Pages in **Settings → Pages**, select **GitHub
Actions** as the build source, and rerun the **Deploy browser game** workflow.

## Open and play

1. Install Unity 2022.3 LTS with Unity Hub.
2. In Unity Hub, choose **Add → Add project from disk** and select this repository.
3. Wait for Unity to import packages and compile the scripts. The game scene is
   generated automatically. If it is not, choose **Tools → Build AP Fire Scene**.
4. Open `Assets/Scenes/APFire.unity` if needed, then press **Play**.

## Controls

- Mobile: left joystick to move, drag on the right side to look, and tap **FIRE**
  or **RELOAD**.
- Desktop with the legacy input manager: WASD/arrow keys to move, right mouse
  button to look, left mouse button to fire, and R to reload.
- Defeat all eight bots before your health reaches zero. The safe zone shrinks
  and damages anyone outside it. **PLAY AGAIN** appears after a win or loss.

## Android

Install Android Build Support in Unity Hub, then select **File → Build Profiles
→ Android → Switch Platform → Build And Run**. Enable USB debugging on the
phone. This repository contains Unity source, not a prebuilt APK.
