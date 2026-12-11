using System;
using System.IO;

public class Character
{
    public readonly string Name;
    public readonly string ClassName;
    public readonly int MaxHealth;
    public readonly int Strength;
    public readonly int Defense;

    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }

    public Character(string name, int maxHealth)
        : this(name, "Воин", maxHealth, 1, 0, 0, 10, 5)
    {
    }

    public Character(string name, string className, int maxHealth, int level, int experience,
        int gold, int strength, int defense)
    {
        if (name == null || name.Trim() == "")
        {
            throw new ArgumentException("Имя персонажа не может быть пустым.");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentException("Максимальное здоровье должно быть больше нуля.");
        }

        Name = name;
        ClassName = className;
        MaxHealth = maxHealth;
        Strength = strength;
        Defense = defense;

        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
    }

    public static Character Load(string path)
    {
        string line = File.ReadAllText(path).Trim();
        string[] parts = line.Split('|');

        return new Character(
            parts[0],
            parts[1],
            int.Parse(parts[2]),
            int.Parse(parts[3]),
            int.Parse(parts[4]),
            int.Parse(parts[5]),
            int.Parse(parts[6]),
            int.Parse(parts[7]));
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Урон не может быть отрицательным.");
        }

        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество лечения не может быть отрицательным.");
        }

        Health += amount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество опыта не может быть отрицательным.");
        }

        Experience += amount;

        while (Experience >= Level * 100)
        {
            Experience -= Level * 100;
            LevelUp();
        }
    }

    public void LevelUp()
    {
        Level++;
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество золота не может быть отрицательным.");
        }

        Gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество золота не может быть отрицательным.");
        }

        if (amount > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота.");
        }

        Gold -= amount;
    }
}
