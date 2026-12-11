public class Chest : GameObject
{
    private bool _isOpened;

    public Chest(int x, int y)
        : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get
        {
            if (_isOpened)
            {
                return 'c';
            }

            return 'C';
        }
    }

    public override string Interact(Player player)
    {
        if (_isOpened)
        {
            return "Сундук уже открыт.";
        }

        _isOpened = true;

        return "Сундук открыт.";
    }
}
