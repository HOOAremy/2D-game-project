# Rocket

A finished 2D survival game built with Unity and C#. Steer a rocket through six bouncing obstacles and stay clear of the walls. Each run starts with different obstacle sizes, launch directions and spins.

## How to play

- **Hold the left mouse button** to turn and accelerate toward the cursor.
- **Release** to coast. The rocket keeps its momentum, so use short bursts to change course.
- **Avoid obstacles and walls.** A single collision ends the run. Click **Restart** to play again.

You earn **10 points per second**. The game saves your best score locally with `PlayerPrefs` and displays it as **Highest**.

## Run in Unity

1. Clone or download this repository. If you downloaded a ZIP, extract it first.
2. In Unity Hub, add the project root containing `Assets`, `Packages` and `ProjectSettings`.
3. Open it with **Unity 6000.4.5f1** and wait for the packages to finish importing.
4. Open [Game.unity](Assets/Scenes/Game.unity), press **Play** and move the cursor into the Game view.

## Included builds

- **Windows** — Keep the entire [BuildRocketwindow](BuildRocketwindow/) folder together and launch `BuildRocket.exe` from inside it.
- **Web** — Serve [BuildRocket](BuildRocket/) over HTTPS with `Content-Encoding: br` for the Brotli-compressed files and `Content-Type: application/wasm` for `.wasm.br`. Opening `index.html` directly from disk can prevent the game from loading.

## How it works

- [PlayerController.cs](Assets/Scripts/PlayerController.cs) converts mouse input into thrust with `Rigidbody2D.AddForce`, tracks survival time and handles collisions and restarts.
- [Obstacle.cs](Assets/Scripts/Obstacle.cs) gives each obstacle a randomized launch force scaled by its size, limits speed and triggers impact effects.
- [UILayout.uxml](Assets/UI/UILayout.uxml) defines the score labels and restart button in Unity UI Toolkit.

[MIT License](LICENSE)
