using Godot;

/// <summary>
/// Pure DATA for one kind of gift item (no behaviour, no drawing).
/// It is a Godot Resource, so you can later create items as .tres files in the
/// editor (right-click > New Resource > ItemData). For now Main.cs creates them in code.
/// </summary>
[GlobalClass]
public partial class ItemData : Resource
{
	/// <summary>Unique name used to identify the item, e.g. "teddy_bear".</summary>
	[Export] public string Id = "";

	[Export] public string DisplayName = "";

	/// <summary>Score this item is worth on its own.</summary>
	[Export] public int BaseValue = 1;

	/// <summary>Colour used for the placeholder drawing.</summary>
	[Export] public Color Color = Colors.Orange;

	/// <summary>
	/// The item's shape: a list of cell offsets relative to each other.
	/// (Godot can't export Vector2I[], so we use Godot.Collections.Array<Vector2I>.)
	/// Example L-shape: (0,0) (0,1) (0,2) (1,2)
	/// X grows to the right, Y grows DOWN (Godot 2D convention).
	/// </summary>
	[Export] public Godot.Collections.Array<Vector2I> Shape = new() { Vector2I.Zero };

	/// <summary>
	/// Who likes this item and how much extra score they give.
	/// Key = NPC id (or category), Value = bonus points.
	/// Example: { "grandma": 5, "kid": 2 }
	/// (Typed Godot dictionaries need Godot 4.4+. On older versions, replace this with
	/// a normal C# Dictionary filled in code.)
	/// </summary>
	[Export] public Godot.Collections.Dictionary<string, int> Affinities = new();

	/// <summary>Bonus this item gives for the given NPC (0 if they don't care).</summary>
	public int GetAffinityBonus(string npcId)
	{
		if (npcId != null && Affinities.ContainsKey(npcId))
			return Affinities[npcId];
		return 0;
	}

	/// <summary>
	/// Returns the shape rotated clockwise by (quarterTurns * 90 degrees).
	/// The result is shifted so its top-left corner is always (0,0),
	/// which keeps the "origin" of the item easy to reason about.
	/// </summary>
	public Vector2I[] GetCells(int quarterTurns)
	{
		int turns = ((quarterTurns % 4) + 4) % 4; // keep it in 0..3, even if negative
		// Copy the exported Godot array into a normal C# array so we never modify the original.
		Vector2I[] result = new Vector2I[Shape.Count];
		for (int i = 0; i < Shape.Count; i++)
			result[i] = Shape[i];

		// Rotate 90 degrees clockwise 'turns' times.
		// On screen (Y points down) a clockwise turn maps (x, y) -> (-y, x).
		for (int t = 0; t < turns; t++)
		{
			for (int i = 0; i < result.Length; i++)
				result[i] = new Vector2I(-result[i].Y, result[i].X);
		}

		// Shift so the smallest X and Y become 0.
		int minX = int.MaxValue;
		int minY = int.MaxValue;
		foreach (Vector2I c in result)
		{
			if (c.X < minX) minX = c.X;
			if (c.Y < minY) minY = c.Y;
		}
		for (int i = 0; i < result.Length; i++)
			result[i] -= new Vector2I(minX, minY);

		return result;
	}
}
