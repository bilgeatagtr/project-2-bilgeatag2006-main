[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/Mm8BGbCD)
## Project 2: Battle Queue System (Turn-Based Combat)

Build a simple turn-based battle simulator that uses your previously implemented **CircularQueue** to manage combat order. You will implement `Combatant` and `BattleSystem` classes and validate behavior using the provided tests in `proj-2/Program.cs`. All requirements are detailed in `Project_Instructions.md`.

### Folder structure
```
proj-2/
├── CircularQueue.cs       (you add/copy from Project 1)
├── BattleSystem.cs        (you create this)
├── Program.cs             (test file provided)
└── proj-2.csproj
Project_Instructions.md
```

### What you will do
You must read the instructions carefully, then implement and test your code:

1. Study `Project_Instructions.md` to understand the battle rules and required methods.
2. Create two source files inside `proj-2/`:
   - `CircularQueue.cs` — reuse your implementation from Project 1 (place a copy in `proj-2/`).
   - `BattleSystem.cs` — define both `Combatant` and `BattleSystem` classes.
3. Work through the 13 problems (summary below):
   - P1–P5: `Combatant` (fields/props, constructor validation, `GetDisplayInfo()`, `TakeDamage()`, `IsAlive()`)
   - P6–P7: `BattleSystem` structure and constructor
   - P8: `InitializeTurnOrder()` — sort by Speed (desc) and enqueue (implement your own sort; no `Array.Sort()`)
   - P9: `ProcessTurn()` — dequeue, target random opposing team, apply damage, re-enqueue if alive
   - P10: `IsBattleOver()` — check living members by team
   - P11: `GetWinningTeam()` — "Hero" | "Enemy" | "No Winner"
   - P12: `DisplayBattleState()` — show teams and defeated markers
   - P13: `RunBattle()` — full loop with display and winner announcement
4. Test frequently using the provided `Program.cs`:
   - Run from the repository root with `dotnet run --project proj-2`.
   - The test file prints ✓ for passing checks and uses `Debug.Assert` for failures.
5. You are done when all tests pass successfully.

- Place both `CircularQueue.cs` and `BattleSystem.cs` inside the `proj-2/` folder so they compile with `proj-2.csproj`.
- Work through problems sequentially—each builds on previous work.
- The test file guides validation for each requirement.

## Workflows

### Option A: Clone with Git and work locally
1. Ensure the .NET 9 SDK, Git, and a code editor (VS Code recommended) are installed.
2. Clone your repository:
```bash
git clone <your-repo-url>
cd <your-repo-folder>
```
3. Open the folder in your editor.
4. Read `Project_Instructions.md` end-to-end.
5. Add `proj-2/CircularQueue.cs` (copy from your Project 1 solution) and implement `proj-2/BattleSystem.cs`.
6. Run the project from the repository root to test:
```bash
dotnet run --project proj-2
```
7. Commit and push when all tests pass:
```bash
git add proj-2/CircularQueue.cs proj-2/BattleSystem.cs
git commit -m "Complete Project 2: Battle Queue System"
git push origin main
```

### Option B: Download ZIP, work locally, then paste changes into GitHub
1. Download the repository ZIP from GitHub and extract it.
2. Open the folder in your editor.
3. Carefully read `Project_Instructions.md`.
4. Work locally:
```bash
cd proj-2
dotnet run
# Add CircularQueue.cs (copied from Project 1) and implement BattleSystem.cs
# Verify all tests pass
```
5. When finished, upload your changes through GitHub's web editor:
   - Navigate to the `proj-2/` folder
   - Click "Add file" → "Create new file"
   - Add `CircularQueue.cs` and `BattleSystem.cs`
   - Paste in your verified code and commit

## Running and building
- From the project folder: `cd proj-2 && dotnet run`
- From the repository root: `dotnet run --project proj-2`
- Optional: `dotnet build --project proj-2` to confirm everything compiles cleanly

## What to submit
- Ensure `proj-2/CircularQueue.cs` (copied from your Project 1 solution) and `proj-2/BattleSystem.cs` are implemented and committed.
- Double-check on GitHub that both files are present in the `proj-2/` folder.
- All tests in `proj-2/Program.cs` should pass when you run the project.

## Project Overview

### Project 2: Battle Queue System
- Focus: Implementing a basic turn-based battle that uses a circular queue for turn order.
- Key concepts:
  - Modeling entities with fields/properties and validation
  - Queue-driven turn processing and random target selection
  - Manual sorting (descending by speed) without library calls
  - Tracking battle state, win conditions, and display output
- 13 Problems to complete (see `Project_Instructions.md` for details): P1–P13 from `Combatant` basics to `RunBattle()`
- Success: All tests pass in `proj-2/Program.cs`, demonstrating correct combat flow and queue behavior.





