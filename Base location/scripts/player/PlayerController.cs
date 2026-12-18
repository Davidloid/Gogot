using Godot;

/// <summary>
/// Движение игрока (WASD/стрелки) + поиск ближайшего интерактивного объекта.
/// </summary>
public partial class PlayerController : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 110f;

	/// <summary>Зона, которая «видит» интерактивные объекты вокруг игрока.</summary>
	[Export] public Area2D InteractionArea { get; set; }

	/// <summary>Подпись над головой: "[E] Войти".</summary>
	[Export] public Label PromptLabel { get; set; }

	public override void _Ready()
	{
		// Вид сверху: без "пола" и "гравитации".
		MotionMode = MotionModeEnum.Floating;

		// Проверка на null: частая ошибка новичков, забыть назначить поле в инспекторе.
		if (InteractionArea == null)
			GD.PushError("PlayerController: не назначен InteractionArea в инспекторе!");

		SetPrompt(null);
	}

	public override void _PhysicsProcess(double delta)
	{
		// 1) Если открыт магазин: стоим и ничего не делаем.
		if (GameState.Instance != null && GameState.Instance.IsUiOpen)
		{
			Velocity = Vector2.Zero;
			SetPrompt(null);
			return;
		}

		// 2) Движение. GetVector сам нормализует диагональ.
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * Speed;
		MoveAndSlide();

		// 3) Ищем ближайший объект и показываем подсказку.
		IInteractable target = FindClosestInteractable();
		SetPrompt(target);

		// 4) Нажали кнопку действия: взаимодействуем.
		if (target != null && Input.IsActionJustPressed("interact"))
		{
			target.Interact(this);
		}
	}

	private IInteractable FindClosestInteractable()
	{
		if (InteractionArea == null) return null;

		IInteractable best = null;
		float bestDistance = float.MaxValue;

		foreach (Area2D area in InteractionArea.GetOverlappingAreas())
		{
			// Пропускаем объекты, которые уже удалены (например, подобранный предмет).
			if (!IsInstanceValid(area) || area.IsQueuedForDeletion()) continue;

			// Нас интересуют только те, кто реализует IInteractable.
			if (area is not IInteractable candidate) continue;

			float distance = GlobalPosition.DistanceSquaredTo(area.GlobalPosition);
			if (distance < bestDistance)
			{
				bestDistance = distance;
				best = candidate;
			}
		}

		return best;
	}

	private void SetPrompt(IInteractable target)
	{
		if (PromptLabel == null) return;

		string text = target?.GetPromptText() ?? "";
		PromptLabel.Text = string.IsNullOrEmpty(text) ? "" : $"[E] {text}";
	}
}
