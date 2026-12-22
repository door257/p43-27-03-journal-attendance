class Program
{
    // 1) Процент посещений: сколько '+' среди отметок '+' и 'н', целое число, дробная часть отбрасывается.
    //    Отметки 'у' (уважительная причина) не считаются совсем. Если '+' и 'н' нет — 100.
    // Пример: "++у+н" → 3 из 4 → 75
    static int Percent(string marks)
    {
        int present = 0;
        int total = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] == '+')
            {
                present++;
                total++;
            }
            else if (marks[i] == 'н')
            {
                total++;
            }
        }

        if (total == 0)
            return 100;

        return (present * 100) / total;
    }

    // 2) Самая длинная серия пропусков: сколько 'н' подряд. Любая другая отметка серию прерывает.
    // Пример: "+нн+ннн+" → 3
    static int LongestAbsence(string marks)
    {
        int current = 0;
        int max = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] == 'н')
            {
                current++;
                if (current > max)
                    max = current;
            }
            else
            {
                current = 0;
            }
        }

        return max;
    }

    // 3) Имена студентов, у которых Percent меньше minPercent, в новом массиве, в порядке списка.
    //    Размер массива сначала посчитайте (как в Задании 8 про высокий балл на РО 4.2).
    static string[] AtRisk(Attendance[] list, int minPercent)
    {
        int count = 0;
        for (int i = 0; i < list.Length; i++)
        {
            if (Percent(list[i].Marks) < minPercent)
                count++;
        }

        string[] result = new string[count];
        int index = 0;
        for (int i = 0; i < list.Length; i++)
        {
            if (Percent(list[i].Marks) < minPercent)
            {
                result[index] = list[i].Name;
                index++;
            }
        }

        return result;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Check("Percent(\"++++\")", Percent("++++"), 100);
        Check("Percent(\"+н+н\")", Percent("+н+н"), 50);
        Check("Percent(\"++у+н\")", Percent("++у+н"), 75);
        Check("Percent(\"+++нн+\")", Percent("+++нн+"), 66);
        Check("Percent(\"ууу\")", Percent("ууу"), 100);
        Check("Percent(\"\")", Percent(""), 100);

        Check("LongestAbsence(\"+нн+ннн+\")", LongestAbsence("+нн+ннн+"), 3);
        Check("LongestAbsence(\"++++\")", LongestAbsence("++++"), 0);
        Check("LongestAbsence(\"нннн\")", LongestAbsence("нннн"), 4);
        Check("LongestAbsence(\"ннуннн\")", LongestAbsence("ннуннн"), 3);
        Check("LongestAbsence(\"\")", LongestAbsence(""), 0);

        Attendance[] small =
        {
            new Attendance("А", "+н"),
            new Attendance("Б", "++"),
            new Attendance("В", "нн+"),
        };
        Check("AtRisk(А 50%, Б 100%, В 33%; меньше 60)", string.Join(", ", AtRisk(small, 60)), "А, В");
        Check("AtRisk(группа, меньше 50)", string.Join(", ", AtRisk(OurGroup.Journal, 50)), "");
        Check("AtRisk(группа, меньше 75)", string.Join(", ", AtRisk(OurGroup.Journal, 75)),
            "Сәрсенбаев Ерлан Қайратұлы, Щербаков Фёдор Павлович, Әлиев Мұрат Серікұлы, Тоқтарова Гүлназ Ғаниқызы");

        Console.WriteLine();
        Console.WriteLine($"Посещаемость группы {OurGroup.Name}:");
        foreach (Attendance a in OurGroup.Journal)
            Console.WriteLine($"{a.Name}: {Percent(a.Marks)}%, самая длинная серия пропусков {LongestAbsence(a.Marks)}");
        Console.WriteLine($"Под угрозой (меньше 75%): {AtRisk(OurGroup.Journal, 75).Length} чел.");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}