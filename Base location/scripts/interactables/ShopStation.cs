using Godot;

/// <summary>
/// Точка магазина на карте. Хранит ассортимент и открывает ShopMenu.
/// </summary>
public partial class ShopStation : Area2D, IInteractable
{
	[Export] public string Prompt { get; set; } = "Магазин";

	/// <summary>Ассортимент: список ShopItem (заполняется в инспекторе).</summary>
	[Export] public Godot.Collections.Array<ShopItem> Stock { get; set; } = new();

	/// <summary>Меню магазина. Если не назначено, ищем дочерний узел "ShopMenu".</summary>
	[Export] public ShopMenu Menu { get; set; }

	public override void _Ready()
	{
		Menu ??= GetNodeOrNull<ShopMenu>("ShopMenu");
		if (Menu == null)
			GD.PushError($"ShopStation '{Name}': не найден ShopMenu (добавьте инстанс ShopMenu.tscn как дочерний).");
	}

	public string GetPromptText() => Prompt;

	public void Interact(Node actor)
	{
		Menu?.Open(Stock);
	}
}
