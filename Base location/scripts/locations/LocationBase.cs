using Godot;

/// <summary>
/// Базовый скрипт локации: при входе ставит игрока в нужную точку спавна.
/// Точка выбирается по ИМЕНИ узла-Marker2D внутри SpawnPoints.
/// </summary>
public partial class LocationBase : Node2D
{
	[Export] public Node2D Player { get; set; }
	[Export] public Node2D SpawnPoints { get; set; }
	[Export] public string DefaultSpawnId { get; set; } = "default";

	public override void _Ready()
	{
		if (Player == null || SpawnPoints == null)
		{
			GD.PushError($"LocationBase '{Name}': назначьте Player и SpawnPoints в инспекторе!");
			return;
		}

		// Какой спавн просила дверь? (если запустили сцену по F6, будет пусто)
		string wanted = GameState.Instance?.ConsumeNextSpawnId() ?? "";

		Node2D spawn = null;
		if (wanted != "")
		{
			spawn = SpawnPoints.GetNodeOrNull<Node2D>(wanted);
			if (spawn == null)
				GD.PushWarning($"Спавн '{wanted}' не найден в '{Name}', беру '{DefaultSpawnId}'.");
		}

		spawn ??= SpawnPoints.GetNodeOrNull<Node2D>(DefaultSpawnId);

		if (spawn == null)
		{
			GD.PushError($"LocationBase '{Name}': нет спавна '{DefaultSpawnId}'!");
			return;
		}

		Player.GlobalPosition = spawn.GlobalPosition;
	}
}
