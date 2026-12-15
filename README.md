# Three Rooms

A survival-horror escape-room prototype built in **Unity 3D**, inspired by *Silent Hill* and *Resident Evil*. Explore a two-story building with fixed camera angles and tank controls, solve three distinct themed puzzles, and uncover the hidden symbol order needed to escape.

**Repository:** [arnavozc/FIT-Project-Group-31](https://github.com/arnavozc/FIT-Project-Group-31)

---

## Premise

Three rooms hide three different puzzles. Explore each room, solve its puzzle, and discover the symbols that reveal the hidden order: **Moon → Triangle → Eye**. Complete all three rooms to unlock the final exit and escape.

1. **Room 1 — The Night** *(First Floor)* → Symbol: **Moon**
2. **Room 2 — The Buried** *(Second Floor)* → Symbol: **Triangle**
3. **Room 3 — The Watcher** *(Second Floor)* → Symbol: **Eye**

---

## Gameplay Video & Project Report

* **Gameplay Demo:** [Watch the gameplay demo video on YouTube](https://www.youtube.com/watch?v=plNUTC-B2t0)
* **Project Report:** [Download the project report (PDF)](https://drive.google.com/file/d/1j8Yta8ylUiZo-ZMUuuZ3A4w2_l2ifGvO/view?usp=sharing)

---

## Controls

### Main Building Exploration (`SampleScene`)
| Key | Action |
| :--- | :--- |
| `W` / `A` / `S` / `D` | Move forward/backward and rotate the player (tank controls) |
| `E` | Interact with objects and enter puzzle rooms |

### Puzzle 2 — *The Buried* (`Puzzle2.unity`)
| Input | Action |
| :--- | :--- |
| `Left Mouse Click` | Place or remove stone weights (`1`, `2`, `3`, `4`) on the scale pan |

### Puzzle 3 — *The Watcher* (`Puzzle3.unity`)
| Key | Action |
| :--- | :--- |
| `A` / `D` or `Left` / `Right` Arrow | Decrease or increase frequency |
| `Left Shift` + `A` / `D` | Fine-tune frequency |

---

## Project Architecture & Scenes

To support modular development and isolated testing without scene merge conflicts, the main hub and standalone puzzles are split across separate scenes:

* **`SampleScene.unity`** — Two-story hub building containing the entry hall, first-floor junction (Puzzle 1 & stairwell), second-floor walkway (Puzzle 2, Puzzle 3, and Exit), fixed cameras, and interaction triggers.
* **`Puzzle2.unity`** — Standalone dark-void scene for *The Buried* (Scale of Judgment).
* **`Puzzle3.unity`** — Standalone dark-void scene for *The Watcher* (Frequency Tuner).

---

## Puzzle Mechanics

### Puzzle 2: *The Buried* (Scale of Judgment)
* A central balance scale holds a **fixed weight of `7`** on the left pan.
* Four clickable weight cubes (**`1`**, **`2`**, **`3`**, and **`4`**) sit in front of the pedestal.
* Clicking a weight toggles it onto or off the right pan. Balancing the right pan to **`7`** (e.g., `3 + 4` or `1 + 2 + 4`) for **1.0 second** levels the beam, shifts the core indicator from red to cyan, and triggers `onPuzzleSolved`.

### Puzzle 3: *The Watcher* (Frequency Tuner)
* An oscilloscope console renders a live player sine wave (starting at **`95.0 Hz`**) alongside a target reference waveform (**`265.0 Hz`**) with procedural audio feedback.
* An eye emblem above the screen tracks frequency offset horizontally via its pupil.
* Tuning within **`±6 Hz`** of `265.0 Hz` and holding for **1.5 seconds** locks the signal green and triggers `onPuzzleSolved`.

---

## Project Structure & Scripts

```text
Assets/
├── Scenes/
│   └── SampleScene.unity
├── Scripts/
│   ├── TankPlayerMovement.cs           # Tank-style player movement and rotation
│   └── PuzzleRoomTrigger.cs            # Trigger zone interaction to enter puzzle scenes
├── Puzzle2_TheBuried/
│   ├── Scenes/
│   │   └── Puzzle2.unity
│   └── Scripts/
│       ├── BuriedPrimitiveSceneRig.cs  # Auto-builds lighting, camera, scale, and weights on load
│       ├── BuriedScaleManager.cs       # Controls beam tilt physics, weight totals, and solve state
│       └── BuriedWeightItem.cs         # Handles mouse hover/click placement for each weight cube
└── Puzzle3_TheWatcher/
    ├── Scenes/
    │   └── Puzzle3.unity
    └── Scripts/
        ├── WatcherPrimitiveSceneRig.cs # Auto-builds console, oscilloscope, eye, and lights on load
        └── WatcherFrequencyManager.cs  # Handles frequency tuning, waveforms, eye tracking, and audio
