## PROJECT 2 PROCEDURES

Use this checklist to complete the Battle Queue System project. This assignment builds on your CircularQueue and focuses on implementing a simple turn-based combat simulator driven by a circular queue.

### Prerequisites
- Install the .NET 8 SDK.
- Have Git ready if you plan to use the Git workflow.
- Open the repository in a code editor (VS Code recommended).

## Workflows

### Option A: Clone with Git and work locally
1. Clone your repository and open it:
```bash
git clone <your-repo-url>
cd <your-repo-folder>
```
2. Read **every section** of `Project_Instructions.md`. Understand:
   - The combat model and team rules
   - How turn order is determined by Speed using a circular queue
   - The requirements for each of the 13 problems (Combatant, BattleSystem, sorting, battle loop)
3. Add and implement files in `proj-2/`:
   - Copy your `CircularQueue.cs` from Project 1 into `proj-2/`
   - Create `BattleSystem.cs` containing the `Combatant` and `BattleSystem` classes
   - Work through Problems 1–13 sequentially
4. Test frequently as you implement each problem:
```bash
dotnet run --project proj-2
```
5. Once all tests pass, commit and push:
```bash
git add proj-2/CircularQueue.cs proj-2/BattleSystem.cs
git commit -m "Complete Project 2: Battle Queue System"
git push origin main
```

### Option B: Download ZIP, work locally, then paste into GitHub
1. Download the repository ZIP from GitHub and extract it.
2. Open the folder in your editor and read `Project_Instructions.md`.
3. Create and test locally:
```bash
cd proj-2
dotnet run
# Copy CircularQueue.cs from Project 1 and add BattleSystem.cs
# Implement Problems 1–13 and verify all tests pass
```
4. Upload your changes through GitHub's web editor:
   - Navigate to the `proj-2/` folder
   - Click "Add file" → "Create new file"
   - Add `CircularQueue.cs` and `BattleSystem.cs`
   - Paste in your verified code and commit

## Running and building
- From `proj-2/`: `dotnet run`
- From repository root: `dotnet run --project proj-2`
- Optional check: `dotnet build --project proj-2`

## What to create
- `proj-2/CircularQueue.cs` (copy from your Project 1 solution)
- `proj-2/BattleSystem.cs` (new; contains `Combatant` and `BattleSystem`)
- `Program.cs` and `proj-2.csproj` are already provided

## What to submit
- Confirm `proj-2/CircularQueue.cs` and `proj-2/BattleSystem.cs` are pushed to your repository.
- Verify all tests pass when running the project.
- Files should contain a working `CircularQueue`, `Combatant`, and `BattleSystem` that satisfy all problems.

## Important Reminders
- Work sequentially through Problems 1–13—don't skip ahead.
- Test after implementing each problem using the provided test file.
- Pay special attention to:
  - Manual sort in `InitializeTurnOrder()` (descending Speed; no `Array.Sort()`)
  - Damage, bounds, and validation rules in `Combatant`
  - Skipping dead combatants during `ProcessTurn()` and correct re-enqueue behavior
- The `proj-2/Program.cs` file contains comprehensive tests for each problem.
- Each problem's test section prints ✓ or throws an assertion to guide you.

## Problem Implementation Order
Follow this sequence for best results:
1. Problems 1–2: `Combatant` constructor and validation
2. Problem 3: `GetDisplayInfo()`
3. Problem 4: `TakeDamage()`
4. Problem 5: `IsAlive()`
5. Problems 6–7: `BattleSystem` structure + constructor
6. Problem 8: `InitializeTurnOrder()` (manual sort by Speed desc, enqueue alive only)
7. Problem 9: `ProcessTurn()` (target opposing team at random)
8. Problem 10: `IsBattleOver()`
9. Problem 11: `GetWinningTeam()`
10. Problem 12: `DisplayBattleState()`
11. Problem 13: `RunBattle()`

## Common Pitfalls to Avoid
- Forgetting to include `CircularQueue.cs` in `proj-2/` so it compiles with the project
- Using built-in sorting for Problem 8 (must implement manually)
- Letting HP drop below 0 or allowing 0/negative stats in `Combatant`
- Re-enqueuing defeated combatants or selecting dead targets
- Not grouping output by team in `DisplayBattleState()`
