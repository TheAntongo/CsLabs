using System.Collections.Generic;
using System.IO;

public class GameServer
{
    private List<Player> _players = new List<Player>();
    private Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();

    public List<Player> Players
    {
        get { return _players; }
    }

    public static GameServer Load(string path)
    {
        GameServer server = new GameServer();

        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            Player player = new Player();
            player.Login = parts[0];
            player.Level = int.Parse(parts[1]);
            player.Health = int.Parse(parts[2]);
            player.IsOnline = bool.Parse(parts[3]);

            server.AddPlayer(player);
        }

        return server;
    }

    public bool AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
        {
            return false;
        }

        _players.Add(player);
        _playersByLogin.Add(player.Login, player);

        return true;
    }

    public bool Disconnect(string login)
    {
        Player player = FindByLogin(login);

        if (player == null)
        {
            return false;
        }

        player.IsOnline = false;

        return true;
    }

    public Player FindByLogin(string login)
    {
        if (_playersByLogin.ContainsKey(login))
        {
            return _playersByLogin[login];
        }

        return null;
    }

    public Player FindByLoginInList(string login)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            if (_players[i].Login == login)
            {
                return _players[i];
            }
        }

        return null;
    }

    public bool ChangeStats(string login, int level, int health)
    {
        Player player = FindByLogin(login);

        if (player == null)
        {
            return false;
        }

        if (level < 1 || level > 100 || health < 0 || health > 100)
        {
            return false;
        }

        player.Level = level;
        player.Health = health;

        return true;
    }
}
