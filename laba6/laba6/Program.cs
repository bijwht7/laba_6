//try
//{

//}
//catch
//{

//}
//finally
//{

//}
//int x = 5;
//int y = x / 0;
//Console.WriteLine($"Результат:{y}");
//Console.WriteLine("Конец программы");

//try
//{
//    int x = 5;
//    int y = x / 0;
//    Console.WriteLine(y);
//}
//catch
//{
//    Console.WriteLine("Возникло исключение!");
//}
//finally
//{
//    Console.WriteLine("Блок finally");
//}
//Console.WriteLine("Конец программы");

//try
//{
//    int x = Convert.ToInt32(Console.ReadLine());
//    int y = x / 0;
//    Console.WriteLine($"Результат: {y}");
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//}
//catch (FormatException ex)
//{
//    Console.WriteLine($"Ошибка: {ex.Message}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Произошла ошибка: {ex.Message}");
//}
//Console.WriteLine("Конец программы");

while (true)
{
    Console.WriteLine("Введите первое число:");
    double number1 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите второе число:");
    double number2 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите операцию (+, -, *, /):");
    string? op = Console.ReadLine();
    double result = 0;
    if (op == "+") result = number1 + number2;
    else if (op == "-") result = number1 - number2;
    else if (op == "*") result = number1 * number2;
    else if (op == "/") result = number1 / number2;
    else Console.WriteLine("Неизвестная операция!");
    switch (op)
    {
        case "+": result = number1 + number2; break;
        case "-": result = number1 - number2; break;
        case "*": result = number1 * number2; break;
        case "/": result = number1 / number2; break;
        default: Console.WriteLine("Неизвестная операция!"); return;
    }
    try
    {
        switch (op)
        {
            case "+": result = number1 + number2; break;
            case "-": result = number1 - number2; break;
            case "*": result = number1 * number2; break;
            case "/":
                if (number2 == 0)
                    throw new DivideByZeroException("Нельзя делить на ноль!");
                result = number1 / number2; break;
            default: Console.WriteLine("Неизвестная операция!"); return;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Ошибка ввода! Введите корректные числа.");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Работа калькулятора завершена");
    }

}

//int number = 12;
//Console.WriteLine(number.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());
//int age = int.Parse("27");
//DateTime birthday = DateTime.Parse("4 July 1980");
//Console.WriteLine($"I was born {age} years ago.");
//Console.WriteLine($"My birthday is {birthday}.");
//Console.WriteLine($"My birthday is {birthday:D}.");
//int count = int.Parse("abc");

//Console.Write("Какой максимальный балл по дисциплинам? ");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count))
//{
//    Console.WriteLine($"Это {count} баллов.");
//}
//else
//{
//    Console.WriteLine("Некорректный ввод.");
//}

//Console.Write("Введите сумму: ");
//string? amount = Console.ReadLine();
//try
//{
//    decimal amountValue = decimal.Parse(amount);
//}
//catch (FormatException) when (amount.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя использовать знак доллара!");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}

//int x = int.MaxValue - 1;
//Console.WriteLine($"Initial value: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//x++;
//Console.WriteLine($"After incrementing: {x}");
//checked
//{
//    int x = int.MaxValue - 1;
//    Console.WriteLine($"Initial value: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//}

//try
//{
//    checked
//    {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//}
//catch (OverflowException)
//{
//    Console.WriteLine("The code overflowed but I caught the exeption");
//}

//static double Add(double a, double b)
//{
//    return a * b;
//}
//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a} * {b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить");
//Console.ReadLine();



//Самостоятельные задания


//1 задание
//double Add(double a, double b)
//{
//    return a + b;
//}
//double Sub(double a, double b)
//{
//    return a - b;
//}
//double Mul(double a, double b)
//{
//    return a * b;
//}
//double Div(double a, double b)
//{
//    if (b == 0)
//    {
//        Console.WriteLine("Ошибка: деление на ноль!");
//        return 0;
//    }
//    return a / b;
//}
//double Power(double a, double b)
//{
//    return Math.Pow(a, b);
//}
//void Menu()
//{
//    Console.WriteLine("\nКАЛЬКУЛЯТОР");
//    Console.WriteLine("1.Сложение ");
//    Console.WriteLine("2.Вычитание ");
//    Console.WriteLine("3.Умножение ");
//    Console.WriteLine("4.Деление ");
//    Console.WriteLine("5.Возведение в степень ");
//    Console.WriteLine("exit - Выход");
//    Console.Write("Выберите операцию: ");
//}
//while (true)
//{
//    Menu();
//    string input = Console.ReadLine();
//    if (input.ToLower() == "exit")
//    {
//        Console.WriteLine("До свидания!");
//        break;
//    }
//    int c;
//    try
//    {
//        c = int.Parse(input);
//    }
//    catch
//    {
//        Console.WriteLine("Неверный выбор!");
//        continue;
//    }
//    if (c < 1 || c > 5)
//    {
//        Console.WriteLine("Неверный выбор!");
//        continue;
//    }
//    Console.Write("Введите первое число: ");
//    double a;
//    try
//    {
//        a = double.Parse(Console.ReadLine());
//    }
//    catch
//    {
//        Console.WriteLine("Ошибка ввода числа!");
//        continue;
//    }
//    Console.Write("Введите второе число: ");
//    double b;
//    try
//    {
//        b = double.Parse(Console.ReadLine());
//    }
//    catch
//    {
//        Console.WriteLine("Ошибка ввода числа!");
//        continue;
//    }
//    double result = 0;
//    string op = "";
//    switch (c)
//    {
//        case 1:
//            result = Add(a, b);
//            op = "+";
//            break;
//        case 2:
//            result = Sub(a, b);
//            op = "-";
//            break;
//        case 3:
//            result = Mul(a, b);
//            op = "*";
//            break;
//        case 4:
//            result = Div(a, b);
//            op = "/";
//            break;
//        case 5:
//            result = Power(a, b);
//            op = "^";
//            break;
//    }
//    if (!(c == 4 && b == 0))
//    {
//        Console.WriteLine($"Результат: {a} {op} {b} = {result}");
//    }
//}



//3 задание
//Console.WriteLine("ДЕЛЕНИЕ ЧИСЕЛ");
//double a = GetNumber("Введите делимое: ");
//double b = GetNonZeroNumber("Введите делитель: ");
//double result = a / b;
//Console.WriteLine($"\nРезультат: {a} / {b} = {result}");
//static double GetNumber(string mes)
//{
//    while (true)
//    {
//        Console.Write(mes);
//        try
//        {
//            double num = double.Parse(Console.ReadLine());
//            return num;
//        }
//        catch
//        {
//        }
//    }
//}
//static double GetNonZeroNumber(string message)
//{
//    while (true)
//    {
//        double number = GetNumber(message);
//        if (number != 0)
//        {
//            return number;
//        }
//        else
//        {
//            Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя:");
//        }
//    }
//}



//4 задание
//Console.WriteLine("ВВОД ЦЕЛОГО ЧИСЛА");
//int number;
//while (true)
//{
//    Console.Write("Введите целое число: ");
//    try
//    {
//        string input = Console.ReadLine();
//        number = int.Parse(input);
//        break;
//    }
//    catch (Exception ex) when (ex is FormatException || ex is OverflowException)
//    {
//        Console.WriteLine("Ошибка: Введен некорректный формат числа!");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine(ex.Message);
//    }

//    Console.WriteLine("Пожалуйста, попробуйте еще раз.\n");
//}
//Console.WriteLine($"\nВы ввели корректное число: {number}");
