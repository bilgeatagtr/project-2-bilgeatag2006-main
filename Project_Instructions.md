# Battle Queue System Project

## Overview

You will implement a **turn-based battle system** that uses your **CircularQueue** to manage combat order. Multiple combatants will fight until only one side remains, with turn order determined by their speed stats.

This project builds directly on your CircularQueue implementation and is structured as a series of implementation problems. Work through them in order.

**Testing:** A `Program.cs` file with comprehensive tests is provided. Your implementation will be graded based on passing all tests in this file.

---

## How Battle Queues Work

In turn-based games, combatants take actions in a specific order. The battle queue determines who acts next.

### Basic Example

Imagine a fight between heroes and monsters:

```
Combatants:
- Alice (Speed: 12, HP: 100)
- Bob (Speed: 8, HP: 80)
- Goblin (Speed: 10, HP: 50)
- Orc (Speed: 6, HP: 120)

Turn Order (sorted by speed, highest first):
[Alice, Goblin, Bob, Orc]
```

Each round, combatants act in queue order:
1. Alice attacks → dequeue Alice, she acts, then enqueue Alice (back of the line)
2. Goblin attacks → dequeue Goblin, it acts, then enqueue Goblin
3. Bob attacks → dequeue Bob, he acts, then enqueue Bob
4. Orc attacks → dequeue Orc, it acts, then enqueue Orc
5. Repeat until one side wins!

When a combatant dies, they're removed from the queue entirely and don't get re-enqueued.

---

## Problem 1: Create the Combatant Class

Create a class called `Combatant` that represents a fighter in battle.

**Requirements:**
- Store the combatant's name (string)
- Store their team affiliation: either "Hero" or "Enemy" (string)
- Store current hit points (int) - how much health they have left
- Store maximum hit points (int) - their full health
- Store attack power (int) - how much damage they deal
- Store speed (int) - determines turn order (higher = faster)

**What you need to do:**
- Decide which properties should be public vs private
- All numeric stats should be positive values
- Current HP should never exceed maximum HP

**Properties that BattleSystem needs to access:**
The BattleSystem class will need to read (but not modify) these values:
- **Team** - to identify which combatants are enemies
- **Attack power** - to calculate damage dealt
- **Speed** - to determine turn order

You can implement these as public properties (with private setters) or as getter methods like `GetTeam()`, `GetAttackPower()`, `GetSpeed()`.

**Questions to guide your implementation:**
- Do you need both currentHitPoints and maxHitPoints stored separately, or can you derive one from the other?

**Example usage after completion:**
```csharp
Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
// Parameters: name, team, maxHitPoints, attackPower, speed
```

---

## Problem 2: Implement Combatant Constructor and Validation

Create the constructor that initializes a combatant with all their stats.

**Requirements:**
- Constructor should take: name, team, maxHitPoints, attackPower, and speed
- Set currentHitPoints equal to maxHitPoints initially (combatants start at full health)
- Validate that maxHitPoints, attackPower, and speed are all positive (greater than zero)
- Validate that team is either "Hero" or "Enemy" (case-sensitive)

**What you need to do:**
- If any numeric stat is zero or negative, throw an `ArgumentException` with a message explaining which stat is invalid
- If team is neither "Hero" nor "Enemy", throw an `ArgumentException` with a message explaining the valid options
- Make sure current HP is set correctly for a fresh combatant

**Example:**
```csharp
// Valid combatants:
Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
Combatant enemy = new Combatant("Goblin", "Enemy", 50, 8, 10);

// Invalid combatants (should throw exceptions):
Combatant invalid1 = new Combatant("Bob", "Hero", -10, 15, 12);  // Negative HP
Combatant invalid2 = new Combatant("Carol", "Villain", 100, 15, 12);  // Invalid team
```

---

## Problem 3: Implement `GetDisplayInfo()` Method

Create a method that returns a formatted string showing the combatant's current state.

**Requirements:**
- Method signature: `public string GetDisplayInfo()`
- Method should return a string in this exact format: `"[Team] Name (HP: current/max)"`
- Use the combatant's actual values for Team, Name, current HP, and max HP

