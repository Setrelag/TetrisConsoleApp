using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TetrisConsoleApp.Models
{
    internal class GameField
    {
        public int Width { get; }
        public int Height { get; }
        public int[,] Matrix { get; }

        public GameField(int width, int height)
        {
            Width = width;
            Height = height;
            Matrix = new int[height, width];
        }

        public bool IsGameOver(Figure figure)
        {
            return !CanMove(figure, 0, 0);
        }

        // ========================
        // Проверка движения
        // ========================
        public bool CanMove(Figure figure, int offsetX, int offsetY)
        {
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (figure.Shape[y, x] == 0)
                        continue;

                    int newX = figure.X + x + offsetX;
                    int newY = figure.Y + y + offsetY;

                    if (newX < 0 || newX >= Width ||
                        newY < 0 || newY >= Height)
                        return false;

                    if (Matrix[newY, newX] == 1)
                        return false;
                }
            }

            return true;
        }

        // ========================
        // Проверка поворота
        // ========================
        public bool CanRotate(Figure figure)
        {
            int[,] rotated = RotateMatrix(figure.Shape);

            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (rotated[y, x] == 0)
                        continue;

                    int newX = figure.X + x;
                    int newY = figure.Y + y;

                    if (newX < 0 || newX >= Width ||
                        newY < 0 || newY >= Height)
                        return false;

                    if (Matrix[newY, newX] == 1)
                        return false;
                }
            }

            return true;
        }

        // ========================
        // Фиксация фигуры
        // ========================
        public void PlaceFigure(Figure figure)
        {
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (figure.Shape[y, x] == 1)
                    {
                        int fieldX = figure.X + x;
                        int fieldY = figure.Y + y;
                        Matrix[fieldY, fieldX] = 1;
                    }
                }
            }
        }

        private int[,] RotateMatrix(int[,] matrix)
        {
            int size = matrix.GetLength(0);
            int[,] result = new int[size, size];

            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    result[x, size - 1 - y] = matrix[y, x];

            return result;
        }

        public static void Draw(GameField field, Figure figure)
        {
            Console.Clear();

            Console.Write("+");
            for (int x = 0; x < field.Width; x++)
                Console.Write("-");
            Console.WriteLine("+");

            for (int y = 0; y < field.Height; y++)
            {
                Console.Write("|");

                for (int x = 0; x < field.Width; x++)
                {
                    bool figureHere = false;

                    for (int fy = 0; fy < 4; fy++)
                    {
                        for (int fx = 0; fx < 4; fx++)
                        {
                            if (figure.Shape[fy, fx] == 1 &&
                                figure.X + fx == x &&
                                figure.Y + fy == y)
                            {
                                figureHere = true;
                            }
                        }
                    }

                    if (figureHere)
                        Console.Write("█");
                    else
                        Console.Write(field.Matrix[y, x] == 1 ? "█" : " ");
                }

                Console.WriteLine("|");
            }

            Console.Write("+");
            for (int x = 0; x < field.Width; x++)
                Console.Write("-");
            Console.WriteLine("+");
        }

    }

}
