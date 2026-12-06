# 🎮 CLEITO 2D

<p align="center">
  <strong>A 2D action-platformer game built in Unity with C#</strong><br>
  <em>Um jogo 2D de ação e plataforma desenvolvido na Unity com C#</em>
</p>

<p align="center">
  <a href="#-english">🇺🇸 English</a> •
  <a href="#-português">🇧🇷 Português</a>
</p>

---

## 🇺🇸 English

### 📖 About the Game
**CLEITO 2D** is a 2D action-platformer built in Unity (C#), focusing on responsive movement, projectile combat, enemy encounters, and a multi-pattern final boss fight with a celebratory end-of-stage sequence.

Developed as part of the **Projeto Integrador Extensionista II (PIE II)** module at **UNIMAR**.

### ✨ Key Features
* **Movement & Survival:** Horizontal movement, jump, double jump, starting health system (`3 HP`), temporary invulnerability frames after taking damage, and `GameManager` state integration.
* **Projectile Combat:** Directional shooting (`Fire1`) spawned from `firepoint` with configurable speed, lifetime, and hit detection against standard enemies, the final boss, and environment layers.
* **Final Boss Fight (`FinalBossController`):**
  * **Stats & Animations:** `5 HP`, smooth sine-wave hovering motion, and `Animator` states (`Idle`, `Blink`, `Hit`, `SlamAttack`).
  * **Vertical Spike Wall Attack:** Ground slam with acceleration, impact `CameraShake`, and a gapped falling wall of spikes that requires precise positioning to dodge.
  * **Horizontal Spike Wall Attack:** Alternating impact points (`HorizontalPointA` / `HorizontalPointB`) with camera shake and a horizontal spike wall sweeping across the arena.
* **Gran Finale & Victory Screen:** Defeating the boss triggers an explosion, continuous camera shake, and spawns the trophy (`END`). Collecting the trophy stops the shake, opens the **WIN** panel displaying the player's score, and launches falling confetti particles.

### 🎮 Controls
| Action | Input / Key |
| :--- | :--- |
| **Move Left / Right** | `A` / `D` or `Left` / `Right` Arrow Keys |
| **Jump / Double Jump** | `Space` |
| **Shoot Projectile** | `Left Mouse Button` / `Ctrl` (`Fire1`) |

### 📂 Project Structure
```text
CLEITO-2D/
├── Assets/
│   ├── Animations/       # Player, enemy, and final boss Animator controllers & clips
│   ├── Prefabs/          # Projectiles, explosions, and reusable stage objects
│   ├── Scenes/           # Main menu, gameplay stages, and final boss arena
│   ├── Scripts/          # C# gameplay scripts (Player, FinalBossController, CameraShake, etc.)
│   └── Sprites/          # 2D characters, tilesets, hazards, and UI elements
├── Packages/             # Unity package dependencies
└── ProjectSettings/      # Input, physics layers, and project configurations
