using System;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task3.V26.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task3.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Глебов Л. А. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка бинарных файлов                                         *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #26                                                             *");
            Console.WriteLine("* Выполнил: Глебов Леонид Александрович | ПКТб-26-1                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = 0.7x^3 + 1.52x^2, вычислить его значение при x = 2,*");
            Console.WriteLine("* результат сохранить в бинарный файл OutPutFileTask3.bin и вывести       *");
            Console.WriteLine("* на консоль. Округлить до трёх знаков после запятой.                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            int x = 2;
            Console.WriteLine($"* x = {x}");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            DataService ds = new DataService();
            string res = ds.SaveToFileTextData(x);
            Console.WriteLine($"* Файл сохранен по пути: {res}");
            using (BinaryReader reader = new BinaryReader(File.Open(res, FileMode.Open)))
            {
                double checkResult = reader.ReadDouble();
                Console.WriteLine($"* Значение из файла: {checkResult}");
            }
            Console.ReadKey();
        }
    }
}