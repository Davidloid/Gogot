using Godot;

/// <summary>
/// Окно магазина. Открывается из ShopStation, блокирует игрока через GameState.IsUiOpen.
/// Покупка: проверили монеты → выдали предмет через InventoryBridge → списали монеты.
/// (Отдельный ShopManager не нужен: деньги лежат в GameState, а предметы выдаёт InventoryBridge.)
/// </summary>
public partial class ShopMenu : CanvasLayer
{
	[Signal] public delegate void ClosedEventHandler();

	private Label _coinsLabel;
	private Label _messageLabel;
	private VBoxContainer _itemsContainer;
	private Button _closeButton;

	private Godot.Collections.Array<ShopItem> _stock = new();

	public override void _Ready()
	{
		// "%Имя" находит узел по Unique Name (ПКМ → Access as Unique Name).
		_coinsLabel = GetNode<Label>("%CoinsLabel");
		_messageLabel = GetNode<Label>("%MessageLabel");
		_itemsContainer = GetNode<VBoxContainer>("%ItemsContainer");
		_closeButton = GetNode<Button>("%CloseButton");

		_closeButton.Pressed += Close;

		Visible = false; // в начале игры магазин закрыт
	}

	public void Open(Godot.Collections.Array<ShopItem> stock)
	{
		if (Visible) return;

		_stock = stock ?? new Godot.Collections.Array<ShopItem>();
		_messageLabel.Text = "";
		RebuildList();
		RefreshCoins();

		Visible = true;
		GameState.Instance?.SetUiOpen(true); // игрок «замирает»
		_closeButton.GrabFocus();
	}

	public void Close()
	{
		if (!Visible) return;

		Visible = false;
		GameState.Instance?.SetUiOpen(false); // игрок снова может ходить
		EmitSignal(SignalName.Closed);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		// Esc закрывает магазин.
		if (Visible && @event.IsActionPressed("ui_cancel"))
		{
			Close();
			GetViewport().SetInputAsHandled();
		}
	}

	/// <summary>Строим строки товаров кодом: по одной на каждый ShopItem.</summary>
	private void RebuildList()
	{
		foreach (Node child in _itemsContainer.GetChildren())
		{
			_itemsContainer.RemoveChild(child);
			child.QueueFree();
		}

		foreach (ShopItem entry in _stock)
		{
			if (entry?.Item == null) continue; // пропускаем пустые строки прилавка

			var row = new HBoxContainer();

			// Иконка. Если текстуры нет, место просто остаётся пустым (добавите потом).
			var icon = new TextureRect
			{
				Texture = entry.Item.Icon,
				CustomMinimumSize = new Vector2(32, 32),
				ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
				StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
			};

			var label = new Label
			{
				Text = $"{entry.Item.DisplayName} — {entry.GetPrice()} мон.",
				SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
			};

			var buyButton = new Button { Text = "Купить" };
			buyButton.Pressed += () => OnBuyPressed(entry);

			row.AddChild(icon);
			row.AddChild(label);
			row.AddChild(buyButton);
			_itemsContainer.AddChild(row);
		}
	}

	private void OnBuyPressed(ShopItem entry)
	{
		GameState state = GameState.Instance;
		InventoryBridge inventory = InventoryBridge.Instance;

		if (entry?.Item == null || state == null || inventory == null)
		{
			ShowMessage("Ошибка настройки (проверьте Autoload)");
			return;
		}

		int price = entry.GetPrice();

		if (!state.CanAfford(price))
		{
			ShowMessage("Не хватает монет!");
			return;
		}

		// Сначала выдаём предмет. Если инвентарь отказал (полон), деньги НЕ списываем.
		if (!inventory.GiveItem(entry.Item, entry.AmountPerPurchase))
		{
			ShowMessage("Инвентарь не принял предмет");
			return;
		}

		state.TrySpend(price);
		RefreshCoins();
		ShowMessage($"Куплено: {entry.Item.DisplayName}");
	}

	private void RefreshCoins()
	{
		int coins = GameState.Instance?.Coins ?? 0;
		_coinsLabel.Text = $"Монеты: {coins}";
	}

	private void ShowMessage(string text) => _messageLabel.Text = text;
}
