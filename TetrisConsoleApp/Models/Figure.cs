using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TetrisConsoleApp.Models
{
    internal class Figure
    {
        public int[,] Shape { get; private set; } // 4x4 матрица
        public int X { get; private set; }
        public int Y { get; private set; }
        public TetrominoType Type { get; private set; }

        private static Random _random = new Random();

        private Figure(int[,] shape, TetrominoType type, int startX)
        {
            Shape = shape;
            Type = type;
            X = startX;
            Y = 0;
        }

        // ========================
        // Генерация фигуры
        // ========================
        public static Figure Generate(int fieldWidth)
        {
            TetrominoType type = (TetrominoType)_random.Next(0, 7);

            int[,] shape = type switch
            {
                TetrominoType.I => new int[4, 4]
                {
                {0,0,0,0},
                {1,1,1,1},
                {0,0,0,0},
                {0,0,0,0}
                },

                TetrominoType.O => new int[4, 4]
                {
                {0,1,1,0},
                {0,1,1,0},
                {0,0,0,0},
                {0,0,0,0}
                },

                TetrominoType.T => new int[4, 4]
                {
                {0,1,0,0},
                {1,1,1,0},
                {0,0,0,0},
                {0,0,0,0}
                },

                TetrominoType.S => new int[4, 4]
                {
                {0,1,1,0},
                {1,1,0,0},
                {0,0,0,0},
                {0,0,0,0}
                },

                TetrominoType.Z => new int[4, 4]
                {
                {1,1,0,0},
                {0,1,1,0},
                {0,0,0,0},
                {0,0,0,0}
                },

                TetrominoType.J => new int[4, 4]
                {
                {1,0,0,0},
                {1,1,1,0},
                {0,0,0,0},
                {0,0,0,0}
                },

                TetrominoType.L => new int[4, 4]
                {
                {0,0,1,0},
                {1,1,1,0},
                {0,0,0,0},
                {0,0,0,0}
                },

                _ => throw new Exception("Unknown figure")
            };

            int startX = fieldWidth / 2 - 2;
            return new Figure(shape, type, startX);
        }

        // ========================
        // Движение
        // ========================
        public void MoveLeft() => X--;
        public void MoveRight() => X++;
        public void MoveDown() => Y++;

        // ========================
        // Поворот (90° по часовой)
        // ========================
        public void Rotate()
        {
            int size = Shape.GetLength(0);
            int[,] rotated = new int[size, size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    rotated[x, size - 1 - y] = Shape[y, x];
                }
            }

            Shape = rotated;
        }
    }

}
