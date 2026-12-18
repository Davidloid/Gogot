using Godot;

public static class BoxGenerator
{
	// Генерирует случайный размер коробки в клетках (потом умножаем на 2)
	public static Vector2I GenerateRandomBoxSize(int minCells = 3, int maxCells = 6)
	{
		int w = GD.RandRange(minCells, maxCells);
		int h = GD.RandRange(minCells, maxCells);
		return new Vector2I(w * 2, h * 2); // сразу в юнитах
	}
}
