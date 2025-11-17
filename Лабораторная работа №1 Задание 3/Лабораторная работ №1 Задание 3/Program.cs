using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лабораторная_работ__1_Задание_3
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
                int t = Convert.ToInt32(Console.ReadLine());  
                int N = Convert.ToInt32(Console.ReadLine());  
                double X = Convert.ToDouble(Console.ReadLine());
                double Y = Convert.ToDouble(Console.ReadLine());

                double Z = 0;  

                if (t == 0)  
                {
                    for (int i = 1; i <= N; i++)
                    {
                        double term = CalculateTerm(i, X, Y);
                        Z += term;
                    }
                }
                else if (t == 1)  
                {
                    int i = 1;
                    while (i <= N)
                    {
                        double term = CalculateTerm(i, X, Y);
                        Z += term;
                        i++;
                    }
                }
                else if (t == 2)  
                {
                    int i = 1;
                    do
                    {
                        double term = CalculateTerm(i, X, Y);
                        Z += term;
                        i++;
                    } while (i <= N);
                }

                // Вывод 
                Console.WriteLine(string.Format("{0:0.0000000}", Z));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }

            Console.SetOut(save_out);
            Console.SetIn(save_in);
            new_out.Close();
            new_in.Close();
        }

        static double CalculateTerm(int n, double X, double Y)
        {
            double term;

            if (n == 1)
            {
                term = 1;  
            }
            else
            {
                if (n % 2 == 0)  
                {
                    double power = 2 * n;  
                    double sinValue = Math.Sin(Math.Pow(X, power));
                    term = -(sinValue + Y) / n;
                }
                else  
                {
                    double power = 2 * n - 1;
                    double cosValue = Math.Cos(Math.Pow(Y, power));
                    term = (cosValue + X) / n;
                }
            }

            return term;
        }
    }
}
