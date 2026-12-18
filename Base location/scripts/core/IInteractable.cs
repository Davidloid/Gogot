using Godot;

/// <summary>
/// Контракт для всего, с чем можно взаимодействовать (дверь, предмет, магазин).
/// Игроку не важно, ЧТО это: он просто зовёт Interact().
/// </summary>
public interface IInteractable
{
	/// <summary>Подсказка над головой игрока: "Войти", "Подобрать: Яблоко". Пустая строка = подсказки нет.</summary>
	string GetPromptText();

	/// <summary>Вызывается, когда игрок нажал кнопку действия рядом с объектом.</summary>
	/// <param name="actor">Кто взаимодействует (обычно Player).</param>
	void Interact(Node actor);
}
