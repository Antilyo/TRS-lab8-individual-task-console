using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Запуск задач...");
        Task t1 = DivideAsync(1, 10, "2");
        Task t2 = DivideAsync(2, 20, "0");
        Task t3 = DivideAsync(3, 15, "3");
        Task t4 = DivideAsync(4, 50, "a");
        Task allTasks = Task.WhenAll(t1, t2, t3, t4);

        try
        {
            Console.WriteLine("\nОчікуємо завершення обчислень.\n");
            await allTasks;
            Console.WriteLine("\nУсі задачі виконались без помилок!");
        }
        catch (Exception)
        {
            Console.WriteLine("\nПід час виконання виникли помилки:");

            if (allTasks.Exception != null)
            {
                Console.WriteLine($"Кількість помилок: {allTasks.Exception.InnerExceptions.Count}");
                foreach (var ex in allTasks.Exception.InnerExceptions)
                {
                    Console.WriteLine($"{ex.Message}");
                }
            }
        }

        Console.WriteLine("\nРобота завершена! Натисніть будь-яку клавішу.");
        Console.ReadLine();
    }

    static async Task DivideAsync(int id, int dividend, string divisorInput)
    {
        Console.WriteLine($"Задача {id} почала обчислення: {dividend}/{divisorInput}");
        await Task.Delay(1500);
        try
        {
            int divisor = int.Parse(divisorInput);
            int result = dividend / divisor;
            Console.WriteLine($"Задача {id} успішно виконана. Результат: {result}");
        }
        catch (FormatException)
        {
            throw new Exception($"Задача {id}: Помилка формату! '{divisorInput}' не є числом!");
        }
        catch (DivideByZeroException)
        {
            throw new Exception($"Задача {id}: Помилка! Ділення на нуль неможливе.");
        }
    }
}
