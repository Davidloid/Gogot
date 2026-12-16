using Godot;
using System.Collections.Generic;

/// <summary>
/// The LOGIC of the gift box. Knows nothing about drawing or the mouse.
/// It answers: "which cells are usable?", "does this item fit?", "what is the score?".
/// Being a plain C# class makes it easy to test and reuse.
///
/// Coordinates: a "cell" is a Vector2I (x = column, y = row), (0,0) is the top-left.
/// </summary>
public class GiftBoxGrid
{
	public int Width { get; }
	public int Height { get; }

	// true = this cell is part of the box (items can go here), false = blocked/outside.
	private readonly bool[,] _active;

	// Which placed item covers each cell. A cell missing from this dictionary is empty.
	private readonly Dictionary<Vector2I, PlacedItem> _cellOwner = new();

	// Every item currently in the box.
	private readonly List<PlacedItem> _placedItems = new();

	public IReadOnlyList<PlacedItem> PlacedItems => _placedItems;

	/// <summary>Create a grid from a bool array: true = active cell.</summary>
	public GiftBoxGrid(bool[,] activeCells)
	{
		_active = activeCells;
		Width = activeCells.GetLength(0);
		Height = activeCells.GetLength(1);
	}

	/// <summary>
	/// Handy way to design a box shape with text. 'X' = active cell, anything else = blocked.
	/// Example (a plus-shaped box):
	///   ".X."
	///   "XXX"
	///   ".X."
	/// </summary>
	public static GiftBoxGrid FromMask(string[] rows)
	{
		int height = rows.Length;
		int width = 0;
		foreach (string row in rows)
			if (row.Length > width) width = row.Length;

		bool[,] active = new bool[width, height];
		for (int y = 0; y < height; y++)
			for (int x = 0; x < rows[y].Length; x++)
				active[x, y] = rows[y][x] == 'X';

		return new GiftBoxGrid(active);
	}

	// ---------- Queries ----------

	/// <summary>Is the cell inside the array AND marked active?</summary>
	public bool IsActive(Vector2I cell)
	{
		if (cell.X < 0 || cell.Y < 0 || cell.X >= Width || cell.Y >= Height)
			return false;
		return _active[cell.X, cell.Y];
	}

	/// <summary>Is the cell active and not covered by another item?</summary>
	public bool IsFree(Vector2I cell)
	{
		return IsActive(cell) && !_cellOwner.ContainsKey(cell);
	}

	/// <summary>The item covering this cell, or null.</summary>
	public PlacedItem GetItemAt(Vector2I cell)
	{
		_cellOwner.TryGetValue(cell, out PlacedItem owner);
		return owner;
	}

	// ---------- Placing / removing ----------

	/// <summary>
	/// Would this item fit with its top-left corner at 'origin'?
	/// Every cell of the shape must be active and free.
	/// </summary>
	public bool CanPlace(ItemData item, int quarterTurns, Vector2I origin)
	{
		foreach (Vector2I offset in item.GetCells(quarterTurns))
		{
			if (!IsFree(origin + offset))
				return false;
		}
		return true;
	}

	/// <summary>
	/// Try to place the item. Returns the PlacedItem record on success, or null if it doesn't fit.
	/// </summary>
	public PlacedItem TryPlace(ItemData item, int quarterTurns, Vector2I origin)
	{
		if (!CanPlace(item, quarterTurns, origin))
			return null;

		Vector2I[] offsets = item.GetCells(quarterTurns);
		Vector2I[] absoluteCells = new Vector2I[offsets.Length];

		PlacedItem placed = new PlacedItem
		{
			Item = item,
			QuarterTurns = quarterTurns,
			Origin = origin,
			Cells = absoluteCells
		};

		for (int i = 0; i < offsets.Length; i++)
		{
			absoluteCells[i] = origin + offsets[i];
			_cellOwner[absoluteCells[i]] = placed; // mark the cell as occupied
		}

		_placedItems.Add(placed);
		return placed;
	}

	/// <summary>Remove a previously placed item and free its cells.</summary>
	public void Remove(PlacedItem placed)
	{
		if (placed == null) return;

		foreach (Vector2I cell in placed.Cells)
			_cellOwner.Remove(cell);

		_placedItems.Remove(placed);
	}

	// ---------- Scoring ----------

	/// <summary>
	/// Score of ONE placed item for a given NPC: base value + that NPC's bonus.
	/// (To use multipliers later, change this one method.)
	/// </summary>
	public int GetItemScore(PlacedItem placed, string npcId)
	{
		return placed.Item.BaseValue + placed.Item.GetAffinityBonus(npcId);
	}

	/// <summary>Total score of everything in the box for the given NPC (pass null for "no NPC").</summary>
	public int CalculateTotalScore(string npcId)
	{
		int total = 0;
		foreach (PlacedItem placed in _placedItems)
			total += GetItemScore(placed, npcId);
		return total;
	}

	/// <summary>How many active cells are still empty (useful for a "box is full" check).</summary>
	public int CountFreeCells()
	{
		int free = 0;
		for (int x = 0; x < Width; x++)
			for (int y = 0; y < Height; y++)
				if (IsFree(new Vector2I(x, y)))
					free++;
		return free;
	}
}
