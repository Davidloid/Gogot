using Godot;

/// <summary>
/// Предмет на полу. Одна сцена на все предметы: что это за предмет, определяет ресурс ItemData.
/// Сам предмет ничего не знает про инвентарь: он просто просит InventoryBridge выдать его.
/// </summary>
public partial class PickupItem : Area2D, IInteractable
{
	[Export] public ItemData Item { get; set; }
	[Export] public int Amount { get; set; } = 1;

	/// <summary>true = подбирается при касании, false = по кнопке E.</summary>
	[Export] public bool AutoPickup { get; set; } = false;

	private bool _collected;

	public override void _Ready()
	{
		if (Item == null)
			GD.PushWarning($"PickupItem '{Name}': не назначен Item!");

		ApplyVisual();
		BodyEntered += OnBodyEntered;
	}

	/// <summary>Если у предмета есть иконка, показываем её вместо цветного квадрата.</summary>
	private void ApplyVisual()
	{
		var sprite = GetNodeOrNull<Sprite2D>("Visual/Sprite");
		var placeholder = GetNodeOrNull<CanvasItem>("Visual/Placeholder");

		if (Item?.Icon != null && sprite != null)
		{
			sprite.Texture = Item.Icon;
			if (placeholder != null) placeholder.Visible = false;
		}
	}

	public string GetPromptText()
	{
		return Item != null ? $"Подобрать: {Item.DisplayName}" : "";
	}

	public void Interact(Node actor)
	{
		if (!AutoPickup) TryPickup();
	}

	private void OnBodyEntered(Node2D body)
	{
		if (AutoPickup && body is PlayerController) TryPickup();
	}

	private void TryPickup()
	{
		if (_collected || Item == null) return;

		if (InventoryBridge.Instance == null)
		{
			GD.PushError("PickupItem: InventoryBridge не добавлен в Autoload!");
			return;
		}

		// Предмет исчезает с пола, ТОЛЬКО если инвентарь его принял.
		if (InventoryBridge.Instance.GiveItem(Item, Amount))
		{
			_collected = true;
			QueueFree();
		}
		else
		{
			GD.Print($"Не удалось подобрать '{Item.DisplayName}': инвентарь отказал.");
		}
	}
}
