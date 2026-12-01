
using System;
using System.Collections.Generic;

class Fraction
{
    private int numerator;
    private int denominator;

    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        this.numerator = numerator;
        this.denominator = denominator;

        Simplify();
    }

    private int GCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    public void Simplify()
    {
        int gcd = GCD(numerator, denominator);

        if (gcd != 0)
        {
            numerator /= gcd;
            denominator /= gcd;
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }
    }

    public Fraction Add(Fraction other)
    {
        return new Fraction(
            numerator * other.denominator +
            other.numerator * denominator,
            denominator * other.denominator);
    }

    public Fraction Subtract(Fraction other)
    {
        return new Fraction(
            numerator * other.denominator -
            other.numerator * denominator,
            denominator * other.denominator);
    }

    public Fraction Multiply(Fraction other)
    {
        return new Fraction(
            numerator * other.numerator,
            denominator * other.denominator);
    }

    public Fraction Divide(Fraction other)
    {
        if (other.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        return new Fraction(
            numerator * other.denominator,
            denominator * other.numerator);
    }

    public int Compare(Fraction other)
    {
        long a = (long)numerator * other.denominator;
        long b = (long)other.numerator * denominator;

        return a.CompareTo(b);
    }

    public string ToMixedNumber()
    {
        int whole = numerator / denominator;
        int remainder = Math.Abs(numerator % denominator);

        if (remainder == 0)
            return whole.ToString();

        if (whole == 0)
            return ToString();

        return $"{whole} {remainder}/{denominator}";
    }

    public double ToDecimal()
    {
        return (double)numerator / denominator;
    }

    public Fraction Power(int power)
    {
        if (power < 0 && numerator == 0)
            throw new DivideByZeroException();

        if (power >= 0)
        {
            return new Fraction(
                (int)Math.Pow(numerator, power),
                (int)Math.Pow(denominator, power));
        }

        return new Fraction(
            (int)Math.Pow(denominator, -power),
            (int)Math.Pow(numerator, -power));
    }

    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException();

        return new Fraction(denominator, numerator);
    }

    public bool IsProper()
    {
        return Math.Abs(numerator) < denominator;
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }

    public static Fraction operator +(Fraction a, Fraction b)
        => a.Add(b);

    public static Fraction operator -(Fraction a, Fraction b)
        => a.Subtract(b);

    public static Fraction operator *(Fraction a, Fraction b)
        => a.Multiply(b);

    public static Fraction operator /(Fraction a, Fraction b)
        => a.Divide(b);

    public static bool operator ==(Fraction a, Fraction b)
        => a.Compare(b) == 0;

    public static bool operator !=(Fraction a, Fraction b)
        => !(a == b);

    public override bool Equals(object obj)
    {
        return obj is Fraction f && this == f;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(numerator, denominator);
    }
}

class Program
{
    static List<string> history = new List<string>();

    static int ReadNumber(string message)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out number))
                return number;

            Console.WriteLine("Ошибка! Введите целое число.");
        }
    }

    static Fraction ReadFraction(string message)
    {
        Console.WriteLine(message);

        int n = ReadNumber("Числитель: ");
        int d;

        do
        {
            d = ReadNumber("Знаменатель: ");

            if (d == 0)
                Console.WriteLine("Знаменатель не может быть нулём!");

        } while (d == 0);

        return new Fraction(n, d);
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool running = true;

        Console.WriteLine("================================");
        Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
        Console.WriteLine("================================");

        while (running)
        {
            try
            {
                Fraction f1 = ReadFraction("\nВведите первую дробь:");

                Fraction f2 = ReadFraction("\nВведите вторую дробь:");

                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("5. Сравнение");
                Console.WriteLine("6. Сокращение");
                Console.WriteLine("7. Десятичная дробь");
                Console.WriteLine("8. Смешанное число");
                Console.WriteLine("9. Возведение в степень");
                Console.WriteLine("10. Обратная дробь");
                Console.WriteLine("11. Проверка дроби");
                Console.WriteLine("12. История вычислений");
                Console.WriteLine("0. Выход");

                int choice = ReadNumber("\nВаш выбор: ");

                string result = "";

                switch (choice)
                {
                    case 1:
                        result = $"{f1} + {f2} = {f1 + f2}";
                        break;

                    case 2:
                        result = $"{f1} - {f2} = {f1 - f2}";
                        break;

                    case 3:
                        result = $"{f1} * {f2} = {f1 * f2}";
                        break;

                    case 4:
                        result = $"{f1} / {f2} = {f1 / f2}";
                        break;

                    case 5:
                        int comparison = f1.Compare(f2);

                        if (comparison > 0)
                            result = $"{f1} > {f2}";
                        else if (comparison < 0)
                            result = $"{f1} < {f2}";
                        else
                            result = $"{f1} = {f2}";

                        break;

                    case 6:
                        result = $"Первая дробь: {f1}\nВторая дробь: {f2}";
                        break;

                    case 7:
                        result = $"{f1} = {f1.ToDecimal():F4}";
                        break;

                    case 8:
                        result = $"{f1} = {f1.ToMixedNumber()}";
                        break;

                    case 9:
                        int power = ReadNumber("Введите степень: ");
                        result = $"{f1}^{power} = {f1.Power(power)}";
                        break;

                    case 10:
                        result = $"Обратная дробь: {f1.Reciprocal()}";
                        break;

                    case 11:
                        result = f1.IsProper()
                            ? $"{f1} - правильная дробь"
                            : $"{f1} - неправильная дробь";
                        break;

                    case 12:
                        Console.WriteLine("\nИСТОРИЯ ВЫЧИСЛЕНИЙ:");

                        if (history.Count == 0)
                            Console.WriteLine("История пуста.");

                        foreach (string item in history)
                            Console.WriteLine(item);

                        break;

                    case 0:
                        running = false;
                        Console.WriteLine("Программа завершена!");
                        continue;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (result != "")
                {
                    Console.WriteLine("\nРЕЗУЛЬТАТ:");
                    Console.WriteLine(result);
                    history.Add(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nОшибка: " + ex.Message);
            }

            if (running)
            {
                Console.Write("\nПродолжить работу? (Да/Нет): ");
                string answer = Console.ReadLine().ToLower();

                if (answer != "да" && answer != "д" && answer != "yes")
                    running = false;
            }
        }

        Console.WriteLine("\nСпасибо за использование программы!");
    }
}

