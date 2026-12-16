using Godot;

/// <summary>
/// A draggable item on screen. It draws its shape as coloured squares,
/// can be dragged with the left mouse button, and rotated with R while dragging.
/// When released it asks the GiftBoxView to place it; if that fails it goes back
/// to where it was before.
/// </summary>
public partial class ItemPiece : Node2D
{
	public ItemData Data { get; private set; }

	/// <summary>How many 90-degree clockwise turns the piece currently has (0..3).</summary>
	public int QuarterTurns { get; private set; }

	/// <summary>Set by GiftBoxView when the piece is inside the box; null when it is not.</summary>
	public PlacedItem Placement;

	private GiftBoxView _box;
	private int _cellSize;

	private bool _dragging;
	private Vector2 _grabOffset;      // keeps the piece from jumping to the cursor
	private Vector2 _homePosition;    // where to return if the drop is invalid
	private int _homeTurns;           // rotation to restore if the drop is invalid
	private bool _wasPlacedBeforeDrag;

	/// <summary>Call this once after creating the piece, before adding it to the scene.</summary>
	public void Setup(ItemData data, GiftBoxView box, Vector2 startPosition)
	{
		Data = data;
		_box = box;
		_cellSize = box.CellSize;
		Position = startPosition;
	}

	// ---------- Drawing ----------

	public override void _Draw()
	{
		if (Data == null) return;

		foreach (Vector2I cell in Data.GetCells(QuarterTurns))
		{
			Rect2 rect = new Rect2(cell.X * _cellSize, cell.Y * _cellSize, _cellSize, _cellSize);
			DrawRect(rect, Data.Color);
			DrawRect(rect, Colors.Black, false, 2f);
		}
	}

	// ---------- Input ----------

	public override void _UnhandledInput(InputEvent e)
	{
		if (e is InputEventMouseButton mouse && mouse.ButtonIndex == MouseButton.Left)
		{
			if (mouse.Pressed && !_dragging && IsMouseOverPiece())
				StartDrag();
			else if (!mouse.Pressed && _dragging)
				EndDrag();
		}
		else if (e is InputEventMouseMotion && _dragging)
		{
			GlobalPosition = GetGlobalMousePosition() + _grabOffset;
		}
		else if (e is InputEventKey key && _dragging && key.Pressed && !key.Echo && key.Keycode == Key.R)
		{
			QuarterTurns = (QuarterTurns + 1) % 4; // rotate 90 degrees clockwise
			QueueRedraw();
		}
	}

	/// <summary>True if the mouse is on one of the squares of this piece.</summary>
	private bool IsMouseOverPiece()
	{
		Vector2 local = GetLocalMousePosition();
		Vector2I cell = new Vector2I(
			Mathf.FloorToInt(local.X / _cellSize),
			Mathf.FloorToInt(local.Y / _cellSize));

		foreach (Vector2I c in Data.GetCells(QuarterTurns))
			if (c == cell) return true;
		return false;
	}

	private void StartDrag()
	{
		GetViewport().SetInputAsHandled(); // so pieces underneath don't also grab it

		_homePosition = GlobalPosition;
		_homeTurns = QuarterTurns;
		_wasPlacedBeforeDrag = Placement != null;

		// Lift the piece out of the box so its old cells become free.
		_box.RemoveItem(this);

		_grabOffset = GlobalPosition - GetGlobalMousePosition();
		_dragging = true;
		ZIndex = 10; // draw above everything else while dragging
	}

	private void EndDrag()
	{
		_dragging = false;
		ZIndex = 0;

		// Try to snap into the box.
		if (_box.TryPlaceItem(this))
			return;

		// Invalid drop: go back to where we started.
		QuarterTurns = _homeTurns;
		GlobalPosition = _homePosition;
		QueueRedraw();

		// If it was inside the box before, put it back in the grid too.
		if (_wasPlacedBeforeDrag)
			_box.TryPlaceItem(this);
	}
}
