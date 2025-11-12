using task_2;

class SchoolTime : TMyTime
{
    public SchoolTime(int h, int m, int s) : base(h, m, s) { }

    public string WhatLesson()
    {
        int timeInMinutes = Hour * 60 + Minute;

        if (timeInMinutes < 8 * 60) return "Пари ще не почалися";
        if (timeInMinutes < 9 * 60 + 20) return "1-а пара";
        if (timeInMinutes < 9 * 60 + 40) return "Перерва між 1-ю та 2-ю парами";
        if (timeInMinutes < 11 * 60) return "2-а пара";
        if (timeInMinutes < 11 * 60 + 20) return "Перерва між 2-ю та 3-ю парами";
        if (timeInMinutes < 12 * 60 + 40) return "3-я пара";
        if (timeInMinutes < 13 * 60) return "Перерва між 3-ю та 4-ю парами";
        if (timeInMinutes < 14 * 60 + 20) return "4-а пара";
        if (timeInMinutes < 14 * 60 + 40) return "Перерва між 4-ю та 5-ю парами";
        if (timeInMinutes < 16 * 60) return "5-а пара";
        if (timeInMinutes < 16 * 60 + 10) return "Перерва між 5-ю та 6-ю парами";
        if (timeInMinutes < 17 * 60 + 30) return "6-а пара";
        return "Пари вже скінчилися";
    }

    // Поліморфізм — перевизначення Describe()
    public override string Describe()
    {
        return $"Зараз {ToString()}, {WhatLesson()}";
    }
}
