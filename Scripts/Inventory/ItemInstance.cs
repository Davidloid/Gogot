using Godot;

public partial class ItemInstance
{
	public ItemData Data { get; }
	public string UniqueId { get; } // чтобы различать одинаковые предметы

	public ItemInstance(ItemData data)
	{
		Data = data;
		UniqueId = System.Guid.NewGuid().ToString();
	}
}
