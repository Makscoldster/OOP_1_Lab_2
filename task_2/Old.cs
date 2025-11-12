namespace task_2
{

class Old
    {
        // MyTime це кортеж (int hour, int min, int sec)
        static (int hour, int min, int sec) Normalize((int hour, int min, int sec) t)
        {
            int totalSeconds = t.hour * 3600 + t.min * 60 + t.sec;
            int secPerDay = 86400; //60 * 60 * 24
            totalSeconds = ((totalSeconds % secPerDay) + secPerDay) % secPerDay;
            int hour = totalSeconds / 3600;
            int min = (totalSeconds / 60) % 60;
            int sec = totalSeconds % 60;
            return (hour, min, sec);
        }

        static string MyTimeToString((int hour, int min, int sec) t)
        {
            return $"{t.hour}:{t.min:D2}:{t.sec:D2}";
        }

        static int ToSecSinceMidnight((int hour, int min, int sec) t)
        {
            return t.hour * 3600 + t.min * 60 + t.sec;
        }

        static (int hour, int min, int sec) FromSecSinceMidnight(int t)
        {
            int secPerDay = 86400;
            t = ((t % secPerDay) + secPerDay) % secPerDay;
            int h = t / 3600;
            int m = (t / 60) % 60;
            int s = t % 60;
            return (h, m, s);
        }

        static (int hour, int min, int sec) AddOneSecond((int hour, int min, int sec) t)
        {
            return AddSeconds(t, 1);
        }

        static (int hour, int min, int sec) AddOneMinute((int hour, int min, int sec) t)
        {
            return AddSeconds(t, 60);
        }

        static (int hour, int min, int sec) AddOneHour((int hour, int min, int sec) t)
        {
            return AddSeconds(t, 3600);
        }

        static (int hour, int min, int sec) AddSeconds((int hour, int min, int sec) t, int s)
        {
            int totalSeconds = ToSecSinceMidnight(t) + s;
            return FromSecSinceMidnight(totalSeconds);
        }

        static int Difference((int hour, int min, int sec) t1, (int hour, int min, int sec) t2)
        {
            return ToSecSinceMidnight(t1) - ToSecSinceMidnight(t2);
        }

        static string WhatLesson((int hour, int min, int sec) t)
        {
            var timeInMinutes = t.hour * 60 + t.min;

            if (timeInMinutes < 8 * 60) return "пари ще не почалися";
            if (timeInMinutes < 9 * 60 + 20) return "1-а пара";
            if (timeInMinutes < 9 * 60 + 40) return "перерва між 1-ю та 2-ю парами";
            if (timeInMinutes < 11 * 60) return "2-а пара";
            if (timeInMinutes < 11 * 60 + 20) return "перерва між 2-ю та 3-ю парами";
            if (timeInMinutes < 12 * 60 + 40) return "3-я пара";
            if (timeInMinutes < 13 * 60) return "перерва між 3-ю та 4-ю парами";
            if (timeInMinutes < 14 * 60 + 20) return "4-а пара";
            if (timeInMinutes < 14 * 60 + 40) return "перерва між 4-ю та 5-ю парами";
            if (timeInMinutes < 16 * 60) return "5-а пара";
            if (timeInMinutes < 16 * 60 + 10) return "перерва між 5-ю та 6-ю парами";
            if (timeInMinutes < 17 * 60 + 30) return "6-а пара";
            return "пари вже скінчилися";
        }




        static (int hour, int min, int sec) ReadTimeFromUser()
        {
            Console.Write("Введіть години: ");
            int hour = int.Parse(Console.ReadLine());
            Console.Write("Введіть хвилини: ");
            int min = int.Parse(Console.ReadLine());
            Console.Write("Введіть секунди: ");
            int sec = int.Parse(Console.ReadLine());
            return (hour, min, sec);
        }

        static (int hour, int min, int sec) GetCurrentTime()
        {
            var now = DateTime.Now;
            return (now.Hour, now.Minute, now.Second);
        }

        //static void Main(string[] args)
        //{
        //    Console.OutputEncoding = System.Text.Encoding.Unicode;

        //    (int hour, int min, int sec) time = (0, 0, 0);
        //    while (true)
        //    {
        //        Console.WriteLine("\n=== Меню ===");
        //        Console.WriteLine("1. Ввести час вручну");
        //        Console.WriteLine("2. Взяти поточний час");
        //        Console.WriteLine("3. Вивести час у форматі H:mm:ss");
        //        Console.WriteLine("4. Нормалізувати час");
        //        Console.WriteLine("5. Перевести час у кількість секунд від півночі");
        //        Console.WriteLine("6. Створити час із кількості секунд від півночі");
        //        Console.WriteLine("7. Додати одну секунду");
        //        Console.WriteLine("8. Додати одну хвилину");
        //        Console.WriteLine("9. Додати одну годину");
        //        Console.WriteLine("10. Додати довільну кількість секунд");
        //        Console.WriteLine("11. Обчислити різницю між двома часами");
        //        Console.WriteLine("12. Дізнатись яка зараз пара");
        //        Console.WriteLine("0. Вихід");

        //        Console.Write("Ваш вибір: ");
        //        string choice = Console.ReadLine();

        //        switch (choice)
        //        {
        //            case "1":
        //                time = ReadTimeFromUser();
        //                break;

        //            case "2":
        //                time = GetCurrentTime();
        //                Console.WriteLine($"Час встановлено: {MyTimeToString(time)}");
        //                break;

        //            case "3":
        //                Console.WriteLine($"Час: {MyTimeToString(time)}");
        //                break;

        //            case "4":
        //                time = Normalize(time);
        //                Console.WriteLine($"Нормалізований час: {MyTimeToString(time)}");
        //                break;

        //            case "5":
        //                Console.WriteLine($"Секунд від півночі: {ToSecSinceMidnight(time)}");
        //                break;

        //            case "6":
        //                Console.Write("Введіть кількість секунд: ");
        //                int seconds = int.Parse(Console.ReadLine());
        //                time = FromSecSinceMidnight(seconds);
        //                Console.WriteLine($"Час: {MyTimeToString(time)}");
        //                break;

        //            case "7":
        //                time = AddOneSecond(time);
        //                Console.WriteLine($"Час після +1 секунди: {MyTimeToString(time)}");
        //                break;

        //            case "8":
        //                time = AddOneMinute(time);
        //                Console.WriteLine($"Час після +1 хвилини: {MyTimeToString(time)}");
        //                break;

        //            case "9":
        //                time = AddOneHour(time);
        //                Console.WriteLine($"Час після +1 години: {MyTimeToString(time)}");
        //                break;

        //            case "10":
        //                Console.Write("Введіть кількість секунд для додавання: ");
        //                int s = int.Parse(Console.ReadLine());
        //                time = AddSeconds(time, s);
        //                Console.WriteLine($"Час після додавання секунд: {MyTimeToString(time)}");
        //                break;

        //            case "11":
        //                Console.WriteLine("Введіть другий час для обчислення різниці:");
        //                var anotherTime = ReadTimeFromUser();
        //                int diff = Difference(time, anotherTime);
        //                Console.WriteLine($"Різниця в секундах: {diff}");
        //                break;

        //            case "12":
        //                Console.WriteLine($"Стан пари: {WhatLesson(time)}");
        //                break;

        //            case "0":
        //                Console.WriteLine("Вихід з програми...");
        //                return;

        //            default:
        //                Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
        //                break;
        //        }
        //    }
        //}
    }
}
