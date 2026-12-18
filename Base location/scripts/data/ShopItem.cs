using Godot;

/// <summary>
/// Одна строка прилавка: какой предмет, сколько штук за покупку, можно ли переопределить цену.
/// </summary>
[GlobalClass]
public partial class ShopItem : Resource
{
	[Export] public ItemData Item { get; set; }

	/// <summary>Сколько штук выдаётся за одну покупку.</summary>
	[Export] public int AmountPerPurchase { get; set; } = 1;

	/// <summary>-1 = брать цену из ItemData. Любое число >= 0 = своя цена в этом магазине.</summary>
	[Export] public int PriceOverride { get; set; } = -1;

	public int GetPrice()
	{
		if (PriceOverride >= 0) return PriceOverride;
		return Item != null ? Item.Price : 0;
	}
}
