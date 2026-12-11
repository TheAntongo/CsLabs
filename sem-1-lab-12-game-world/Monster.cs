public class Monster : GameObject
{
    public Monster(int x, int y)
        : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get { return 'M'; }
    }

    public override string Interact(Player player)
    {
        int damage = 10;

        if (damage > player.Health)
        {
            damage = player.Health;
        }

        player.TakeDamage(damage);

        if (damage < 10)
        {
            return "Монстр атаковал. Здоровье: " + player.Health + ".";
        }

        return "Монстр нанёс 10 урона. Здоровье: " + player.Health + ".";
    }
}
