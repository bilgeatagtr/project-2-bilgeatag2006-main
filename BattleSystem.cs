using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

public class BattleSystem
{
    CircularQueue<Combatant> turnOrder;
    Combatant[] combatants;


    public BattleSystem(Combatant[] combatants)
    {
        if (combatants == null || combatants.Length < 2)
            throw new ArgumentException("Combatants array cannot be null or empty.", nameof(combatants));

        this.turnOrder = new CircularQueue<Combatant>(combatants.Length);
        this.combatants = combatants;

    }

    public void InitializeTurnOrder()
    {

        //Insertion Sorting Decscending by Speed
        for (int i = 0; i < combatants.Length - 1; i++)
        {
            int maxIndex = i;
            for (int j = i; j < combatants.Length; j++)
            {
                if (combatants[j].Speed > combatants[maxIndex].Speed)
                {
                    maxIndex = j;
                }
            }
            Swap(i, maxIndex);
        }
        
        for (int i = 0; i < combatants.Length; i++)
        {
            if (combatants[i].CurrentHitPoints >0)
                turnOrder.Enqueue(combatants[i]);
        }
    }

    private void Swap(int indexA, int indexB)
    {
        Combatant temp = combatants[indexA];
        combatants[indexA] = combatants[indexB];
        combatants[indexB] = temp;
    }

    public void ProcessTurn()
    {
        Combatant currentCombatant = turnOrder.Dequeue();
        while (currentCombatant.CurrentHitPoints <= 0)
        {
            currentCombatant = turnOrder.Dequeue();
        }

        //Count living enemies of current combatant
        int livingEnemies = 0;
        for (int i = 0; i < combatants.Length; i++)
        {
            if (combatants[i].Team != currentCombatant.Team && combatants[i].CurrentHitPoints > 0)
            {
                livingEnemies++;
            }
        }

        //Creating array of indices where alives enemies are located
        int[] enemyIndices = new int[livingEnemies];


        for (int i = 0, j = 0; i < combatants.Length; i++)
        {
            if (combatants[i].Team != currentCombatant.Team && combatants[i].CurrentHitPoints > 0)
            {
                enemyIndices[j] = i;
                j++;
            }
        }

        //Selecting random enemy to attack
        Random rand = new Random();
        int randomEnemyIndex = enemyIndices[rand.Next(0, enemyIndices.Length)];

        combatants[randomEnemyIndex].TakeDamage(currentCombatant.AttackPower);

        if (currentCombatant.IsAlive())
            turnOrder.Enqueue(currentCombatant);

        Console.WriteLine($"{currentCombatant.Name} attacks {combatants[randomEnemyIndex].Name} for {currentCombatant.AttackPower} damage!");

        if (!combatants[randomEnemyIndex].IsAlive())
        {
            Console.WriteLine($"{combatants[randomEnemyIndex].Name} has been defeated!");
        }
    }

    public bool IsBattleOver()
    {
        bool heroesAlive = false;
        bool enemiesAlive = false;

        for (int i = 0; i < combatants.Length; i++)
        {
            if (combatants[i].Team == "Hero" && combatants[i].IsAlive())
            {
                heroesAlive = true;
            }
            else if (combatants[i].Team == "Enemy" && combatants[i].IsAlive())
            {
                enemiesAlive = true;
            }
        }
        return !(heroesAlive && enemiesAlive);
    }

    public String GetWinningTeam()
    {
        bool heroesAlive = false;
        bool enemiesAlive = false;

        if (IsBattleOver())
        {
            for (int i = 0; i < combatants.Length; i++)
            {
                if (combatants[i].Team == "Hero" && combatants[i].IsAlive())
                {
                    heroesAlive = true;
                }
                else if (combatants[i].Team == "Enemy" && combatants[i].IsAlive())
                {
                    enemiesAlive = true;
                }
            }

            if (heroesAlive)
                return "Hero";
            else if (enemiesAlive)
                return "Enemy";
            else
                return "No Winner";
        }
        else
        {
            return "No Winner";
        }

    }

    public void DisplayBattleState()
    {
        int heroesCount = 0;
        int enemiesCount = 0;
        for (int i = 0; i < combatants.Length; i++)
        {
            if (combatants[i].Team == "Hero")
                heroesCount++;
            else if (combatants[i].Team == "Enemy")
                enemiesCount++;
        }

        Console.WriteLine("=== Battle State ===");
        Console.WriteLine("====================");
        Console.WriteLine();

        Console.WriteLine("====== Heroes ======");

        for (int i = 0; i < combatants.Length; i++)
        {
            if (combatants[i].Team == "Hero")
            {
                Console.Write(combatants[i].GetDisplayInfo());

                if (!combatants[i].IsAlive())
                    Console.WriteLine(" [DEFEATED]");
            }

            Console.WriteLine();
        }

        Console.WriteLine("===== Enemies =====");

        for (int i = 0; i < combatants.Length; i++)
        {
            if (combatants[i].Team == "Enemy")
            {
                Console.Write(combatants[i].GetDisplayInfo());

                if (!combatants[i].IsAlive())
                    Console.WriteLine(" [DEFEATED]");
            }

            Console.WriteLine();
        }

    }

    public void RunBattle()
    {
        InitializeTurnOrder();
        DisplayBattleState();

        int turnCounter = 1;

        while (!IsBattleOver())
        {
            Console.Write($"Turn {turnCounter}: "); 
            ProcessTurn();
            DisplayBattleState();
        }

        Console.WriteLine("=== Battle Over ===");
        Console.WriteLine($"Winning Team: {GetWinningTeam()}");
    }

}
// LINKED LIST EXAMPLES
public < int> ptr = myList.First;
public Node<T>? Remove(T values)
{
    if (First == null)
        return First ;
        if (First.Value== T)
}
    Node <T> ptr = First;
        while (ptr!=null)
        {
            if (ptr.Next.Value== T)
            {
                Node <T> removed = ptr.Next ;
                ptr.Next= ptr.Next.Next;
                return removed ;
            }
            ptr= ptr.Next ;
        }