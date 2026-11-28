using System;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task4.V25.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task4.V25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Глебов Л. А. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #25                                                             *");
            Console.WriteLine("* Выполнил: Глебов Леонид Александрович | ПКТб-26-1                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл с вещественным значением. Прочитать значение из файла и        *");
            Console.WriteLine("* подставить вместо X в формулу y = (x^4 + cos(x))*sin(x). Вычислить      *");
            Console.WriteLine("* значение по формуле, округлить до трёх знаков и вернуть результат.      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V25.txt");
            File.WriteAllText(path, "2,5");

            Console.WriteLine($"* Путь к файлу: {path}");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(path);

            Console.WriteLine($"* Результат: {res}");
            Console.ReadKey();
        }
    }
}