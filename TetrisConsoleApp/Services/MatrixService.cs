using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TetrisConsoleApp.Services
{
    /// <summary>
    /// Класс для работы с матрицей игрового поля
    /// </summary>
    internal class MatrixService
    {
        private int Width { get; }
        private int Height { get; }
        public MatrixService(int width, int height) {
            
            Width = width;
            Height = height;

        }
        /// <summary>
        /// Класс для отрисовки матрицы в консоли, получает на вход матрицу для отрисовки
        /// </summary>
        /// <param name="matrix">Матрица</param>
        public void DrawMatrix(int[,] matrix)
        {
           

            Console.Clear();

            // Верхняя рамка
            Console.Write("+");
            for (int x = 0; x < this.Width; x++)
                Console.Write("-");
            Console.WriteLine("+");

            for (int y = 0; y < this.Height; y++)
            {
                Console.Write("|");

                for (int x = 0; x < this.Width; x++)
                {
                    Console.Write(matrix[y, x] == 0 ? " " : "█");
                }

                Console.WriteLine("|");
            }

            // Нижняя рамка
            Console.Write("+");
            for (int x = 0; x < this.Width; x++)
                Console.Write("-");
            Console.WriteLine("+");
        }

    }




}
