using Godot;
using System.Collections.Generic;

public partial class PlayerInventory : Node
{
	public List<ItemInstance> Items { get; private set; } = new();

	[Signal] public delegate void InventoryChangedEventHandler();

	public void AddItem(ItemData data)
	{
		Items.Add(new ItemInstance(data));
		EmitSignal(SignalName.InventoryChanged);
	}

	public void RemoveItem(ItemInstance item)
	{
		if (Items.Remove(item))
			EmitSignal(SignalName.InventoryChanged);
	}

	public void Clear()
	{
		Items.Clear();
		EmitSignal(SignalName.InventoryChanged);
	}
}
