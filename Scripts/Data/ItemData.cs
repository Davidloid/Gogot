using Godot;

[GlobalClass]
public partial class ItemData : Resource
{
	[Export] public string Id { get; set; } = "";
	[Export] public string DisplayName { get; set; } = "";
	[Export] public string Category { get; set; } = ""; // Канцелярия, Мусор и т.д.

	// Размер в "юнитах" (1 юнит = 0.5 клетки)
	[Export] public int WidthUnits { get; set; } = 2;   // по умолчанию 1×1 клетка
	[Export] public int HeightUnits { get; set; } = 2;

	[Export] public Texture2D Icon { get; set; }
	[Export] public Color BlockColor { get; set; } = Colors.White;

	[Export] public bool IsTrash { get; set; } = false;       // нужно выбрасывать
	[Export] public bool IsValuable { get; set; } = false;    // нельзя продавать/выбрасывать
	[Export] public bool IsFragile { get; set; } = false;

	// Удобные свойства в клетках (для UI)
	public float WidthCells => WidthUnits / 2f;
	public float HeightCells => HeightUnits / 2f;
}
