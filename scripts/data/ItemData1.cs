using Godot;
using System;

[GlobalClass]
public partial class ItemData : Resource
{
	[Export] public string Id { get; set; } = "";
	[Export] public string DisplayName { get; set; } = "";
	
	[Export] public Texture2D Icon { get; set; }
	
	// Размер в клетках (можно 0.5)
	[Export] public Vector2 SizeInCells { get; set; } = new Vector2(1, 1);
	
	[Export] public ItemCategory Category { get; set; }
	
	[Export] public bool IsTrash { get; set; } = false;
	[Export] public bool IsFragile { get; set; } = false;
	[Export] public bool IsValuable { get; set; } = false;
	
	[Export] public int Value { get; set; } = 0;
	
	// Завуалированная подсказка (для NPC)
	[Export(PropertyHint.MultilineText)] 
	public string HintText { get; set; } = "";
}

public enum ItemCategory
{
	Stationery,     
	Trash,          
	Tableware,    
	Hygiene,        
	FirstAid,     
	Other,
	Food,           
	Clothing,       
	Tools,          
	Electronics,   
	Decor,          
	Toys,           
	Textile,        
	Appliances,     
	Lighting,       
	Music,          
	Sport,          
}
