Console.WriteLine("Добро пожаловать в калькулятор! Для выхода введите exit.");
bool Cont = true;

while (Cont)
{
    try
    {
        Console.WriteLine("Введите первое число: ");
        string inputX = Console.ReadLine();
        if (inputX.ToLower() == "exit") { Cont = false; break; }
        int x = int.Parse(inputX);

        Console.WriteLine("Введите второе число: ");
        string inputY = Console.ReadLine();
        if (inputY.ToLower() == "exit") { Cont = false; break; }
        int y = int.Parse(inputY);

        Console.WriteLine("Введите знак операции: ");
        string op = Console.ReadLine();
        if (op.ToLower() == "exit") { Cont = false; break; }

        switch (op)
        {
            case "+": Console.WriteLine($"Результат: {x + y}"); break;
            case "-": Console.WriteLine($"Результат: {x - y}"); break;
            case "*": Console.WriteLine($"Результат: {x * y}"); break;
            case "/":
                if (y == 0)
                {
                    bool pos = false;
                    while (pos == false)
                    {
                        Console.WriteLine("Делить на ноль нельзя! Повторите ввод делителя: ");
                        int y1 = int.Parse(Console.ReadLine());
                        if (y1 != 0)
                        {
                            Console.WriteLine($"Результат: {x / y1}");
                            pos = true;
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Результат: {x / y}");
                }
                break;
            case "^": Console.WriteLine($"Результат: {Math.Pow(x, y)}"); break;
            default: Console.WriteLine("Такого знака операций нет."); break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Ошибка: введите целое число или exit.");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка: " + ex.Message);
    }
    finally
    {
        Console.WriteLine("Вычисления завершены.");
    }
}

Console.WriteLine("Работа калькулятора завершена.");
