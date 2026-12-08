
using System.Globalization;

const int N = 8;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");

int min = N % 5;
int count = 0;
int skipped = 0;

int[] values = new int[args.Length];

foreach (string arg in args)
{
    if (arg.StartsWith("--min="))
    {
        string minText = arg.Substring(6);

        if (TryParseInt(minText, out int parsedMin))
        {
            min = parsedMin;
        }
        else
        {
            Console.Error.WriteLine($"пропущено: «{arg}»");
            skipped++;
        }

        continue;
    }

    if (TryParseInt(arg, out int value))
    {
        values[count] = value;
        count++;
    }
    else
    {
        Console.Error.WriteLine($"пропущено: «{arg}»");
        skipped++;
    }
}

Array.Resize(ref values, count);

string title = Environment.GetEnvironmentVariable("NUMSTAT_TITLE") ?? "Статистика";

int[] filtered = Filter(values, min);

if (filtered.Length == 0)
{
    Console.Error.WriteLine("немає чисел для обробки");
    return 2;
}

(int Count, int Min, int Max, double Average) stats = Analyze(filtered);

Console.WriteLine($"{title}: поріг {min}, прочитано {count}, відібрано {filtered.Length}");
Console.WriteLine($"{"Мінімум",-10}{stats.Min,8}");
Console.WriteLine($"{"Максимум",-10}{stats.Max,8}");
Console.WriteLine($"{"Середнє",-10}{stats.Average,8:F2}");

return skipped > 0 ? 1 : 0;


static bool TryParseInt(string text, out int value)
{
    return int.TryParse(
        text,
        NumberStyles.Integer,
        CultureInfo.InvariantCulture,
        out value
    );
}


static int[] Filter(int[] items, int min)
{
    int count = 0;

    foreach (int item in items)
    {
        if (item >= min)
        {
            count++;
        }
    }

    int[] result = new int[count];
    int index = 0;

    foreach (int item in items)
    {
        if (item >= min)
        {
            result[index] = item;
            index++;
        }
    }

    return result;
}


static (int Count, int Min, int Max, double Average) Analyze(int[] items)
{
    int min = items[0];
    int max = items[0];
    int sum = 0;

    foreach (int item in items)
    {
        if (item < min)
            min = item;

        if (item > max)
            max = item;

        sum += item;
    }

    double average = (double)sum / items.Length;

    return (items.Length, min, max, average);
}
