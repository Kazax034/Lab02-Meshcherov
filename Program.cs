Console.WriteLine();

Console.WriteLine("Калькулятор ИМТ");

Console.Write("Введите рост в метрах: ");
double height = double.Parse(Console.ReadLine());

Console.Write("Введите вес в килограммах: ");
double weight = double.Parse(Console.ReadLine());

double bmi = weight / (height * height);

Console.WriteLine($"ИМТ: {bmi:F2}");

Console.WriteLine();

Console.WriteLine("Разбор ФИО");

Console.Write("Введите фамилию: ");
string surname = Console.ReadLine();

Console.Write("Введите имя: ");
string firstName = Console.ReadLine();

char initial = firstName[0];

Console.WriteLine($"{surname} {initial}.");