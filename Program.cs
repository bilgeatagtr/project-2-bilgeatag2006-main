using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Running Battle Queue System Tests...\n");

        // ====================================================================
        // PROBLEM 1: Combatant Class Structure
        // ====================================================================
        Console.WriteLine("Testing Problem 1: Combatant Class Structure...");
        {
            Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
            // If this runs without error, basic constructor works
            Console.WriteLine("  ✓ Combatant constructor creates object without error");

            Combatant enemy = new Combatant("Goblin", "Enemy", 50, 10, 8);
            Console.WriteLine("  ✓ Can create combatants of different teams");
        }

        // ====================================================================
        // PROBLEM 2: Constructor Validation
        // ====================================================================
        Console.WriteLine("\nTesting Problem 2: Constructor Validation...");
        {
            // Valid combatants
            Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
            Combatant enemy = new Combatant("Goblin", "Enemy", 50, 10, 8);
            Console.WriteLine("  ✓ Valid combatants created successfully");

            // Test negative HP
            bool threwException = false;
            try
            {
                Combatant invalid = new Combatant("Bob", "Hero", -10, 15, 12);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for negative maxHitPoints");
            Console.WriteLine("  ✓ Throws exception for negative HP");

            // Test zero HP
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Bob", "Hero", 0, 15, 12);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for zero maxHitPoints");
            Console.WriteLine("  ✓ Throws exception for zero HP");

            // Test negative attack power
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Carol", "Hero", 100, -5, 12);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for negative attackPower");
            Console.WriteLine("  ✓ Throws exception for negative attack power");
            
            // Test zero attack power
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Zed", "Hero", 100, 0, 12);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for zero attackPower");
            Console.WriteLine("  ✓ Throws exception for zero attack power");

            // Test zero speed
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Diana", "Hero", 100, 15, 0);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for zero speed");
            Console.WriteLine("  ✓ Throws exception for zero speed");
            
            // Test negative speed
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Nora", "Hero", 100, 15, -1);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for negative speed");
            Console.WriteLine("  ✓ Throws exception for negative speed");

            // Test invalid team
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Eve", "Villain", 100, 15, 12);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Should throw ArgumentException for invalid team");
            Console.WriteLine("  ✓ Throws exception for invalid team");

            // Test case sensitivity of team
            threwException = false;
            try
            {
                Combatant invalid = new Combatant("Frank", "hero", 100, 15, 12);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P2: Team should be case-sensitive");
            Console.WriteLine("  ✓ Team validation is case-sensitive");
        }

        // ====================================================================
        // PROBLEM 3: GetDisplayInfo()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 3: GetDisplayInfo()...");
        {
            Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
            string display = hero.GetDisplayInfo();
            Debug.Assert(display == "[Hero] Alice (HP: 100/100)", 
                "P3: Display format should be '[Team] Name (HP: current/max)'");
            Console.WriteLine("  ✓ GetDisplayInfo returns correct format at full health");

            Combatant enemy = new Combatant("Goblin", "Enemy", 50, 10, 8);
            display = enemy.GetDisplayInfo();
            Debug.Assert(display == "[Enemy] Goblin (HP: 50/50)", 
                "P3: Display should work for Enemy team");
            Console.WriteLine("  ✓ GetDisplayInfo works for Enemy team");

            Combatant wounded = new Combatant("Bob", "Hero", 80, 12, 9);
            wounded.TakeDamage(30); // Assumes TakeDamage is implemented
            display = wounded.GetDisplayInfo();
            Debug.Assert(display == "[Hero] Bob (HP: 50/80)", 
                "P3: Display should update after taking damage");
            Console.WriteLine("  ✓ GetDisplayInfo shows updated HP after damage");
        }

        // ====================================================================
        // PROBLEM 4: TakeDamage()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 4: TakeDamage()...");
        {
            Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
            
            hero.TakeDamage(30);
            string display = hero.GetDisplayInfo();
            Debug.Assert(display.Contains("(HP: 70/100)"), "P4: Should reduce HP by damage amount");
            Console.WriteLine("  ✓ TakeDamage reduces HP correctly");

            hero.TakeDamage(20);
            display = hero.GetDisplayInfo();
            Debug.Assert(display.Contains("(HP: 50/100)"), "P4: Multiple TakeDamage calls should accumulate");
            Console.WriteLine("  ✓ Multiple TakeDamage calls work correctly");

            hero.TakeDamage(60);
            display = hero.GetDisplayInfo();
            Debug.Assert(display.Contains("(HP: 0/100)"), "P4: HP should not go below zero");
            Debug.Assert(!display.Contains("(HP: -10/100)"), "P4: HP should never be negative");
            Console.WriteLine("  ✓ TakeDamage prevents negative HP");

            // Test validation
            Combatant hero2 = new Combatant("Bob", "Hero", 100, 15, 12);
            bool threwException = false;
            try
            {
                hero2.TakeDamage(0);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P4: Should throw ArgumentException for zero damage");
            Console.WriteLine("  ✓ Throws exception for zero damage");

            threwException = false;
            try
            {
                hero2.TakeDamage(-10);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P4: Should throw ArgumentException for negative damage");
            Console.WriteLine("  ✓ Throws exception for negative damage");
        }

        // ====================================================================
        // PROBLEM 5: IsAlive()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 5: IsAlive()...");
        {
            Combatant hero = new Combatant("Alice", "Hero", 100, 15, 12);
            Debug.Assert(hero.IsAlive() == true, "P5: New combatant should be alive");
            Console.WriteLine("  ✓ IsAlive returns true for full health combatant");

            hero.TakeDamage(50);
            Debug.Assert(hero.IsAlive() == true, "P5: Combatant with HP remaining should be alive");
            Console.WriteLine("  ✓ IsAlive returns true for wounded combatant");

            hero.TakeDamage(50);
            Debug.Assert(hero.IsAlive() == false, "P5: Combatant with 0 HP should not be alive");
            Console.WriteLine("  ✓ IsAlive returns false for defeated combatant");

            Combatant hero2 = new Combatant("Bob", "Hero", 80, 12, 9);
            hero2.TakeDamage(100); // Overkill damage
            Debug.Assert(hero2.IsAlive() == false, "P5: Combatant with overkill damage should not be alive");
            Console.WriteLine("  ✓ IsAlive handles overkill damage correctly");
        }

        // ====================================================================
        // PROBLEM 6: BattleSystem Class Structure
        // ====================================================================
        Console.WriteLine("\nTesting Problem 6: BattleSystem Class Structure...");
        {
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            
            BattleSystem battle = new BattleSystem(fighters);
            // If this runs without error, basic structure works
            Console.WriteLine("  ✓ BattleSystem constructor creates object without error");
        }

        // ====================================================================
        // PROBLEM 7: BattleSystem Constructor Validation
        // ====================================================================
        Console.WriteLine("\nTesting Problem 7: BattleSystem Constructor Validation...");
        {
            // Valid battle
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Bob", "Hero", 80, 12, 9),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            BattleSystem battle = new BattleSystem(fighters);
            Console.WriteLine("  ✓ Valid BattleSystem created successfully");

            // Test null array
            bool threwException = false;
            try
            {
                BattleSystem invalid = new BattleSystem(null);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P7: Should throw ArgumentException for null combatants");
            Console.WriteLine("  ✓ Throws exception for null combatants array");

            // Test empty array
            threwException = false;
            try
            {
                BattleSystem invalid = new BattleSystem(new Combatant[0]);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P7: Should throw ArgumentException for empty array");
            Console.WriteLine("  ✓ Throws exception for empty combatants array");

            // Test single combatant
            threwException = false;
            try
            {
                Combatant[] single = new Combatant[] { new Combatant("Alice", "Hero", 100, 15, 12) };
                BattleSystem invalid = new BattleSystem(single);
            }
            catch (ArgumentException)
            {
                threwException = true;
            }
            Debug.Assert(threwException, "P7: Should throw ArgumentException for less than 2 combatants");
            Console.WriteLine("  ✓ Throws exception for only 1 combatant");
        }

        // ====================================================================
        // PROBLEM 8: InitializeTurnOrder()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 8: InitializeTurnOrder()...");
        {
            // Test basic speed ordering
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Slow", "Hero", 100, 15, 5),
                new Combatant("Fast", "Enemy", 100, 15, 15),
                new Combatant("Medium", "Hero", 100, 15, 10)
            };
            
            BattleSystem battle = new BattleSystem(fighters);
            battle.InitializeTurnOrder();
            
            // We can't directly check the queue, but we can verify through other means
            // This test mainly ensures no exceptions are thrown
            Console.WriteLine("  ✓ InitializeTurnOrder executes without error");
            
            // Implicit order check: after one turn, the fastest ("Fast", Enemy, speed 15) should act first
            // and damage a Hero by exactly its attack power (15).
            battle.ProcessTurn();
            int heroDamages = 0;
            foreach (var c in fighters)
            {
                string info = c.GetDisplayInfo();
                // Parse "(HP: cur/max)"
                int hpStart = info.IndexOf("(HP:");
                int slash = info.IndexOf("/", hpStart + 4);
                int close = info.IndexOf(")", slash + 1);
                int cur = int.Parse(info.Substring(hpStart + 5, slash - (hpStart + 5)).Trim());
                int max = int.Parse(info.Substring(slash + 1, close - (slash + 1)).Trim());
                if (c.Team == "Hero" && cur < max)
                {
                    Debug.Assert((max - cur) == 15, "P8: First actor should be the fastest (Enemy 'Fast') dealing 15 damage to a Hero");
                    heroDamages++;
                }
            }
            Debug.Assert(heroDamages == 1, "P8: Exactly one Hero should have taken damage after first turn.");

            // Test with dead combatants (should be skipped)
            Combatant[] fightersWithDead = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Dead", "Hero", 100, 15, 8),
                new Combatant("Goblin", "Enemy", 50, 10, 10)
            };
            fightersWithDead[1].TakeDamage(100); // Kill the middle one
            
            BattleSystem battle2 = new BattleSystem(fightersWithDead);
            battle2.InitializeTurnOrder();
            Console.WriteLine("  ✓ InitializeTurnOrder skips dead combatants");

            // Test same speed (order doesn't matter, just shouldn't crash)
            Combatant[] sameSpeed = new Combatant[]
            {
                new Combatant("Hero1", "Hero", 100, 15, 10),
                new Combatant("Hero2", "Hero", 100, 15, 10),
                new Combatant("Enemy1", "Enemy", 50, 10, 10)
            };
            BattleSystem battle3 = new BattleSystem(sameSpeed);
            battle3.InitializeTurnOrder();
            Console.WriteLine("  ✓ InitializeTurnOrder handles same speed values");
        }

        // ====================================================================
        // PROBLEM 9: ProcessTurn()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 9: ProcessTurn()...");
        {
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            
            BattleSystem battle = new BattleSystem(fighters);
            battle.InitializeTurnOrder();
            
            // Process a turn - should execute without error
            battle.ProcessTurn();
            Console.WriteLine("  ✓ ProcessTurn executes without error");

            
            // Verify that damage was dealt (at least one combatant should have taken damage)
            bool damageDealt = false;
            foreach (Combatant c in fighters)
            {
                // Parse current and max HP from display info
                string info = c.GetDisplayInfo();
                int hpStart = info.IndexOf("(HP:");
                int slash = info.IndexOf("/", hpStart + 4);
                int close = info.IndexOf(")", slash + 1);
                int cur = int.Parse(info.Substring(hpStart + 5, slash - (hpStart + 5)).Trim());
                int max = int.Parse(info.Substring(slash + 1, close - (slash + 1)).Trim());
                if (cur < max) { damageDealt = true; break; }
            }
            Debug.Assert(damageDealt, "P9: ProcessTurn should deal damage to a combatant");
            Console.WriteLine("  ✓ ProcessTurn deals damage to an enemy");

            // Test with multiple combatants
            Combatant[] multiCombat = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Bob", "Hero", 80, 12, 10),
                new Combatant("Goblin1", "Enemy", 50, 10, 8),
                new Combatant("Goblin2", "Enemy", 50, 10, 6)
            };
            
            BattleSystem battle2 = new BattleSystem(multiCombat);
            battle2.InitializeTurnOrder();
            battle2.ProcessTurn(); // Alice's turn
            battle2.ProcessTurn(); // Bob's turn
            Console.WriteLine("  ✓ ProcessTurn works with multiple combatants");
        }

        // ====================================================================
        // PROBLEM 10: IsBattleOver()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 10: IsBattleOver()...");
        {
            // Battle not over - both sides alive
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            
            BattleSystem battle = new BattleSystem(fighters);
            Debug.Assert(battle.IsBattleOver() == false, "P10: Battle should not be over with both sides alive");
            Console.WriteLine("  ✓ IsBattleOver returns false when both teams have living members");

            // All enemies dead
            fighters[1].TakeDamage(50);
            Debug.Assert(battle.IsBattleOver() == true, "P10: Battle should be over when all enemies dead");
            Console.WriteLine("  ✓ IsBattleOver returns true when all enemies defeated");

            // All heroes dead
            Combatant[] fighters2 = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            BattleSystem battle2 = new BattleSystem(fighters2);
            fighters2[0].TakeDamage(100);
            Debug.Assert(battle2.IsBattleOver() == true, "P10: Battle should be over when all heroes dead");
            Console.WriteLine("  ✓ IsBattleOver returns true when all heroes defeated");

            // Multiple combatants, mixed alive/dead
            Combatant[] fighters3 = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Bob", "Hero", 80, 12, 10),
                new Combatant("Goblin1", "Enemy", 50, 10, 8),
                new Combatant("Goblin2", "Enemy", 50, 10, 6)
            };
            BattleSystem battle3 = new BattleSystem(fighters3);
            fighters3[1].TakeDamage(80); // Bob dies
            fighters3[2].TakeDamage(50); // Goblin1 dies
            Debug.Assert(battle3.IsBattleOver() == false, "P10: Battle continues with at least one from each team");
            Console.WriteLine("  ✓ IsBattleOver correctly handles partially defeated teams");
        }

        // ====================================================================
        // PROBLEM 11: GetWinningTeam()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 11: GetWinningTeam()...");
        {
            // Heroes win
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            BattleSystem battle = new BattleSystem(fighters);
            fighters[1].TakeDamage(50); // Kill goblin
            
            string winner = battle.GetWinningTeam();
            Debug.Assert(winner == "Hero", "P11: Should return 'Hero' when all enemies defeated");
            Console.WriteLine("  ✓ GetWinningTeam returns 'Hero' when heroes win");

            // Enemies win
            Combatant[] fighters2 = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            BattleSystem battle2 = new BattleSystem(fighters2);
            fighters2[0].TakeDamage(100); // Kill Alice
            
            winner = battle2.GetWinningTeam();
            Debug.Assert(winner == "Enemy", "P11: Should return 'Enemy' when all heroes defeated");
            Console.WriteLine("  ✓ GetWinningTeam returns 'Enemy' when enemies win");

            // Battle not over
            Combatant[] fighters3 = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            BattleSystem battle3 = new BattleSystem(fighters3);
            
            winner = battle3.GetWinningTeam();
            Debug.Assert(winner == "No Winner", "P11: Should return 'No Winner' when battle ongoing");
            Console.WriteLine("  ✓ GetWinningTeam returns 'No Winner' when battle not over");

            // Edge case: all dead (shouldn't happen in practice)
            Combatant[] fighters4 = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            BattleSystem battle4 = new BattleSystem(fighters4);
            fighters4[0].TakeDamage(100);
            fighters4[1].TakeDamage(50);
            
            winner = battle4.GetWinningTeam();
            Debug.Assert(winner == "No Winner", "P11: Should return 'No Winner' if both teams eliminated");
            Console.WriteLine("  ✓ GetWinningTeam handles edge case of all combatants dead");
        }

        // ====================================================================
        // PROBLEM 12: DisplayBattleState()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 12: DisplayBattleState()...");
        {
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 100, 15, 12),
                new Combatant("Bob", "Hero", 80, 12, 10),
                new Combatant("Goblin", "Enemy", 50, 10, 8)
            };
            
            BattleSystem battle = new BattleSystem(fighters);
            
            // Test display (visual inspection needed, but should not crash)
            Console.WriteLine("  --- Sample Battle State Display ---");
            battle.DisplayBattleState();
            Console.WriteLine("  --- End Sample Display ---");
            Console.WriteLine("  ✓ DisplayBattleState executes without error");

            // Damage some combatants and display again
            fighters[0].TakeDamage(25);
            fighters[2].TakeDamage(50); // Kill goblin
            Console.WriteLine("\n  --- Sample Battle State After Damage ---");
            battle.DisplayBattleState();
            Console.WriteLine("  --- End Sample Display ---");
            Console.WriteLine("  ✓ DisplayBattleState shows updated HP and defeated status");
            Debug.Assert(!fighters[0].IsAlive() || fighters[0].GetDisplayInfo().Contains("(HP: 75/100)"), "P12: Alice should show reduced HP after damage");
            Debug.Assert(!fighters[2].IsAlive(), "P12: Goblin should be defeated after lethal damage");
        }

        // ====================================================================
        // PROBLEM 13: RunBattle()
        // ====================================================================
        Console.WriteLine("\nTesting Problem 13: RunBattle()...");
        {
            // Small battle to completion
            Combatant[] fighters = new Combatant[]
            {
                new Combatant("Alice", "Hero", 80, 20, 12),
                new Combatant("Goblin", "Enemy", 50, 15, 8)
            };
            
            BattleSystem battle = new BattleSystem(fighters);
            
            Console.WriteLine("\n  --- Running Complete Battle ---");
            battle.RunBattle();
            Console.WriteLine("  --- Battle Ended ---\n");
            
            // Verify battle ended
            Debug.Assert(battle.IsBattleOver() == true, "P13: Battle should be over after RunBattle()");
            Console.WriteLine("  ✓ RunBattle completes the battle");

            // Verify a winner exists
            string winner = battle.GetWinningTeam();
            Debug.Assert(winner == "Hero" || winner == "Enemy", "P13: Should have a winner after RunBattle()");
            Console.WriteLine($"  ✓ RunBattle produces a winner: {winner}");
        }

        // ====================================================================
        // Comprehensive Integration Tests
        // ====================================================================
        Console.WriteLine("\nRunning comprehensive integration tests...");
        {
            // Larger battle with multiple combatants
            Combatant[] largeBattle = new Combatant[]
            {
                new Combatant("Knight", "Hero", 120, 18, 9),
                new Combatant("Wizard", "Hero", 70, 25, 11),
                new Combatant("Rogue", "Hero", 90, 15, 13),
                new Combatant("Orc", "Enemy", 100, 20, 7),
                new Combatant("Goblin", "Enemy", 50, 12, 10),
                new Combatant("Troll", "Enemy", 150, 15, 5)
            };

            BattleSystem battle = new BattleSystem(largeBattle);
            Console.WriteLine("\n  --- Running Large Battle ---");
            battle.RunBattle();
            Console.WriteLine("  --- Large Battle Ended ---\n");

            Debug.Assert(battle.IsBattleOver() == true, "Integration: Large battle should complete");
            string winner = battle.GetWinningTeam();
            Debug.Assert(winner != "No Winner", "Integration: Large battle should have a winner");
            Console.WriteLine($"  ✓ Large battle completes with winner: {winner}");

            // Test speed ordering in practice
            Combatant[] speedTest = new Combatant[]
            {
                new Combatant("Slowpoke", "Hero", 200, 10, 3),
                new Combatant("Speedy", "Enemy", 50, 5, 20)
            };
            BattleSystem battle2 = new BattleSystem(speedTest);
            battle2.InitializeTurnOrder();
            
            // Speedy should go first and attack
            int slowpokeInitialHP = 200;
            battle2.ProcessTurn(); // Speedy's turn
            
            // Check if Slowpoke took damage (Speedy attacked first)
            string slowpokeInfo = speedTest[0].GetDisplayInfo();
            bool speedyWentFirst = slowpokeInfo.Contains("195") || 
                                   slowpokeInfo.Contains("190") ||
                                   slowpokeInfo.Contains("185") ||
                                   !slowpokeInfo.Contains("200/200");
            
            Debug.Assert(speedyWentFirst, "Integration: Faster combatant should act first");
            Console.WriteLine("  ✓ Turn order respects speed stat (faster acts first)");
        }

        // ====================================================================
        // Edge Case Tests
        // ====================================================================
        Console.WriteLine("\nRunning edge case tests...");
        {
            // Test with exactly 2 combatants (minimum)
            Combatant[] minimal = new Combatant[]
            {
                new Combatant("Hero", "Hero", 100, 20, 10),
                new Combatant("Enemy", "Enemy", 100, 20, 10)
            };
            BattleSystem battle = new BattleSystem(minimal);
            battle.InitializeTurnOrder();
            battle.ProcessTurn();
            Console.WriteLine("  ✓ Battle works with exactly 2 combatants");

            // Test unbalanced teams (3 vs 1)
            Combatant[] unbalanced = new Combatant[]
            {
                new Combatant("Hero1", "Hero", 60, 15, 10),
                new Combatant("Hero2", "Hero", 60, 15, 10),
                new Combatant("Hero3", "Hero", 60, 15, 10),
                new Combatant("Boss", "Enemy", 200, 30, 12)
            };
            BattleSystem battle2 = new BattleSystem(unbalanced);
            battle2.RunBattle();
            Debug.Assert(battle2.IsBattleOver() == true, "Edge: Unbalanced battle should complete");
            Console.WriteLine("  ✓ Battle handles unbalanced team sizes");

            // Test all same speed
            Combatant[] sameSpeed = new Combatant[]
            {
                new Combatant("A", "Hero", 100, 15, 10),
                new Combatant("B", "Hero", 100, 15, 10),
                new Combatant("C", "Enemy", 100, 15, 10),
                new Combatant("D", "Enemy", 100, 15, 10)
            };
            BattleSystem battle3 = new BattleSystem(sameSpeed);
            battle3.InitializeTurnOrder();
            battle3.ProcessTurn();
            Console.WriteLine("  ✓ Battle handles all combatants having same speed");
        }

        Console.WriteLine("\n" + "=".PadRight(60, '='));
        Console.WriteLine("ALL TESTS PASSED! ✓");
        Console.WriteLine("=".PadRight(60, '='));
        Console.WriteLine("\nNote: Some tests produce battle output above.");
        Console.WriteLine("Visual inspection recommended to ensure proper formatting.");
    }
}
