using Godot;

/// <summary>
/// Дверь/портал: переносит в другую сцену и говорит ей, в какую точку спавна поставить игрока.
/// </summary>
public partial class DoorPortal : Area2D, IInteractable
{
	/// <summary>Какую сцену загрузить. Хранится как путь (строка), а не PackedScene: так две локации
	/// могут ссылаться друг на друга без ошибки «циклическая зависимость».</summary>
	[Export(PropertyHint.File, "*.tscn")] public string TargetScenePath { get; set; } = "";

	/// <summary>Имя Marker2D в целевой сцене, куда попадёт игрок.</summary>
	[Export] public string TargetSpawnId { get; set; } = "default";

	/// <summary>true = нужно нажать E. false = переход сразу при входе в зону.</summary>
	[Export] public bool RequireInteract { get; set; } = true;

	[Export] public string Prompt { get; set; } = "Войти";

	private bool _isTransitioning; // защита от двойного срабатывания

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered; // подключаем сигнал кодом, в редакторе ничего делать не нужно
	}

	public string GetPromptText() => RequireInteract ? Prompt : "";

	public void Interact(Node actor)
	{
		if (RequireInteract) UseDoor();
	}

	private void OnBodyEntered(Node2D body)
	{
		if (!RequireInteract && body is PlayerController) UseDoor();
	}

	private void UseDoor()
	{
		if (_isTransitioning) return;

		if (string.IsNullOrEmpty(TargetScenePath) || !ResourceLoader.Exists(TargetScenePath))
		{
			GD.PushWarning($"DoorPortal '{Name}': неверный TargetScenePath: '{TargetScenePath}'");
			return;
		}

		_isTransitioning = true;

		if (GameState.Instance != null)
			GameState.Instance.NextSpawnId = TargetSpawnId;

		// Менять сцену прямо в физическом колбэке нельзя, поэтому откладываем на конец кадра.
		SceneTree tree = GetTree();
		string path = TargetScenePath;
		Callable.From(() => tree.ChangeSceneToFile(path)).CallDeferred();
	}
}
