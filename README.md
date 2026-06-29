# 🍳 Kitchen Chaos

<div align="center">

![Kitchen Chaos Banner](https://img.shields.io/badge/Unity-Kitchen%20Chaos-orange?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Unity](https://img.shields.io/badge/Unity-100000?style=for-the-badge&logo=unity&logoColor=white)

**A fast-paced cooking simulation game built with Unity**

[![Demo Video](https://img.shields.io/badge/▶%20Watch%20Demo-FF0000?style=for-the-badge&logo=youtube&logoColor=white)](https://drive.google.com/file/d/1dxaEISmMunejjktbXmfiYs3Y1NrOdnKh/view?usp=sharing)

</div>

---

## 📖 About the Game

**Kitchen Chaos** is an exciting, fast-paced cooking simulation game where players manage a busy kitchen, prepare recipes, and deliver orders before time runs out. Inspired by the popular *Overcooked* series, this game challenges your multitasking skills and reflexes as you race against the clock to satisfy hungry customers.

Chop ingredients, cook meals, plate dishes, and deliver orders — all while managing the chaos of a real restaurant kitchen!

---

## 🎮 Demo

> Click the button below to watch the full gameplay demo:

[![Watch the Demo](https://img.shields.io/badge/🎬%20Watch%20Gameplay%20Demo-blue?style=for-the-badge)](https://drive.google.com/file/d/1dxaEISmMunejjktbXmfiYs3Y1NrOdnKh/view?usp=sharing)

---

## ✨ Features

- 🧑‍🍳 **Player-controlled chef** with smooth movement and animations
- 🥗 **Multiple recipes** using Scriptable Objects for easy data management
- 🔪 **Interactive counters** — Cutting Counter, Stove, Plates, Trash, and more
- 📦 **Kitchen object system** with pick-up and drop mechanics
- 🍽️ **Delivery system** with order management and scoring
- ⏱️ **Countdown timer** to add pressure and excitement
- 🔊 **Sound & Music Manager** for immersive audio experience
- 🎨 **URP (Universal Render Pipeline)** for polished visuals and shaders
- 🖥️ **Full UI system** — Main Menu, Game Over, Pause, and HUD
- 🎮 **New Input System** support (Keyboard & Mouse / Gamepad ready)
- ♻️ **Scene loading** with smooth transitions

---

## 🕹️ Controls

| Action | Keyboard |
|--------|----------|
| Move | `W` `A` `S` `D` / Arrow Keys |
| Interact | `E` |
| Interact (Alternate) | `F` |
| Pause | `Escape` |

> Gamepad support is also available via Unity's New Input System.

---

## 🏗️ Project Structure

```
Assets/
├── Animations/             # Player and object animations
├── Prefabs/                # Reusable game object prefabs
├── Scenes/                 # Game scenes (MainMenu, Game, Loading)
├── Scripts/
│   ├── Counters/           # Counter interaction scripts (Cutting, Stove, etc.)
│   ├── SO Scripts/         # Scriptable Object definitions (Recipes, KitchenObjects)
│   ├── UI/                 # All UI scripts (HUD, Menus, Popups)
│   ├── Player.cs           # Player movement and interaction logic
│   ├── KitchenGameManager.cs  # Core game state management
│   ├── DeliveryManager.cs  # Order spawning and delivery validation
│   ├── SoundManager.cs     # SFX management
│   ├── MusicManager.cs     # Background music control
│   └── ...
├── Scriptable Objects/     # Recipe and ingredient data assets
├── Settings/               # URP and render pipeline settings
├── Shaders/                # Custom shaders
└── _Assets/                # Art assets, models, textures
```

---

## 🚀 Getting Started

### Prerequisites

- **Unity** 2022.3 LTS or newer
- **Universal Render Pipeline (URP)** package
- **TextMeshPro** package
- **Input System** package

### How to Run

1. **Clone the repository:**
   ```bash
   git clone https://github.com/mhuzaifabilal01-byte/Kitchen-Chaos.git
   ```

2. **Open in Unity:**
   - Launch Unity Hub
   - Click **Add** and browse to the cloned folder
   - Open the project

3. **Load the Main Scene:**
   - In Unity, navigate to `Assets/Scenes/`
   - Open `MainMenuScene` or `GameScene`

4. **Press Play** and enjoy the chaos!

---

## 🧠 Architecture & Design Patterns

| Pattern | Usage |
|--------|-------|
| **Singleton** | `KitchenGameManager`, `DeliveryManager`, `SoundManager` |
| **Scriptable Objects** | Recipe data, KitchenObject definitions |
| **Interfaces** | `IKitchenObjectParent`, `IHasProgress` for modular design |
| **Event System** | C# events/actions for decoupled communication |
| **State Machine** | Game states: Waiting, CountdownToStart, GamePlaying, GameOver |

---

## 📦 Technologies Used

- **Unity** (Game Engine)
- **C#** (Programming Language)
- **Universal Render Pipeline (URP)** (Rendering)
- **Unity New Input System** (Input Handling)
- **TextMeshPro** (UI Text Rendering)
- **Scriptable Objects** (Data Architecture)

---

## 👤 Author

**Muhammad Huzaifa Bilal**

[![GitHub](https://img.shields.io/badge/GitHub-100000?style=for-the-badge&logo=github&logoColor=white)](https://github.com/mhuzaifabilal01-byte)

---

## 📄 License

This project is for educational and portfolio purposes.

---

<div align="center">
Made with love using Unity
</div>
