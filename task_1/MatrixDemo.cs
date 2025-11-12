using System;

namespace task_1
{
    public static class MatrixDemo
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Демонстрація класу MyMatrix ===\n");

            // 1️⃣ Створення матриць різними способами
            Console.WriteLine("1. Створення матриць:");

            double[,] arr = { { 1, 2 }, { 3, 4 } };
            MyMatrix A = new MyMatrix(arr);
            Console.WriteLine("A (з double[,]):\n" + A);

            double[][] jagged = {
                new double[] { 5, 6 },
                new double[] { 7, 8 }
            };
            MyMatrix B = new MyMatrix(jagged);
            Console.WriteLine("B (з зубчастого масиву):\n" + B);

            string[] rows = { "1 0", "0 1" };
            MyMatrix C = new MyMatrix(rows);
            Console.WriteLine("C (з масиву рядків):\n" + C);

            string input = "9 8 7\n6 5 4\n3 2 1";
            MyMatrix D = new MyMatrix(input);
            Console.WriteLine("D (з рядка):\n" + D);

            MyMatrix copyA = new MyMatrix(A);
            Console.WriteLine("Копія A:\n" + copyA);

            // 2️⃣ Властивості та доступ до елементів
            Console.WriteLine("2. Властивості та елементи:");
            Console.WriteLine($"A має розміри {A.Height}x{A.Width}");
            Console.WriteLine($"Елемент A[1,0] = {A[1, 0]}");
            A[1, 0] = 10;
            Console.WriteLine("Після зміни A[1,0] = 10:\n" + A);

            // 3️⃣ Додавання матриць
            Console.WriteLine("3. Додавання матриць:");
            MyMatrix sum = A + B;
            Console.WriteLine("A + B = \n" + sum);

            // 4️⃣ Множення матриць
            Console.WriteLine("4. Множення матриць:");
            MyMatrix product = A * B;
            Console.WriteLine("A * B = \n" + product);

            // 5️⃣ Транспонування
            Console.WriteLine("5. Транспонування:");
            MyMatrix transposed = D.GetTransponedCopy();
            Console.WriteLine("D (оригінал):\n" + D);
            Console.WriteLine("D транспонована копія:\n" + transposed);

            D.TransponeMe();
            Console.WriteLine("D після TransponeMe():\n" + D);

            // 6️⃣ Обчислення детермінанта
            Console.WriteLine("6. Детермінант:");
            double detA = A.CalcDeterminant();
            Console.WriteLine($"det(A) = {detA}");

            // 7️⃣ Перевірка кешування (той самий результат без повторних обчислень)
            double detA2 = A.CalcDeterminant();
            Console.WriteLine($"Повторний виклик det(A) = {detA2} (взято з кешу)");

            // 8️⃣ Ввід користувача (опціонально)
            Console.WriteLine("\n8. Ввід користувача (натисни Enter, щоб пропустити):");
            Console.Write("Хочеш ввести свою матрицю? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                MyMatrix userMatrix = MyMatrix.FromConsole();
                Console.WriteLine("Ваша матриця:\n" + userMatrix);
                if (userMatrix.Height == userMatrix.Width)
                {
                    Console.WriteLine($"Детермінант = {userMatrix.CalcDeterminant()}");
                }
                else
                {
                    Console.WriteLine("Матриця не квадратна, детермінант не обчислюється.");
                }
            }

            Console.WriteLine("\n=== Кінець демонстрації ===");
        }
    }
}
