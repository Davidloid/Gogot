using Godot;
using System.Collections.Generic;

public partial class PackingGrid
{
	public int WidthUnits { get; }
	public int HeightUnits { get; }

	// grid[x, y] = UniqueId предмета или null
	private readonly string[,] _grid;
	private readonly Dictionary<string, PlacedItem> _placedItems = new();

	public PackingGrid(int widthUnits, int heightUnits)
	{
		WidthUnits = widthUnits;
		HeightUnits = heightUnits;
		_grid = new string[widthUnits, heightUnits];
	}

	public class PlacedItem
	{
		public ItemInstance Instance;
		public Vector2I Origin; // левый верхний угол в юнитах
		public bool Rotated;
	}

	public bool CanPlace(ItemInstance item, Vector2I origin, bool rotated = false)
	{
		int w = rotated ? item.Data.HeightUnits : item.Data.WidthUnits;
		int h = rotated ? item.Data.WidthUnits : item.Data.HeightUnits;

		if (origin.X < 0 || origin.Y < 0 || 
			origin.X + w > WidthUnits || origin.Y + h > HeightUnits)
			return false;

		for (int x = 0; x < w; x++)
		for (int y = 0; y < h; y++)
		{
			if (_grid[origin.X + x, origin.Y + y] != null)
				return false;
		}
		return true;
	}

	public bool TryPlace(ItemInstance item, Vector2I origin, bool rotated = false)
	{
		if (!CanPlace(item, origin, rotated))
			return false;

		int w = rotated ? item.Data.HeightUnits : item.Data.WidthUnits;
		int h = rotated ? item.Data.WidthUnits : item.Data.HeightUnits;

		for (int x = 0; x < w; x++)
		for (int y = 0; y < h; y++)
			_grid[origin.X + x, origin.Y + y] = item.UniqueId;

		_placedItems[item.UniqueId] = new PlacedItem
		{
			Instance = item,
			Origin = origin,
			Rotated = rotated
		};

		return true;
	}

	public void Remove(ItemInstance item)
	{
		if (!_placedItems.TryGetValue(item.UniqueId, out var placed))
			return;

		int w = placed.Rotated ? item.Data.HeightUnits : item.Data.WidthUnits;
		int h = placed.Rotated ? item.Data.WidthUnits : item.Data.HeightUnits;

		for (int x = 0; x < w; x++)
		for (int y = 0; y < h; y++)
			_grid[placed.Origin.X + x, placed.Origin.Y + y] = null;

		_placedItems.Remove(item.UniqueId);
	}

	public IEnumerable<PlacedItem> GetAllPlaced() => _placedItems.Values;

	public float GetFillPercent()
	{
		int total = WidthUnits * HeightUnits;
		int occupied = 0;
		for (int x = 0; x < WidthUnits; x++)
		for (int y = 0; y < HeightUnits; y++)
			if (_grid[x, y] != null) occupied++;
		return (float)occupied / total;
	}
}
