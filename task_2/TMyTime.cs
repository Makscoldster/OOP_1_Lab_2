using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2
{


    public class TMyTime : TTimeBase
    {
        public int Hour { get; private set; }
        public int Minute { get; private set; }
        public int Second { get; private set; }

        public TMyTime(int hour, int min, int sec)
        {
            Hour = hour;
            Minute = min;
            Second = sec;
            Normalize();
        }
        public TMyTime()
        {
            Hour = 0;
            Minute = 0;
            Second = 0;
        }
        public TMyTime(TMyTime t)
        {
            Hour = t.Hour;
            Minute = t.Minute;
            Second = t.Second;
        }
        public static TMyTime ReadFromUser()
        {
            Console.Write("Введіть години: ");
            int h = int.Parse(Console.ReadLine());
            Console.Write("Введіть хвилини: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Введіть секунди: ");
            int s = int.Parse(Console.ReadLine());
            return new TMyTime(h, m, s);
        }
        public void Normalize()
        {
            int totalSeconds = ToSeconds();
            int secPerDay = 24 * 3600;
            totalSeconds = ((totalSeconds % secPerDay) + secPerDay) % secPerDay;

            Hour = totalSeconds / 3600;
            Minute = (totalSeconds / 60) % 60;
            Second = totalSeconds % 60;
        }
        public int ToSeconds() => Hour * 3600 + Minute * 60 + Second;
        public static TMyTime TimeSinceMidnight(int t)
        {
            int secPerDay = 60 * 60 * 24;
            t %= secPerDay;
            if (t < 0)
                t += secPerDay;

            int h = t / 3600;
            int m = (t / 60) % 60;
            int s = t % 60;

            return new TMyTime(h, m, s);
        }
        public static TMyTime FromSeconds(int sec)
        {
            int secPerDay = 86400; //60 * 60 * 24
            sec = ((sec % secPerDay) + secPerDay) % secPerDay;

            int h = sec / 3600;
            int m = (sec / 60) % 60;
            int s = sec % 60;
            return new TMyTime(h, m, s);
        }
        public TMyTime AddSeconds(int s)
        {
            return TimeSinceMidnight(ToSeconds() + s);
        }
        public TMyTime AddOneSecond() => AddSeconds(1);
        public TMyTime AddOneMinute() => AddSeconds(60);
        public TMyTime AddOneHour() => AddSeconds(3600);

        public static int Difference(TMyTime t1, TMyTime t2)
        {
            return t1.ToSeconds() - t2.ToSeconds();
        }

        public override string ToString()
        {
            return $"{Hour}:{Minute:D2}:{Second:D2}";
        }

        public override string Describe()
        {
            return $"Поточний час: {ToString()}";
        }

        public static TMyTime Current()
        {
            var now = DateTime.Now;
            return new TMyTime(now.Hour, now.Minute, now.Second);
        }

        public static int TimeSinceMidnight(TMyTime t)
        {
            return t.ToSeconds();
        }

        



        
    }
}
