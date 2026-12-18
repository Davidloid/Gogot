/// <summary>
/// Контракт для НАСТОЯЩЕГО инвентаря (его пишет тиммейт).
/// Достаточно реализовать один метод.
/// </summary>
public interface IInventoryService
{
	/// <summary>Пытается добавить предмет. Вернуть false, если места нет.</summary>
	bool TryAddItem(ItemData item, int amount);
}
