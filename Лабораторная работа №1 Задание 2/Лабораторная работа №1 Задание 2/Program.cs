using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лабораторная_работа__1_Задание_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TextWriter save_out = Console.Out;
            TextReader save_in = Console.In;

            StreamWriter new_out = new StreamWriter(@"output.txt");
            StreamReader new_in = new StreamReader(@"input.txt");

            Console.SetOut(new_out);
            Console.SetIn(new_in);

            try
            {
                double age = Convert.ToDouble(Console.ReadLine());
                double birth = Convert.ToDouble(Console.ReadLine());
                double city = Convert.ToDouble(Console.ReadLine());
                double drive = Convert.ToDouble(Console.ReadLine());
                double epoch = Convert.ToDouble(Console.ReadLine());

                double user = 0, pwd = 0;
                bool canCalculateUser = true;
                bool canCalculatePwd = true;

                if (birth < 0 || drive < 0)
                {
                    canCalculateUser = false;
                }
                else
                {
                    user = (age / Math.Sqrt(birth)) + (city / Math.Sqrt(drive));
                }

                if (city < Math.Sqrt(drive - Math.Sqrt(epoch)) || drive < Math.Sqrt(epoch) || epoch < 0)
                {
                    canCalculatePwd = false;
                }
                else
                {
                    pwd = Math.Sqrt(city - Math.Sqrt(drive - Math.Sqrt(epoch)));
                }



                if (!canCalculateUser)
                {
                    Console.WriteLine("ERROR");
                }
                else
                {
                    Console.WriteLine(string.Format("{0:0.00}", user));
                }

                if (!canCalculatePwd)
                {
                    Console.WriteLine("ERROR");
                }
                else
                {
                    Console.WriteLine(string.Format("{0:0.00}", pwd));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR");
                Console.WriteLine("ERROR");
            }

            Console.SetOut(save_out);
            Console.SetIn(save_in);
            new_out.Close();
            new_in.Close();
        }
    }
}
