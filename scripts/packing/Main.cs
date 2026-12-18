using Godot;

/// <summary>
/// Test scene script: builds a few sample items, spawns draggable pieces for them,
/// and shows the current score for one example NPC.
/// Replace the sample items with your own data when you are ready.
/// </summary>
public partial class Main : Node2D
{
	// The NPC we are packing the gift for (matches keys in ItemData.Affinities).
	private const string CurrentNpc = "grandma";

	private GiftBoxView _box;
	private Label _scoreLabel;

	public override void _Ready()
	{
		_box = GetNode<GiftBoxView>("GiftBoxView");
		_scoreLabel = GetNode<Label>("UI/ScoreLabel");

		// Whenever an item is placed or removed, refresh the score text.
		_box.BoxChanged += UpdateScore;

		// --- Sample items ---
		ItemData bear = new ItemData
		{
			Id = "bear", DisplayName = "Teddy Bear", BaseValue = 5, Color = Colors.SandyBrown,
			Shape = new Godot.Collections.Array<Vector2I> { new Vector2I(0, 0), new Vector2I(1, 0), new Vector2I(0, 1), new Vector2I(1, 1) }, // 2x2 square
			Affinities = new Godot.Collections.Dictionary<string, int> { { "kid", 6 }, { "grandma", 1 } }
		};
		ItemData scarf = new ItemData
		{
			Id = "scarf", DisplayName = "Scarf", BaseValue = 3, Color = Colors.IndianRed,
			Shape = new Godot.Collections.Array<Vector2I> { new Vector2I(0, 0), new Vector2I(1, 0), new Vector2I(2, 0) }, // 3-long line
			Affinities = new Godot.Collections.Dictionary<string, int> { { "grandma", 5 } }
		};
		ItemData lamp = new ItemData
		{
			Id = "lamp", DisplayName = "Lamp", BaseValue = 4, Color = Colors.Gold,
			Shape = new Godot.Collections.Array<Vector2I> { new Vector2I(0, 0), new Vector2I(0, 1), new Vector2I(0, 2), new Vector2I(1, 2) }, // L shape
			Affinities = new Godot.Collections.Dictionary<string, int> { { "grandma", 2 } }
		};

		// Spawn them to the right of the box.
		SpawnPiece(bear, new Vector2(550, 100));
		SpawnPiece(scarf, new Vector2(550, 250));
		SpawnPiece(lamp, new Vector2(550, 350));

		UpdateScore();
	}

	private void SpawnPiece(ItemData data, Vector2 position)
	{
		ItemPiece piece = new ItemPiece();
		piece.Setup(data, _box, position);
		GetNode("Items").AddChild(piece);
	}

	private void UpdateScore()
	{
		int score = _box.Grid.CalculateTotalScore(CurrentNpc);
		_scoreLabel.Text = $"Score for {CurrentNpc}: {score}   (drag pieces, press R while dragging to rotate)";
	}
}
