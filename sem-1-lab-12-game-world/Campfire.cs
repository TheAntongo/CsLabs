public class Campfire : GameObject
{
    public Campfire(int x, int y)
        : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get { return 'F'; }
    }

    public override string Interact(Player player)
    {
        if (player.Health >= player.MaxHealth)
        {
            return "У игрока уже полное здоровье.";
        }

        int healed = 5;

        if (healed > player.MaxHealth - player.Health)
        {
            healed = player.MaxHealth - player.Health;
        }

        player.Heal(healed);

        return "Костёр восстановил " + healed + " здоровья. Здоровье: " + player.Health + ".";
    }
}
