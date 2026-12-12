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

Console.WriteLine();

Console.WriteLine("Проверка TryParse");

Console.Write("Введите целое число: ");
string intInput = Console.ReadLine();

bool intResult = int.TryParse(intInput, out int number);

Console.WriteLine($"Успешно: {intResult}, значение: {number}");

Console.Write("Введите дробное число: ");
string doubleInput = Console.ReadLine();

bool doubleResult = double.TryParse(doubleInput, out double decimalNumber);

Console.WriteLine($"Успешно: {doubleResult}, значение: {decimalNumber}");

Console.Write("Введите дату (дд.мм.гггг): ");
string dateInput = Console.ReadLine();

bool dateResult = DateTime.TryParse(dateInput, out DateTime date);

Console.WriteLine($"Успешно: {dateResult}, значение: {date}");