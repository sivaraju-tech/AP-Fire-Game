# AP FIRE GAME

An original battle-royale-style Unity prototype set around Guntur, Andhra Pradesh.
It is not a copy of Free Fire and uses no third-party game assets.

## Play in a browser

The browser practice game is `index.html`. Once the GitHub Pages deployment
finishes, play at <https://sivaraju-tech.github.io/AP-Fire-Game/>. It is a
single-player practice mode against bots; it does not provide online multiplayer.
The Three.js runtime is bundled locally under `vendor/` so the game does not need
a third-party CDN to start.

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
