using Godot;

/// <summary>
/// Данные одного предмета. Это Resource: создаётся как .tres-файл
/// (ПКМ в FileSystem → New Resource → ItemData) и не требует отдельной сцены.
/// [GlobalClass] нужен, чтобы класс появился в списке "New Resource" и в инспекторе.
/// </summary>
[GlobalClass]
public partial class ItemData : Resource
{
	/// <summary>Уникальный технический ID. Инвентарь тиммейта опирается на него. Например: "potion_health".</summary>
	[Export] public string Id { get; set; } = "";

	/// <summary>Название для игрока.</summary>
	[Export] public string DisplayName { get; set; } = "Предмет";

	/// <summary>Цена в магазине (в тестовых монетах).</summary>
	[Export] public int Price { get; set; } = 10;

	/// <summary>Иконка. Пока может быть пустой: тогда виден цветной квадрат-заглушка.</summary>
	[Export] public Texture2D Icon { get; set; }

	[Export(PropertyHint.MultilineText)] public string Description { get; set; } = "";
}
