using System.IO;
using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly string[] _scenario;
    private readonly StringBuilder _log = new StringBuilder();

    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(string worldPath, string scenarioPath)
    {
        _world = World.Load(worldPath);
        _scenario = File.ReadAllLines(scenarioPath);
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _scenario.Length,
            _lastTarget,
            _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _scenario.Length)
        {
            return;
        }

        string[] parts = _scenario[_completedSteps].Split('|');

        int x = int.Parse(parts[0]);
        int y = int.Parse(parts[1]);

        GameObject? target = _world.FindAt(x, y);

        string result;

        if (target == null)
        {
            result = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            result = target.Interact(_world.Player);
        }

        _completedSteps++;
        _lastTarget = new ReplayCell(x, y);

        _log.AppendGameEvent(_completedSteps, x, y, result);

        if (_completedSteps == _scenario.Length)
        {
            _log.AppendLine("Итоговое здоровье: " + _world.Player.Health + ".");
            File.WriteAllText("game.log", _log.ToString());
        }
    }
}