**What you need to do:**
- Build a string that shows all the required information
- Make sure to use square brackets for team and parentheses for HP
- The HP should show current HP first, then a forward slash, then max HP

**Example:**
```csharp
Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
Console.WriteLine(hero.GetDisplayInfo());  
// Output: "[Hero] Alice (HP: 100/100)"

// After taking damage (we'll implement this next):
// Output: "[Hero] Alice (HP: 75/100)"
```

---

## Problem 4: Implement `TakeDamage()` Method

Create a method that reduces the combatant's current hit points when they're attacked.

**Requirements:**
- Method signature: `public void TakeDamage(int damage)`
- Subtract the damage amount from the combatant's current HP
- Current HP should never go below zero (if damage exceeds current HP, set current HP to zero)
- Damage amount should be positive

**What you need to do:**
- Validate that the damage parameter is positive (greater than zero)
- If damage is zero or negative, throw an `ArgumentException` with an appropriate message
- Apply the damage to current HP
- Make sure current HP doesn't become negative

**Example:**
```csharp
Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
hero.TakeDamage(30);
Console.WriteLine(hero.GetDisplayInfo());  
// Output: "[Hero] Alice (HP: 70/100)"

hero.TakeDamage(80);
Console.WriteLine(hero.GetDisplayInfo());  
// Output: "[Hero] Alice (HP: 0/100)" - not negative!
```

---

## Problem 5: Implement `IsAlive()` Method

Create a method that determines whether the combatant is still in the fight.

**Requirements:**
- Method signature: `public bool IsAlive()`
- Return true if the combatant has more than zero HP
- Return false if the combatant has zero HP

**What you need to do:**
- Check the combatant's current HP
- Return the appropriate boolean value

**Example:**
```csharp
Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
Console.WriteLine(hero.IsAlive());  // true

hero.TakeDamage(100);
Console.WriteLine(hero.IsAlive());  // false
```

---

## Problem 6: Create the BattleSystem Class Structure

Create a class called `BattleSystem` that manages the entire battle.

**Requirements:**
- Store a CircularQueue to manage turn order
- Store an array of all combatants that started the battle

**What you need to do:**
- Decide what instance variables you need
- Consider how you'll track both the active queue and the original combatants
- Don't implement the constructor yet - just set up the class structure

**Questions to guide your implementation:**
- Why do you need to store combatants separately from the queue?
- What happens to a combatant when they die - are they still in the original array?
- When checking victory conditions (Problem 10), will you search the queue or the original array?

---

## Problem 7: Implement BattleSystem Constructor

Create the constructor that sets up a new battle.

**Requirements:**
- Constructor should take an array of Combatant objects
- Store these combatants for later reference
- Create a CircularQueue with enough capacity for all combatants
- Validate that there are at least 2 combatants

