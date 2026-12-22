using Godot;

public partial class RoomCollision : StaticBody2D
{
	private const float ScaleFactor = 1.3f;

	public void ConfigureRoom(int roomIndex, Vector2 roomCenter)
	{
		Position = roomCenter;

		CollisionLayer = 1;
		CollisionMask = 1;

		// Удаляем столкновения предыдущей комнаты.
		foreach (Node child in GetChildren())
		{
			if (child is CollisionShape2D)
			{
				RemoveChild(child);
				child.QueueFree();
			}
		}

		switch (roomIndex)
		{
			case 0:
				Room1();
				break;

			case 1:
				Room2();
				break;

			case 2:
				Room3();
				break;

			case 3:
				Room4();
				break;

			case 4:
				Room5();
				break;

			case 5:
				Room6();
				break;
		}
	}

	// Координаты прямоугольников задаются
	// относительно исходного изображения.
	private void AddRect(
		string name,
		float x,
		float y,
		float width,
		float height,
		float roomWidth,
		float roomHeight)
	{
		CollisionShape2D collision = new CollisionShape2D();
		collision.Name = name;

		RectangleShape2D rectangle = new RectangleShape2D();

		rectangle.Size = new Vector2(
			width * ScaleFactor,
			height * ScaleFactor
		);

		collision.Shape = rectangle;

		collision.Position = new Vector2(
			(x + width / 2.0f - roomWidth / 2.0f) * ScaleFactor,
			(y + height / 2.0f - roomHeight / 2.0f) * ScaleFactor
		);

		AddChild(collision);
	}

	private void Room1()
	{
		float w = 400;
		float h = 406;

		// Верхняя стена.
		AddRect("TopLeft", 10, 15, 145, 40, w, h);
		AddRect("TopRight", 225, 15, 165, 40, w, h);

		// Боковые стены.
		AddRect("LeftWall", 10, 35, 35, 335, w, h);
		AddRect("RightWall", 355, 35, 35, 335, w, h);

		// Нижняя стена с проходом по центру.
		AddRect("BottomLeft", 10, 340, 145, 55, w, h);
		AddRect("BottomRight", 245, 340, 145, 55, w, h);

		// Центральные препятствия.
		AddRect("Altar", 160, 135, 80, 55, w, h);

		AddRect("LeftPillar", 80, 165, 40, 85, w, h);
		AddRect("RightPillar", 280, 165, 40, 85, w, h);
	}

	private void Room2()
	{
		float w = 588;
		float h = 470;

		// Верхняя стена с проходом по центру.
		AddRect("TopLeft", 10, 5, 245, 40, w, h);
		AddRect("TopRight", 335, 5, 243, 40, w, h);

		// Левая и правая стены.
		AddRect("LeftWall", 10, 30, 35, 390, w, h);
		AddRect("RightWall", 543, 30, 35, 390, w, h);

		// Нижняя стена с проходом по центру.
		AddRect("BottomLeft", 10, 415, 260, 50, w, h);
		AddRect("BottomRight", 330, 415, 248, 50, w, h);

		// Верхний постамент.
		AddRect("UpperPillar", 200, 60, 42, 55, w, h);

		// Левые колонны.
		AddRect("LeftPillar1", 100, 125, 42, 48, w, h);
		AddRect("LeftPillar2", 100, 180, 42, 80, w, h);

		// Центральная колонна.
		AddRect("CenterPillar", 255, 235, 42, 48, w, h);

		// Правая группа препятствий.
		AddRect("RightUpper", 405, 95, 75, 85, w, h);
		AddRect("RightLower", 445, 180, 40, 75, w, h);

		// Большой правый постамент.
		AddRect("RightAltar", 420, 290, 105, 65, w, h);
	}

