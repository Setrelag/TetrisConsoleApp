using TetrisConsoleApp.Models;
using TetrisConsoleApp.Services;

/*Console.WriteLine("Hello, World!");
int width = 10;
int height = 20;

var newMatrix = new MatrixService(width, height);

int[,] field = new int[height, width];

// Для теста — заполним несколько клеток
field[0, 0] = 1;
field[1, 1] = 1;
field[2, 2] = 1;
field[3, 3] = 1;

newMatrix.DrawMatrix(field);*/

Main();

static void Main()
{
    Console.CursorVisible = false;

    GameField field = new GameField(10, 20);
    Figure current = Figure.Generate(field.Width);

    if (field.IsGameOver(current))
    {
        ShowGameOver();
        return;
    }

    int fallDelay = 400;
    DateTime lastFall = DateTime.Now;
    bool gameOver = false;

    while (!gameOver)
    {
        HandleInput(field, current);

        if ((DateTime.Now - lastFall).TotalMilliseconds >= fallDelay)
        {
            if (field.CanMove(current, 0, 1))
            {
                current.MoveDown();
            }
            else
            {
                field.PlaceFigure(current);
                current = Figure.Generate(field.Width);

                if (field.IsGameOver(current))
                {
                    gameOver = true;
                    continue;
                }
            }

            lastFall = DateTime.Now;
        }

        GameField.Draw(field, current);
        Thread.Sleep(20);
    }

    ShowGameOver();
}

//Метод для обработки ввода пользователя
static void HandleInput(GameField field, Figure figure)
{
    if (!Console.KeyAvailable)
        return;

    ConsoleKey key = Console.ReadKey(true).Key;

    switch (key)
    {
        case ConsoleKey.LeftArrow:
            if (field.CanMove(figure, -1, 0))
                figure.MoveLeft();
            break;

        case ConsoleKey.RightArrow:
            if (field.CanMove(figure, 1, 0))
                figure.MoveRight();
            break;

        case ConsoleKey.DownArrow:
            if (field.CanMove(figure, 0, 1))
                figure.MoveDown();
            break;

        case ConsoleKey.UpArrow:
            if (field.CanRotate(figure))
                figure.Rotate();
            break;
    }
}

static void ShowGameOver()
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine();

    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine("        GAME OVER");
    Console.WriteLine();
    Console.WriteLine("Нажмите любую клавишу...");
    Console.ReadKey(true);
}



