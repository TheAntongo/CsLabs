public class Player
{
    public const int MaxHealthValue = 30;

    public int X { get; }

    public int Y { get; }

    public int Health { get; private set; }

    public int MaxHealth
    {
        get { return MaxHealthValue; }
    }

    public Player(int x, int y)
    {
        X = x;
        Y = y;
        Health = MaxHealthValue;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            damage = 0;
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
            amount = 0;
        }

        Health += amount;

        if (Health > MaxHealthValue)
        {
            Health = MaxHealthValue;
        }
    }
}
