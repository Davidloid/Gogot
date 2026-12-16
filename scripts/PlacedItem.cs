using Godot;

/// <summary>
/// Records that one item currently sits on the grid:
/// which item, how it is rotated, where its origin is, and which grid cells it covers.
/// Plain C# class (not a Node) - it is just a small record kept by GiftBoxGrid.
/// </summary>
public class PlacedItem
{
	public ItemData Item;
	public int QuarterTurns;   // 0..3, number of 90-degree clockwise turns
	public Vector2I Origin;    // grid cell where the shape's top-left corner sits
	public Vector2I[] Cells;   // the ABSOLUTE grid cells this item covers
}
