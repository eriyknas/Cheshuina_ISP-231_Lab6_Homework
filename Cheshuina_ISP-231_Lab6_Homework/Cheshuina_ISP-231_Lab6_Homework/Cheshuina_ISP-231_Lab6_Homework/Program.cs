//№1
//class Program
//{
//    static double Add(double a, double b) => a + b;
//    static double Subtract(double a, double b) => a - b;
//    static double Multiply(double a, double b) => a * b;
//    static double Divide(double a, double b)
//    {
//        if (b == 0)
//            throw new DivideByZeroException("Нельзя делить на ноль!");
//        return a / b;
//    }
//    static double Power(double a, double b) => Math.Pow(a, b);

//    static void Main()
//    {
//        while (true)
//        {
//            try
//            {
//                Console.Write("Введите первое число (или 'exit' для выхода): ");
//                string input1 = Console.ReadLine();
//                if (input1.ToLower() == "exit") break;
//                double number1 = Convert.ToDouble(input1);

//                Console.Write("Введите второе число: ");
//                double number2 = Convert.ToDouble(Console.ReadLine());

//                Console.Write("Введите операцию (+, -, *, /, ^): ");
//                string op = Console.ReadLine();

//                double result = 0;

//                switch (op)
//                {
//                    case "+":
//                        result = Add(number1, number2);
//                        break;
//                    case "-":
//                        result = Subtract(number1, number2);
//                        break;
//                    case "*":
//                        result = Multiply(number1, number2);
//                        break;
//                    case "/":
//                        result = Divide(number1, number2);
//                        break;
//                    case "^":
//                        result = Power(number1, number2);
//                        break;
//                    default:
//                        throw new InvalidOperationException("Неизвестная операция!");
//                }

//                Console.WriteLine($"Результат: {result}\n");
//            }
//            catch (FormatException)
//            {
//                Console.WriteLine("Ошибка: Введите корректные числа!\n");
//            }
//            catch (DivideByZeroException ex)
//            {
//                Console.WriteLine($"Ошибка: {ex.Message}\n");
//            }
//            catch (InvalidOperationException ex)
//            {
//                Console.WriteLine($"Ошибка: {ex.Message}\n");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Неожиданная ошибка: {ex.Message}\n");
//            }
//        }
//        Console.WriteLine("Работа калькулятора завершена.");
//    }
//}

//№2
//try
//{
//    Console.Write("Введите певрое число: ");
//    double number1 = double.Parse(Console.ReadLine());
//    Console.Write("Введите второе число: ");
//    double number2 = double.Parse(Console.ReadLine());
//    Console.Write("Введите операцию (+, *, -, /)");
//    string operation = Console.ReadLine();
//    double result = 0;
//    switch (operation)
//    {
//        case "+":
//            result = number1 + number2;
//            break;
//        case "*":
//            result = number1 * number2;
//            break;
//        case "-":
//            result = number1 - number2;
//            break;
//        case "/":
//            if (number2 == 0)
//                throw new DivideByZeroException("Делить на ноль нельзя");
//            result = number1 / number2;
//            break;
//        default:
//            Console.WriteLine("Неизвестная операция");
//            break;
//    }
//}
//catch (FormatException ex)
//{
//    Console.WriteLine($"{ex.Message}");
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"{ex.Message}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"{ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Работа калькулятора завершена");
//}

//№3
//Console.Write("Введите делимое: ");
//double delimoe = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите делитель: ");
//double delitel = Convert.ToDouble(Console.ReadLine());
//while (delitel == 0)
//{
//    Console.Write("Введите делитель: ");
//    delitel = Convert.ToDouble(Console.ReadLine());
//}
//double result = delimoe / delitel;
//Console.WriteLine($"Результат деления: {result}");

//№4
//int number = 0;
//bool vvod = false;

//while (!vvod)
//{
//    try
//    {
//        Console.Write("Введите число: ");
//        string input = Console.ReadLine();

//        if (string.IsNullOrWhiteSpace(input))
//        {
//            throw new ArgumentException("Ввод не может быть пустым!");
//        }
//        number = Convert.ToInt32(input);
//        vvod = true;
//    }
//    catch (FormatException)
//    {
//        Console.WriteLine("Ошибка: Введите корректное число!");
//    }
//    catch (ArgumentException ex)
//    {
//        Console.WriteLine($"Ошибка: {ex.Message}");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
//    }
//}
//Console.WriteLine($"Вы ввели корректное число: {number}");

//№5
//double Add(double a, double b) => a + b;
//double Divide(double a, double b) => a / b;
//double Subtract(double a, double b) => a - b;
//try
//{
//    Console.Write("Введите первое число: ");
//    double number1 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("Введите второе число: ");
//    double number2 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("Введите операцию (+, -, /): ");
//    string op = Console.ReadLine();
//    double result = 0;
//    switch (op)
//    {
//        case "+":
//            result = Add(number1, number2);
//            break;
//        case "-":
//            result = Subtract(number1, number2);
//            break;
//        case "/":
//            if (number2 == 0)
//                throw new DivideByZeroException("Делить на ноль нельзя");
//            result = Divide(number1, number2);
//            break;
//        default:
//            Console.WriteLine("Неизвестная операция!");
//            return;
//    }
//    Console.WriteLine($"Результат: {result}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Произошла ошибка: {ex.Message}");
//}
