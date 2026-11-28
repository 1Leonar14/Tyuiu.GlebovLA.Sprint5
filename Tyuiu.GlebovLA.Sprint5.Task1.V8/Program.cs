using System;
using Tyuiu.GlebovLA.Sprint5.Task1.V8.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task1.V8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Глебов Л. А. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #8                                                              *");
            Console.WriteLine("* Выполнил: Глебов Леонид Александрович | ПКТб-26-1                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = 4 - 2x + (2 + cos(x)) / (2x - 2) (произвести        *");
            Console.WriteLine("* табулирование) f(x) на заданном диапазоне [-5; 5] с шагом 1.            *");
            Console.WriteLine("* Произвести проверку деления на ноль. При делении на ноль вернуть 0.     *");
            Console.WriteLine("* Результат сохранить в текстовый файл OutPutFileTask1.txt и вывести      *");
            Console.WriteLine("* на консоль в таблицу. Значения округлить до двух знаков после запятой.  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine($"* Диапазон: от {startValue} до {stopValue}");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            DataService ds = new DataService();
            string res = ds.SaveToFileTextData(startValue, stopValue);

            Console.WriteLine($"* Файл сохранен по пути: {res}");
            Console.WriteLine("* Значения функции F(x):                                                  *");
            Console.WriteLine("*   x   |    F(x)                                                         *");
            Console.WriteLine("*---------------------------*");

            string[] lines = System.IO.File.ReadAllLines(res);
            int x = startValue;
            foreach (string line in lines)
            {
                Console.WriteLine($"*  {x,2}   |   {line}                                                        ");
                x++;
            }
            Console.ReadKey();
        }
    }
}