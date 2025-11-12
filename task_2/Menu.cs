using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2
{
     class Menu
    {
        public static void Pause()
        {
            Console.WriteLine("Нажміть Enter для продовження...");
            Console.ReadKey();
        }
        public static void Demo()
        {
            Console.WriteLine("--- Демонстрація TMyTime ---");

            // 1. Тести конструкторів та ToString()
            TMyTime t1 = new TMyTime(23, 59, 59);
            Console.WriteLine($"Перша змінна (t1): {t1}");

            TMyTime t2 = new TMyTime(123, 59, 59); // Тест нормалізації
            Console.WriteLine($"Друга змінна (t2) (123, 59, 59) -> Нормалізовано: {t2}");

            // 2. Тест Current()
            TMyTime tCurrent = TMyTime.Current();
            Console.WriteLine($"\nПоточний час (tCurrent): {tCurrent}");

            // 3. Тест ReadFromUser()
            Console.WriteLine("\nВведіть третю змінну (t3):");
            TMyTime t3 = TMyTime.ReadFromUser();
            Console.WriteLine($"Третя змінна (t3): {t3}");
            Pause();

            // 4. Тест операцій додавання
            Console.WriteLine("\n--- Операції додавання для  t3) ---");
            Console.WriteLine($"t3 = {t3}");
            t3 = t3.AddOneSecond();
            Console.WriteLine($"t3 + 1 секунда: {t3}");
            t3 = t3.AddOneMinute();
            Console.WriteLine($"t3 + 1 хвилина: {t3}");
            t3 = t3.AddOneHour();
            Console.WriteLine($"t3 + 1 година:   {t3}");
            t3 = t3.AddSeconds(10000);
            Console.WriteLine($"t3 + 10000 секунд: {t3}");
            Pause();

            // 5. Тест ToSeconds() та Difference()
            Console.WriteLine("\n--- Різниця та секунди ---");
            Console.WriteLine($"t2 в секундах: {t2.ToSeconds()}");
            Console.WriteLine($"t3 в секундах: {t3.ToSeconds()}");
            Console.WriteLine($"Різниця (t3 - t2) в секундах: {TMyTime.Difference(t3, t2)}");
            Console.WriteLine($"Різниця (t2 - t3) в секундах: {TMyTime.Difference(t2, t3)}");
            Pause();
/*
            // 6. Тест FromSeconds() / TimeSinceMidnight(int)
            int testSeconds = 90061; // 25 годин, 1 хвилина, 1 секунда
            TMyTime tFromSec = TMyTime.FromSeconds(testSeconds);
            // Або TMyTime tFromSec = TMyTime.TimeSinceMidnight(testSeconds);
            Console.WriteLine($"\nЧас із {testSeconds} секунд {tFromSec}");
            Pause();
*/
            // 7. Тест конструктора копіювання
            TMyTime tCopy = new TMyTime(t3);
            Console.WriteLine($"\nКопія t3 (tCopy): {tCopy}");
            tCopy = tCopy.AddOneSecond(); // Модифікуємо копію
            Console.WriteLine($"Модифікована копія: {tCopy}");
            Console.WriteLine($"Оригінал t3 (незмінний): {t3}");
            Pause();

            Console.WriteLine("\n\n--- Демонстрація SchoolTime та Поліморфізму ---");

            // 8. Створення SchoolTime
            SchoolTime sTime1 = new SchoolTime(10, 30, 0);
            SchoolTime sTime2 = new SchoolTime(11, 10, 0);
            SchoolTime sTime3 = new SchoolTime(16, 10, 0);
            Pause();
            // 9. Використання поліморфізму
            Console.WriteLine("\n--- Виклик Describe() через посилання на базовий клас ---");
            TTimeBase baseTime1 = sTime1;
            TTimeBase baseTime2 = sTime2;
            TTimeBase baseTime3 = sTime3;
            TTimeBase baseTime4 = t1; // Об'єкт базового класу
            TTimeBase baseTime5= t3; // Об'єкт базового класу

            Console.WriteLine($"Describe sTime1: {baseTime1.Describe()}");
            Console.WriteLine($"Describe sTime2: {baseTime2.Describe()}");
            Console.WriteLine($"Describe sTime3: {baseTime3.Describe()}");
            Console.WriteLine($"Describe t1:     {baseTime4.Describe()}");
            Console.WriteLine($"Describe t3:     {baseTime5.Describe()}");
            Pause();
        }
    }
}
