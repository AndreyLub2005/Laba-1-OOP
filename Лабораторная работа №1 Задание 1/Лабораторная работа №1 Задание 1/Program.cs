using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лабораторная_работа__1_Задание_1
{   
    class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Лабораторная работа N1");
            Console.WriteLine("ФИО: Любимов Андрей Иванович");
            Console.WriteLine("Группа: ИДБ-23-01. Шифр: 09.03.01");
            Console.WriteLine("Дата рождения: 01.01.2005");
            Console.WriteLine("Место проживания: г.Москва");
            Console.WriteLine("Любимый предмет в школе: Математика");
            Console.WriteLine("Увлечения: Компьютерные игры");
            Console.WriteLine();

            //2
            double f = 5;
            double y = 3;
            double zze;
            zze = 35 / f + y * f - (f + y) / 4;
            Console.WriteLine("Индивидуальный пример");
            Console.WriteLine($"Итоговый ответ Zze: {zze} ");
            Console.WriteLine();
            Console.ReadKey();

        }
    }
}
