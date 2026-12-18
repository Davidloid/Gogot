using Godot;
using System;

/// <summary>
/// МОСТ между нашим кодом и инвентарём тиммейта.
/// Наши скрипты (PickupItem, ShopMenu) знают только про этот класс.
///
/// Как подключить настоящий инвентарь (вариант А, рекомендую):
///     // в скрипте тиммейта, который реализует IInventoryService:
///     public override void _Ready() => InventoryBridge.Instance.Backend = this;
///
/// Вариант Б (только «послушать» выдачу, например для звука или всплывашки):
///     InventoryBridge.Instance.ItemGiven += (item, amount) => { ... };
///
/// Пока Backend не назначен, работает заглушка: просто печатает в консоль и говорит "ок".
/// </summary>
public partial class InventoryBridge : Node
{
	public static InventoryBridge Instance { get; private set; }

	/// <summary>Настоящий инвентарь. Если null, работает заглушка.</summary>
	public IInventoryService Backend { get; set; }

	/// <summary>Событие «предмет выдан игроку». Срабатывает после успешной выдачи.</summary>
	public event Action<ItemData, int> ItemGiven;

	public override void _EnterTree() => Instance = this;

	public override void _ExitTree()
	{
		if (Instance == this) Instance = null;
	}

	/// <summary>
	/// Единая точка выдачи предмета (подбор и покупка идут сюда).
	/// Возвращает true, если предмет принят (иначе его нельзя убирать с пола / списывать деньги).
	/// </summary>
	public bool GiveItem(ItemData item, int amount)
	{
		if (item == null || amount <= 0)
		{
			GD.PushWarning("InventoryBridge.GiveItem: пустой предмет или количество <= 0");
			return false;
		}

		if (Backend != null)
		{
			if (!Backend.TryAddItem(item, amount)) return false; // инвентарь отказал (например, полон)
		}
		else
		{
			// Заглушка: в Godot вместо Debug.Print используется GD.Print
			GD.Print($"[InventoryBridge STUB] +{amount} x {item.DisplayName} (id: {item.Id})");
		}

		ItemGiven?.Invoke(item, amount);
		return true;
	}
}
