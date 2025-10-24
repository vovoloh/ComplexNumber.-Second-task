using System;

public struct ComplexNumber
{
    private double real;
    private double imaginary;
    public static ComplexNumber Create(double realPart, double imaginaryPart)
    {
        ComplexNumber number;
        number.real = realPart;
        number.imaginary = imaginaryPart;
        return number;
    }
    public void Add(ref ComplexNumber other)
    {
        real += other.real;
        imaginary += other.imaginary;
    }
    public void Subtract(ref ComplexNumber other)
    {
        real -= other.real;
        imaginary -= other.imaginary;
    }

    public void Multiply(ref ComplexNumber other)
    {
        double newReal = real * other.real - imaginary * other.imaginary;
        double newImaginary = real * other.imaginary + imaginary * other.real;
        real = newReal;
        imaginary = newImaginary;
    }
    public void Divide(ref ComplexNumber other)
    {
        double denominator = other.real * other.real + other.imaginary * other.imaginary;
        if (Math.Abs(denominator) < 1e-15)
            throw new DivideByZeroException("Деление на ноль невозможно");

        double newReal = (real * other.real + imaginary * other.imaginary) / denominator;
        double newImaginary = (imaginary * other.real - real * other.imaginary) / denominator;
        real = newReal;
        imaginary = newImaginary;
    }
    public double CalculateModulus()
    {
        return Math.Sqrt(real * real + imaginary * imaginary);
    }

    public double CalculateArgument()
    {
        if (real == 0 && imaginary == 0)
            throw new InvalidOperationException("Аргумент не определен для нулевого комплексного числа");

        return Math.Atan2(imaginary, real);
    }

    public double GetRealPart()
    {
        return real;
    }

    public double GetImaginaryPart()
    {
        return imaginary;
    }

    public void Print()
    {
        string sign = imaginary >= 0 ? "+" : "-";
        double absoluteImaginary = Math.Abs(imaginary);

        if (real == 0 && imaginary == 0)
            Console.WriteLine("0");
        else if (real == 0)
            Console.WriteLine($"{imaginary}i");
        else if (imaginary == 0)
            Console.WriteLine($"{real}");
        else
            Console.WriteLine($"{real} {sign} {absoluteImaginary}i");
    }
}

class ComplexNumberCalculator
{
    static void Main()
    {
        ComplexNumber currentNumber = new ComplexNumber();
        bool f = true;
        Console.WriteLine("Калькулятор комплексных чисел");
        while (f)
        {
            Console.WriteLine($"\nТекущее число: ");
            currentNumber.Print();

            Console.WriteLine("\nМеню:");
            Console.WriteLine("1 - Ввод нового комплексного числа");
            Console.WriteLine("2 - Сложение");
            Console.WriteLine("3 - Вычитание");
            Console.WriteLine("4 - Умножение");
            Console.WriteLine("5 - Деление");
            Console.WriteLine("6 - Модуль");
            Console.WriteLine("7 - Аргумент");
            Console.WriteLine("8 - Вывод числа");
            Console.WriteLine("9 - Показать вещественную часть");
            Console.WriteLine("10 - Показать мнимую часть");
            Console.WriteLine("Q - Выход");
            Console.Write("\nВыберите команду: ");

            string command = Console.ReadLine()?.ToUpper() ?? "";

            switch (command)
            {
                case "1":
                    InputNumber(ref currentNumber);
                    break;

                case "2":
                    Console.WriteLine("Введите второе число:");
                    ComplexNumber secondNumber = InputComplex();
                    currentNumber.Add(ref secondNumber);
                    Console.Write("Результат сложения: ");
                    currentNumber.Print();
                    break;

                case "3":
                    Console.WriteLine("Введите второе число:");
                    ComplexNumber subNumber = InputComplex();
                    currentNumber.Subtract(ref subNumber);
                    Console.Write("Результат вычитания: ");
                    currentNumber.Print();
                    break;

                case "4":
                    Console.WriteLine("Введите второе число:");
                    ComplexNumber mulNumber = InputComplex();
                    currentNumber.Multiply(ref mulNumber);
                    Console.Write("Результат умножения: ");
                    currentNumber.Print();
                    break;

                case "5":
                    Console.WriteLine("Введите второе число:");
                    ComplexNumber divNumber = InputComplex();
                    currentNumber.Divide(ref divNumber);
                    Console.Write("Результат деления: ");
                    currentNumber.Print();
                    break;

                case "6":
                    Console.WriteLine($"Модуль: {currentNumber.CalculateModulus():F4}");
                    break;

                case "7":
                    try
                    {
                        Console.WriteLine($"Аргумент: {currentNumber.CalculateArgument():F4} радиан");
                    }
                    catch (InvalidOperationException exception)
                    {
                        Console.WriteLine($"Ошибка: {exception.Message}");
                    }
                    break;

                case "8":
                    Console.Write("Текущее число: ");
                    currentNumber.Print();
                    break;

                case "9":
                    Console.WriteLine($"Вещественная часть: {currentNumber.GetRealPart()}");
                    break;

                case "10":
                    Console.WriteLine($"Мнимая часть: {currentNumber.GetImaginaryPart()}");
                    break;

                case "Q":
                    f = false;
                    Console.WriteLine("Выход из программы");
                    break;

                default:
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
        }
    }
    static void InputNumber(ref ComplexNumber number)
    {
        Console.Write("Введите вещественную часть: ");
        double realPart = double.Parse(Console.ReadLine());
        Console.Write("Введите мнимую часть: ");
        double imaginaryPart = double.Parse(Console.ReadLine());

        number = ComplexNumber.Create(realPart, imaginaryPart);
    }
    static ComplexNumber InputComplex()
    {
        ComplexNumber number = new ComplexNumber();
        InputNumber(ref number);
        return number;
    }
}