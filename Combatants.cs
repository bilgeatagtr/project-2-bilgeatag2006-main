using System;


public class Combatant
{
        // Read-only after construction (BattleSystem needs to read these)
    public string Name { get; }
    public string Team { get; }
    public int MaxHitPoints { get; }
    public int AttackPower { get; }
    public int Speed { get; }

    // Mutable internally but not from outside; never exceeds MaxHitPoints
    public int CurrentHitPoints
    {
        get
        {
            return currentHP;
        }
        private set
        {
            if (value < 0)
                currentHP = 0;
            else if (value > MaxHitPoints)
                currentHP = MaxHitPoints;
            else
                currentHP = value;
        }
    }

    private int currentHP;
    public Combatant(string name, string team, int maxHitPoints, int attackPower, int speed)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        if (team != "Hero" && team != "Enemy")
            throw new ArgumentException("Team must be either \"Hero\" or \"Enemy\" (case-sensitive).", nameof(team));
        if (maxHitPoints <= 0)
            throw new ArgumentException("maxHitPoints must be greater than 0.", nameof(maxHitPoints));
        if (attackPower <= 0)
            throw new ArgumentException("attackPower must be greater than 0.", nameof(attackPower));
        if (speed <= 0)
            throw new ArgumentException("speed must be greater than 0.", nameof(speed));
        Name = name;
        Team = team;
        MaxHitPoints = maxHitPoints;
        AttackPower = attackPower;
        Speed = speed;
        // Start at full health; invariant: 0 <= CurrentHitPoints <= MaxHitPoints
        CurrentHitPoints = MaxHitPoints;
    }
    public string GetDisplayInfo()
    {
        return $"[{this.Team}] {this.Name} (HP: {this.CurrentHitPoints}/{this.MaxHitPoints})";
    }
    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            throw new ArgumentException("Damage cannot be negative.", nameof(damage));
        if (damage > this.CurrentHitPoints)
            this.CurrentHitPoints = 0;
        this.CurrentHitPoints -= damage;
    }
    public bool IsAlive()
    {
        return this.CurrentHitPoints > 0;
    }

}