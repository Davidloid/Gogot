using Godot;

/// <summary>
/// Общее состояние игры. Живёт между сменами сцен (Autoload).
/// Здесь только то, что нужно нашим трём механикам:
///   1) "игрок сейчас в UI?"   2) тестовые монеты   3) в какую точку спавна войти.
/// </summary>
public partial class GameState : Node
{
	/// <summary>Доступ из любого скрипта: GameState.Instance.</summary>
	public static GameState Instance { get; private set; }

	/// <summary>true, пока открыт магазин (или другое меню). Игрок в это время стоит на месте.</summary>
	public bool IsUiOpen { get; private set; }

	/// <summary>Тестовый баланс.</summary>
	public int Coins { get; private set; } = 100;

	/// <summary>ID спавна, куда нужно поставить игрока в следующей сцене. Заполняет DoorPortal.</summary>
	public string NextSpawnId { get; set; } = "";

	public override void _EnterTree()
	{
		// _EnterTree срабатывает раньше, чем _Ready у других узлов, поэтому Instance готов заранее.
		Instance = this;
	}

	public override void _ExitTree()
	{
		if (Instance == this) Instance = null;
	}

	public void SetUiOpen(bool value) => IsUiOpen = value;

	public bool CanAfford(int price) => Coins >= price;

	/// <summary>Списывает монеты, если хватает. Возвращает true при успехе.</summary>
	public bool TrySpend(int price)
	{
		if (price < 0 || Coins < price) return false;
		Coins -= price;
		return true;
	}

	public void AddCoins(int amount) => Coins += amount;

	/// <summary>Отдаёт ID спавна и сразу сбрасывает его, чтобы он не "залип" на следующие загрузки.</summary>
	public string ConsumeNextSpawnId()
	{
		string id = NextSpawnId;
		NextSpawnId = "";
		return id;
	}
}
