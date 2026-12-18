using Godot;
using System.Collections.Generic;

public class ItemInfo
{
	public string Id;
	public string Name;
	public string IconPath;
	public Vector2 Size;          // в клетках (можно 0.5)
	public bool IsTrash;
	public bool IsFragile;
	public bool IsValuable;
	public string Category;
	public string Hint;
}

public static class ItemDatabase
{
	public static List<ItemInfo> AllItems = new()
	{
		// ====================== МЕЛКИЕ ======================
		new ItemInfo {
			Id = "pen",
			Name = "Ручка",
			IconPath = "res://assets/items/pen.png",
			Size = new Vector2(0.5f, 1f),
			Category = "Stationery"
		},
		new ItemInfo {
			Id = "pencil",
			Name = "Карандаш",
			IconPath = "res://assets/items/pencil.png",
			Size = new Vector2(0.5f, 1f),
			Category = "Stationery"
		},
		new ItemInfo {
			Id = "eraser",
			Name = "Ластик",
			IconPath = "res://assets/items/earser.png",   // у тебя файл называется earser
			Size = new Vector2(0.5f, 0.5f),
			Category = "Stationery"
		},
		new ItemInfo {
			Id = "money",
			Name = "Монета",
			IconPath = "res://assets/items/money.png",
			Size = new Vector2(0.5f, 0.5f),
			Category = "Other"
		},
		new ItemInfo {
			Id = "key",
			Name = "Ключ",
			IconPath = "res://assets/items/key.png",
			Size = new Vector2(0.5f, 1f),
			Category = "Other"
		},
		new ItemInfo {
			Id = "battery",
			Name = "Батарейка",
			IconPath = "res://assets/items/battery.png",
			Size = new Vector2(0.5f, 0.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "jar_lid",
			Name = "Крышка от банки",
			IconPath = "res://assets/items/jar lid.png",
			Size = new Vector2(0.5f, 0.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "knife",
			Name = "Нож",
			IconPath = "res://assets/items/knife.png",
			Size = new Vector2(0.5f, 2f),
			Category = "Tableware"
		},
		new ItemInfo {
			Id = "toothbrush",
			Name = "Зубная щётка",
			IconPath = "res://assets/items/toothbrush.png",  // опечатка в названии файла
			Size = new Vector2(0.5f, 1.5f),
			Category = "Hygiene"
		},
		new ItemInfo {
			Id = "comb",
			Name = "Расчёска",
			IconPath = "res://assets/items/comb.png",
			Size = new Vector2(1f, 1.5f),
			Category = "Hygiene"
		},
		new ItemInfo {
			Id = "bandage",
			Name = "Бинт",
			IconPath = "res://assets/items/bandage.png",
			Size = new Vector2(1f, 1f),
			Category = "FirstAid"
		},
		new ItemInfo {
			Id = "lipstick",
			Name = "Помада",
			IconPath = "res://assets/items/lipstick.png",
			Size = new Vector2(0.5f, 0.5f),
			Category = "Hygiene"
		},

		// ====================== СРЕДНИЕ ======================
		new ItemInfo {
			Id = "notebook",
			Name = "Тетрадь",
			IconPath = "res://assets/items/notebook.png",
			Size = new Vector2(1f, 1f),
			Category = "Stationery"
		},
		new ItemInfo {
			Id = "notepad",
			Name = "Блокнот",
			IconPath = "res://assets/items/notepad.png",
			Size = new Vector2(1f, 1.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "journal",
			Name = "Журнал",
			IconPath = "res://assets/items/journal.png",
			Size = new Vector2(1f, 1f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "folder",
			Name = "Папка с документами",
			IconPath = "res://assets/items/folder.png",
			Size = new Vector2(1.5f, 2f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "calendar",
			Name = "Календарь",
			IconPath = "res://assets/items/calendar.png",
			Size = new Vector2(1f, 1.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "cup",
			Name = "Кружка",
			IconPath = "res://assets/items/cup.png",
			Size = new Vector2(1f, 1f),
			Category = "Tableware"
		},
		new ItemInfo {
			Id = "dish",
			Name = "Тарелка",
			IconPath = "res://assets/items/dish.png",
			Size = new Vector2(1.5f, 1.5f),
			Category = "Tableware"
		},
		new ItemInfo {
			Id = "saucepan",
			Name = "Кастрюля",
			IconPath = "res://assets/items/saucepan.png",
			Size = new Vector2(2f, 2f),
			Category = "Tableware"
		},
		new ItemInfo {
			Id = "teapot",
			Name = "Чайник",
			IconPath = "res://assets/items/teapot.png",
			Size = new Vector2(2f, 2f),
			Category = "Tableware"
		},
		new ItemInfo {
			Id = "tin_can",
			Name = "Банка консервная",
			IconPath = "res://assets/items/tin can.png",
			Size = new Vector2(1f, 1f),
			Category = "Food"
		},
		new ItemInfo {
			Id = "tea_pack",
			Name = "Пачка чая",
			IconPath = "res://assets/items/tea pack.png",
			Size = new Vector2(1f, 1f),
			Category = "Food"
		},
		new ItemInfo {
			Id = "grains",
			Name = "Пакет с крупами",
			IconPath = "res://assets/items/grains in bags.png",
			Size = new Vector2(1f, 1.5f),
			Category = "Food"
		},
		new ItemInfo {
			Id = "shower_gel",
			Name = "Гель для душа",
			IconPath = "res://assets/items/shower gel.png",
			Size = new Vector2(0.5f, 1.5f),
			Category = "Hygiene"
		},
		new ItemInfo {
			Id = "shampoo",
			Name = "Шампунь",
			IconPath = "res://assets/items/shampoo.png",
			Size = new Vector2(0.5f, 1.5f),
			Category = "Hygiene"
		},
		new ItemInfo {
			Id = "controller",
			Name = "Пульт",
			IconPath = "res://assets/items/controller.png",
			Size = new Vector2(0.5f, 1.5f),
			Category = "Electronics"
		},
		new ItemInfo {
			Id = "calculator",
			Name = "Калькулятор",
			IconPath = "res://assets/items/calculator.png",
			Size = new Vector2(1f, 1.5f),
			Category = "Electronics"
		},
		new ItemInfo {
			Id = "lantern",
			Name = "Фонарик",
			IconPath = "res://assets/items/lantern.png",
			Size = new Vector2(0.5f, 1.5f),
			Category = "Electronics"
		},
		new ItemInfo {
			Id = "vase",
			Name = "Ваза",
			IconPath = "res://assets/items/vase.png",
			Size = new Vector2(1f, 1.5f),
			IsFragile = true,
			Category = "Decor"
		},
		new ItemInfo {
			Id = "plush_toy",
			Name = "Мягкая игрушка",
			IconPath = "res://assets/items/plush toy.png",
			Size = new Vector2(1.5f, 1.5f),
			Category = "Toys"
		},
		new ItemInfo {
			Id = "table_game",
			Name = "Настольная игра",
			IconPath = "res://assets/items/table game.png",
			Size = new Vector2(2f, 2f),
			Category = "Toys"
		},
		new ItemInfo {
			Id = "constructor",
			Name = "Конструктор",
			IconPath = "res://assets/items/constructor.png",
			Size = new Vector2(2f, 2f),
			Category = "Toys"
		},

		// ====================== КРУПНЫЕ ======================
		new ItemInfo {
			Id = "curtains",
			Name = "Шторы",
			IconPath = "res://assets/items/curtains.png",
			Size = new Vector2(2f, 3f),
			Category = "Textile"
		},
		new ItemInfo {
			Id = "tablecloth",
			Name = "Скатерть",
			IconPath = "res://assets/items/tablecloth.png",
			Size = new Vector2(2f, 2f),
			Category = "Textile"
		},
		new ItemInfo {
			Id = "iron",
			Name = "Утюг",
			IconPath = "res://assets/items/iron.png",
			Size = new Vector2(1.5f, 2f),
			Category = "Appliances"
		},
		new ItemInfo {
			Id = "fan",
			Name = "Фен",
			IconPath = "res://assets/items/fan.png",
			Size = new Vector2(1.5f, 1.5f),
			Category = "Appliances"
		},
		new ItemInfo {
			Id = "lamp",
			Name = "Настольная лампа",
			IconPath = "res://assets/items/lamp.png",
			Size = new Vector2(1.5f, 2.5f),
			Category = "Lighting"
		},
		new ItemInfo {
			Id = "guitar",
			Name = "Гитара",
			IconPath = "res://assets/items/guitar.png",
			Size = new Vector2(1.5f, 3f),
			Category = "Music"
		},
		new ItemInfo {
			Id = "laptop",
			Name = "Ноутбук",
			IconPath = "res://assets/items/laptop.png",
			Size = new Vector2(2.5f, 2f),
			Category = "Electronics"
		},
		new ItemInfo {
			Id = "tablet",
			Name = "Планшет",
			IconPath = "res://assets/items/tablet.png",
			Size = new Vector2(2f, 1.5f),
			Category = "Electronics"
		},
		new ItemInfo {
			Id = "toolbox",
			Name = "Ящик с инструментами",
			IconPath = "res://assets/items/toolboxx.png",
			Size = new Vector2(2.5f, 2f),
			Category = "Tools"
		},
		new ItemInfo {
			Id = "skis",
			Name = "Лыжи",
			IconPath = "res://assets/items/skis.png",
			Size = new Vector2(1f, 4f),
			Category = "Sport"
		},
		new ItemInfo {
			Id = "dumbbells",
			Name = "Гантели",
			IconPath = "res://assets/items/dumbbells.png",
			Size = new Vector2(2f, 1f),
			Category = "Sport"
		},
		new ItemInfo {
			Id = "yoga_mat",
			Name = "Коврик для йоги",
			IconPath = "res://assets/items/a yoga mat.png",
			Size = new Vector2(1f, 3f),
			Category = "Sport"
		},

		// ====================== ОСОБЫЕ / СЮЖЕТНЫЕ ======================
		new ItemInfo {
			Id = "clock",
			Name = "Дедушкины часы",
			IconPath = "res://assets/items/clock.png",
			Size = new Vector2(2f, 3f),
			IsValuable = true,
			Category = "Special",
			Hint = "Старые часы, которые ещё ходят..."
		},
		new ItemInfo {
			Id = "relic",
			Name = "Семейная реликвия",
			IconPath = "res://assets/items/relic.png",
			Size = new Vector2(1.5f, 1.5f),
			IsValuable = true,
			Category = "Special"
		},
		new ItemInfo {
			Id = "broken_dish",
			Name = "Битые тарелки",
			IconPath = "res://assets/items/broken dish.png",
			Size = new Vector2(1f, 1f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "newspaper",
			Name = "Старые газеты",
			IconPath = "res://assets/items/newspaper.png",
			Size = new Vector2(1.5f, 1.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "glass_bottles",
			Name = "Пустые бутылки",
			IconPath = "res://assets/items/glass bottles.png",
			Size = new Vector2(0.5f, 1.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "tea_service",
			Name = "Бабушкин сервиз",
			IconPath = "res://assets/items/tea service.png",
			Size = new Vector2(2f, 2f),
			IsValuable = true,
			IsFragile = true,
			Category = "Special"
		},
		new ItemInfo {
			Id = "christmas_box",
			Name = "Коробка с ёлочными игрушками",
			IconPath = "res://assets/items/box with cristmass tree decor.png",
			Size = new Vector2(2f, 2f),
			Category = "Special"
		},
		new ItemInfo {
			Id = "tape_recorder",
			Name = "Старый магнитофон",
			IconPath = "res://assets/items/tape recorder.png",
			Size = new Vector2(2.5f, 1.5f),
			IsValuable = true,
			Category = "Special"
		},
		new ItemInfo {
			Id = "stamps",
			Name = "Коллекция марок",
			IconPath = "res://assets/items/stamps collection.png",
			Size = new Vector2(1f, 1f),
			IsValuable = true,
			Category = "Special"
		},
		new ItemInfo {
			Id = "old_tables",
			Name = "Старые таблички",
			IconPath = "res://assets/items/old tables.png",
			Size = new Vector2(1.5f, 1.5f),
			IsTrash = true,
			Category = "Trash"
		},
		new ItemInfo {
			Id = "hairbrush",
			Name = "Расчёска / щётка",
			IconPath = "res://assets/items/hairbrush.png",
			Size = new Vector2(1f, 1.5f),
			Category = "Hygiene"
		},
	};

	public static ItemInfo GetById(string id)
	{
		return AllItems.Find(item => item.Id == id);
	}

	public static ItemInfo GetByName(string name)
	{
		return AllItems.Find(item => item.Name == name);
	}
}