**What you need to do:**
- Check that the combatants array isn't null or empty
- Check that there are at least 2 combatants
- Throw an `ArgumentException` with an appropriate message for invalid inputs
- Initialize your queue (it starts empty - we'll fill it in the next problem)
- Store the combatants appropriately

**Example:**
```csharp
Combatant[] fighters = new Combatant[]
{
    new Combatant("Alice", "Hero", 100, 15, 12),
    new Combatant("Bob", "Hero", 80, 12, 8),
    new Combatant("Goblin", "Enemy", 50, 10, 10)
};

BattleSystem battle = new BattleSystem(fighters);
// Battle is now ready to start
```

---

## Problem 8: Implement `InitializeTurnOrder()` Method

Create a method that fills the battle queue with combatants in speed order.

**Requirements:**
- Method signature: `public void InitializeTurnOrder()`
- Arrange combatants by speed in **descending order** (highest speed value goes first)
- Add each combatant to the queue in that order
- Only add combatants that are currently alive
- If two combatants have the same speed, their relative order doesn't matter
- **You must implement the sorting behavior yourself - do not use Array.Sort() or any built-in sorting methods**

**What you need to do:**
- Create a sorted version of your combatants array (highest speed first)
       - Feel free to implement either selection or insertion sort from Lab 7-8.      
- Loop through the sorted combatants
- Add each living combatant to your battle queue using Enqueue

**Questions to guide your implementation:**
- How do you compare two combatants to determine which has higher speed?
- What algorithm can you use to put elements in order? (Hint: compare each element with others)
- Should you modify the original combatants array or work with a copy?
- What if a combatant was defeated before battle even started (0 HP)?

**Example:**
```csharp
// Combatants: Alice(speed:12), Bob(speed:8), Goblin(speed:10)
battle.InitializeTurnOrder();
// Queue should now be: [Alice, Goblin, Bob] - fastest to slowest
```

---

## Problem 9: Implement `ProcessTurn()` Method

Create a method that executes one combatant's turn in battle.

**Requirements:**
- Method signature: `public void ProcessTurn()`
- Remove the next combatant from the front of the queue
- If that combatant is no longer alive, skip them and get the next one
- When you find a living combatant, they perform an attack
- Choose a random target from the opposing team that is still alive
- Apply damage from attacker to target (attacker's attack power becomes damage)
- If the attacker is still alive after their turn, add them back to the end of the queue

**What you need to do:**
- Dequeue the next combatant
- Check if they're alive (they might have died during someone else's turn)
- Find all living enemies of the current combatant
- Randomly select one as the target
- Apply the attacker's attack power as damage to the target
- If the attacker is still alive, enqueue them again
- (Optional but recommended) Display messages showing what happened

**Message examples (if you choose to display):**
- "Alice attacks Goblin for 15 damage!"
- "Goblin has been defeated!"

**Questions to guide your implementation:**
- What if you dequeue a dead combatant - should they take a turn?
- How do you identify which combatants are enemies? (Check what property?)
- How do you randomly select from a collection? (What class helps with random numbers?)
- Should a combatant who dies on their own turn get enqueued again?
- What if there are no living enemies left - how do you handle that case?

---

## Problem 10: Implement `IsBattleOver()` Method

Create a method that determines whether the battle has ended.

**Requirements:**
- Method signature: `public bool IsBattleOver()`
- Return true if the battle is over, false otherwise
- A battle is over when all combatants of one team are defeated
- If at least one Hero and one Enemy are both alive, the battle continues

**What you need to do:**
- Count how many living Heroes exist
- Count how many living Enemies exist
- Return true if either count is zero
- Return false if both teams have at least one living member

**Example:**
```csharp
// Battle start: Alice(Hero), Bob(Hero), Goblin(Enemy) all alive
battle.IsBattleOver();  // false - both teams have living members

// Later: Alice(alive), Bob(alive), Goblin(dead)
battle.IsBattleOver();  // true - no living Enemies
```

---

## Problem 11: Implement `GetWinningTeam()` Method

Create a method that returns which team won the battle.

**Requirements:**
- Method signature: `public string GetWinningTeam()`
- Return "Hero" if all Enemies are defeated
- Return "Enemy" if all Heroes are defeated
- Return "No Winner" if the battle isn't over yet (or if somehow both teams are eliminated)

**What you need to do:**
- Check if there are any living Heroes
- Check if there are any living Enemies
- Return the appropriate string based on who's still standing

**Example:**
```csharp
// Heroes win:
battle.GetWinningTeam();  // "Hero"

// Enemies win:
battle.GetWinningTeam();  // "Enemy"

// Battle ongoing:
battle.GetWinningTeam();  // "No Winner"
```

---

## Problem 12: Implement `DisplayBattleState()` Method

Create a method that shows the current state of all combatants in the battle.

**Requirements:**
- Method signature: `public void DisplayBattleState()`
- Display should show all combatants, organized by team
- Show all Heroes first, then all Enemies
- Use each combatant's GetDisplayInfo() method to show their current state
- Add visual separation between teams (such as a blank line or header)
- Indicate which combatants are defeated (such as adding "[DEFEATED]" after their info)

**What you need to do:**
- Loop through all combatants
- Group them by team
- For each combatant, display their info from GetDisplayInfo()
- Add some indicator after the info if IsAlive() returns false
- Add a blank line or separator between the Hero and Enemy sections

**Suggested format (you may modify as long as requirements are met):**
```
=== HEROES ===
[Hero] Alice (HP: 75/100)
[Hero] Bob (HP: 0/80) [DEFEATED]

=== ENEMIES ===
[Enemy] Goblin (HP: 30/50)
[Enemy] Orc (HP: 120/120)
```

---

## Problem 13: Implement `RunBattle()` Method

Create the main battle loop that runs the entire combat from start to finish.

**Requirements:**
- Method signature: `public void RunBattle()`
- The battle should start by setting up the turn order
- Show the initial state of all combatants before combat begins
- Execute turns repeatedly until one side has been eliminated
- After each turn, show the updated state of all combatants
- When the battle concludes, announce which team won

**What you need to do:**
You've built all the pieces - now connect them together. The battle should:
- Set up who goes first (based on speed)
- Let each combatant take their turn
- Keep going until there's a winner
- Show what's happening at each stage

**Questions to guide your implementation:**
- Which method sets up the initial turn order?
- How do you know when to stop the battle loop?
- What needs to happen inside each loop iteration?
- How do you display who won after battle ends?
- What methods have you already written that do these things?

**Example flow:**
```
=== BATTLE START ===
[Display all combatants]

Turn 1: Alice attacks Goblin for 15 damage!
[Display updated state]

Turn 2: Goblin attacks Alice for 10 damage!
[Display updated state]

... more turns ...

Turn 8: Bob attacks Orc for 12 damage!
[Enemy] Orc has been defeated!

=== BATTLE OVER ===
Winner: Hero
```

---

## Complete Example

Here's how your battle system should work when all methods are implemented:

```csharp
// Create combatants
Combatant[] fighters = new Combatant[]
{
    new Combatant("Alice", "Hero", 100, 15, 12),
    new Combatant("Bob", "Hero", 80, 12, 8),
    new Combatant("Goblin", "Enemy", 50, 10, 10),
    new Combatant("Orc", "Enemy", 120, 8, 6)
};

// Create and run the battle
BattleSystem battle = new BattleSystem(fighters);
battle.RunBattle();

// The battle will run automatically, showing:
// - Initial state
// - Each turn's action and result
// - Updated state after each turn
// - Final winner announcement
```

**Expected behavior:**
- Turn order: Alice(12) → Goblin(10) → Bob(8) → Orc(6)
- Each combatant attacks a random enemy on their turn
- Defeated combatants are removed from turn order
- Battle continues until one team is eliminated
- Victory is announced

---

## Deliverables

Submit two files:
1. **`CircularQueue.cs`** - Your queue implementation from the previous project
2. **`BattleSystem.cs`** - Contains both `Combatant` and `BattleSystem` classes

---

## Testing Your Implementation

A comprehensive test file (`Program.cs`) is provided with Debug.Assert statements for each problem. The test file includes:

- **Validation tests**: Ensures constructors properly validate inputs
- **Method tests**: Verifies each method works correctly
- **Edge case tests**: Checks boundary conditions and unusual scenarios
- **Integration tests**: Runs complete battles to verify everything works together

**How to use the test file:**
1. Implement each problem in order
2. Run the tests after completing each problem
3. If a test fails, the Debug.Assert will show which requirement isn't met
4. Fix your implementation and test again

**Test organization:**
- Each problem has its own test section
- Tests are numbered to match the problems
- Output shows ✓ for each passed test
- Failed assertions will stop execution and show an error message

**Your grade will be based on how many tests pass in the provided Program.cs file.**

---

## Extension Challenges (Optional)

If you finish early and want to enhance your battle system:

1. **Special Abilities**: Add different attack types (strong attack, weak attack, heal)
2. **Critical Hits**: Random chance for double damage
3. **Defense Stat**: Reduce incoming damage
4. **Turn Counter**: Display turn number
5. **Battle Log**: Store history of all actions in a list
6. **Status Effects**: Poison, stun, or other effects that last multiple turns
7. **Balancing**: Adjust stats so battles are more interesting

---

## Tips for Success

- **Start with Combatant**: Get the basic character working before tackling BattleSystem
- **Test incrementally**: After each problem, create a small test to verify it works
- **Use your CircularQueue methods**: Enqueue, Dequeue, IsEmpty are your friends
- **Random targets**: `Random.Next()` is useful for selecting enemies
- **Read method requirements carefully**: Pay attention to what should be returned, thrown, or displayed
- **Debug with Console.WriteLine**: Add temporary output to see what's happening
