using Godot;

/// <summary>
/// The VISUAL side of the box. Owns a GiftBoxGrid (the logic), draws the cells,
/// and converts between screen positions and grid cells.
/// ItemPiece nodes talk to this class when they are dropped or picked up.
/// </summary>
public partial class GiftBoxView : Node2D
{
	/// <summary>Emitted whenever an item is placed or removed. Main listens to update the score.</summary>
	[Signal] public delegate void BoxChangedEventHandler();

	/// <summary>Size of one grid cell in pixels.</summary>
	[Export] public int CellSize = 64;

	public GiftBoxGrid Grid { get; private set; }

	public override void _Ready()
	{
		// Default layout so the scene works immediately. Main can replace it with SetLayout().
		SetLayout(new[]
		{
			".XXXX.",
			"XXXXXX",
			"XXXXXX",
			".XXXX.",
		});
	}

	/// <summary>Change the box shape using a text mask ('X' = usable cell).</summary>
	public void SetLayout(string[] mask)
	{
		Grid = GiftBoxGrid.FromMask(mask);
		QueueRedraw();
	}

	// ---------- Drawing ----------

	public override void _Draw()
	{
		if (Grid == null) return;

		for (int x = 0; x < Grid.Width; x++)
		{
			for (int y = 0; y < Grid.Height; y++)
			{
				Vector2I cell = new Vector2I(x, y);
				if (!Grid.IsActive(cell)) continue; // blocked cells are not drawn

				Rect2 rect = new Rect2(CellToLocal(cell), new Vector2(CellSize, CellSize));
				DrawRect(rect, new Color(0.95f, 0.9f, 0.8f));                 // cell fill
				DrawRect(rect, new Color(0.4f, 0.3f, 0.2f), false, 2f);       // cell border
			}
		}
	}

	// ---------- Coordinate helpers ----------

	/// <summary>Top-left pixel (in this node's local space) of a grid cell.</summary>
	public Vector2 CellToLocal(Vector2I cell)
	{
		return new Vector2(cell.X * CellSize, cell.Y * CellSize);
	}

	/// <summary>Nearest grid cell to a local pixel position (rounds, so snapping feels natural).</summary>
	public Vector2I LocalToNearestCell(Vector2 local)
	{
		return new Vector2I(
			Mathf.RoundToInt(local.X / CellSize),
			Mathf.RoundToInt(local.Y / CellSize));
	}

	// ---------- Called by ItemPiece ----------

	/// <summary>
	/// Try to drop a piece into the box at its current screen position.
	/// On success the piece snaps to the grid. Returns true if it was placed.
	/// </summary>
	public bool TryPlaceItem(ItemPiece piece)
	{
		// Where is the piece's top-left corner relative to the box?
		Vector2 local = ToLocal(piece.GlobalPosition);
		Vector2I origin = LocalToNearestCell(local);

		PlacedItem placed = Grid.TryPlace(piece.Data, piece.QuarterTurns, origin);
		if (placed == null)
			return false; // doesn't fit

		piece.Placement = placed;
		piece.GlobalPosition = ToGlobal(CellToLocal(origin)); // snap!
		EmitSignal(SignalName.BoxChanged);
		return true;
	}

	/// <summary>Take a piece out of the box (called when the player picks it up).</summary>
	public void RemoveItem(ItemPiece piece)
	{
		if (piece.Placement == null) return;

		Grid.Remove(piece.Placement);
		piece.Placement = null;
		EmitSignal(SignalName.BoxChanged);
	}
}
