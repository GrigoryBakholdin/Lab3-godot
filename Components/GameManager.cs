using Godot;

[GlobalClass]
public partial class GameManager : Node3D
{
    [Export] private HealthComponent _coreHealth;
    [Export] private CanvasLayer _gameOverScreen;

    // Подписывается на уничтожение ядра.
    public override void _Ready()
    {
        _coreHealth.Died += EndGame;
    }

    // Ядро завершает матч. Остальные объекты удаляются по обычным правилам.
    private void EndGame()
    {
        _gameOverScreen.Show();
        GetTree().Paused = true;
    }
}
