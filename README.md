# ⚔️ The Lost Warrior

A 2D action game built with **Unity** and **C#**.

> 🚧 **Status: In Development.** Features, controls, and project structure may change often.

---

## 📖 About

*The Lost Warrior* is a 2D action game where you play as a warrior fighting your way through hostile enemies. The project is in its early stages, and the focus right now is on building a solid combat system and core gameplay loop.

---

## ✨ Features

### Implemented
- Player melee attack system with a cooldown timer
- Animation-driven attacks (damage is dealt at the right frame using animation events)
- Enemy health system
- Enemy knockback and stun on hit
- Enemy state system (Idle, Knockback, and more)

### Planned
- [ ] More enemy types and behaviors
- [ ] Player health and death
- [ ] Levels and progression
- [ ] UI (health bar, menus)
- [ ] Sound effects and music
- [ ] Polish and visual effects

---

## 🎮 Controls

| Action | Key |
|--------|-----|
| Move   | `TBD` |
| Attack | `TBD` |

---

## 🛠️ Built With

- [Unity](https://unity.com/) (Unity 6)
- C#
- Unity 2D Physics (`Rigidbody2D`, `Physics2D`)
- Unity Animator

---

## 🚀 Getting Started

### Prerequisites
- [Unity Hub](https://unity.com/download)
- Unity 6 (use the version listed in `ProjectSettings/ProjectVersion.txt`)
- [Git](https://git-scm.com/)

### Installation

1. Clone the repository
   ```bash
   git clone https://github.com/<your-username>/the-lost-warrior.git
   ```
2. Open **Unity Hub** and click **Add → Add project from disk**
3. Select the cloned `the-lost-warrior` folder
4. Open the project with the matching Unity version
5. Open the main scene in `Assets/Scenes/` and press **Play** ▶️

---

## 📁 Project Structure

```
Assets/
├── Scenes/        # Game scenes
├── Scripts/       # C# gameplay scripts (combat, enemies, health)
├── Animations/    # Animator controllers and animation clips
├── Sprites/       # 2D art assets
└── Prefabs/       # Player, enemies, and reusable objects
```

---

## 🗺️ Roadmap

- [x] Basic player combat
- [x] Enemy health and knockback
- [ ] Player health system
- [ ] Multiple enemy types
- [ ] First playable level
- [ ] Menus and UI
- [ ] Audio
- [ ] First playable build

---

## 🤝 Contributing

This is currently a personal project in early development. Suggestions and bug reports are welcome, so feel free to open an issue.