	private void Room3()
	{
		float w = 482;
		float h = 406;

		// Верхняя стена.
		AddRect("TopLeft", 5, 10, 195, 40, w, h);
		AddRect("TopRight", 280, 10, 195, 40, w, h);

		// Боковые стены.
		AddRect("LeftWall", 5, 30, 35, 330, w, h);
		AddRect("RightWall", 442, 30, 35, 330, w, h);

		// Нижняя стена с проходом.
		AddRect("BottomLeft", 5, 355, 200, 45, w, h);
		AddRect("BottomRight", 270, 355, 207, 45, w, h);

		// Каменные блоки.
		AddRect("UpperPillar", 165, 115, 40, 48, w, h);
		AddRect("LowerPillar", 165, 270, 40, 48, w, h);

		// Сундук.
		AddRect("TreasureChest", 390, 60, 45, 45, w, h);
	}

	private void Room4()
	{
		float w = 446;
		float h = 468;

		// Верхняя стена с проходом.
		AddRect("TopLeft", 10, 10, 165, 45, w, h);
		AddRect("TopRight", 270, 10, 165, 45, w, h);

		// Боковые стены.
		AddRect("LeftWall", 10, 35, 35, 380, w, h);
		AddRect("RightWall", 400, 35, 35, 380, w, h);

		// Нижняя стена с проходом.
		AddRect("BottomLeft", 10, 420, 165, 45, w, h);
		AddRect("BottomRight", 270, 420, 165, 45, w, h);

		// Большие постаменты.
		AddRect("LeftAltar", 70, 170, 80, 75, w, h);
		AddRect("RightAltar", 280, 170, 80, 75, w, h);

		// Маленькие колонны.
		AddRect("LeftPillar", 130, 300, 40, 55, w, h);
		AddRect("RightPillar", 280, 300, 40, 55, w, h);
	}

	private void Room5()
	{
		float w = 584;
		float h = 470;

		// Верхняя стена с входом.
		AddRect("TopLeft", 10, 10, 250, 40, w, h);
		AddRect("TopRight", 330, 10, 245, 40, w, h);

		// Левая стена.
		AddRect("LeftWall", 10, 35, 35, 385, w, h);

		// Правая стена разделена на две части:
		// между ними проход для перехода в шестую комнату.
		AddRect("RightWallTop", 539, 35, 35, 155, w, h);
		AddRect("RightWallBottom", 539, 280, 35, 140, w, h);

		// Нижняя стена.
		AddRect("BottomLeft", 10, 420, 245, 45, w, h);
		AddRect("BottomRight", 330, 420, 244, 45, w, h);

		// Центральные каменные колонны.
		AddRect("UpperLeftPillar", 195, 145, 40, 50, w, h);
		AddRect("UpperRightPillar", 330, 145, 40, 50, w, h);

		AddRect("LowerLeftPillar", 195, 305, 40, 50, w, h);
		AddRect("LowerRightPillar", 330, 305, 40, 50, w, h);
	}

	private void Room6()
	{
		float w = 398;
		float h = 432;

		// Верхняя стена.
		AddRect("TopLeft", 5, 5, 145, 45, w, h);
		AddRect("TopRight", 250, 5, 143, 45, w, h);

		// Левая стена разделена на две части:
		// между ними проход из пятой комнаты.
		AddRect("LeftWallTop", 5, 30, 35, 140, w, h);
		AddRect("LeftWallBottom", 5, 260, 35, 135, w, h);

		// Правая стена.
		AddRect("RightWall", 358, 30, 35, 365, w, h);

		// Нижняя стена.
		AddRect("BottomLeft", 5, 385, 145, 45, w, h);
		AddRect("BottomRight", 250, 385, 143, 45, w, h);

		// Левые постаменты.
		AddRect("LeftUpper", 40, 130, 45, 80, w, h);
		AddRect("LeftLower", 40, 245, 45, 85, w, h);

		// Правые постаменты.
		AddRect("RightUpper", 310, 130, 45, 80, w, h);
		AddRect("RightLower", 310, 245, 45, 85, w, h);
	}
}
