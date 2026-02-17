using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cal
{
    internal class Program
    {
      
            static int summa()
            {
                Console.WriteLine($"Введите 1-е число");
                int num1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Введите 2-е число");
                int num2 = Convert.ToInt32(Console.ReadLine());
                int sum = num1 + num2;
                return sum;
            }
            static int minys()
            {
                Console.WriteLine($"Введите 1-е число");
                int num1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Введите 2-е  число");
                int num2 = Convert.ToInt32(Console.ReadLine());
                int vach = num1 - num2;
                return vach;
            }
            static int ymno()
            {
                Console.WriteLine($"Введите 1-е число");
                int num1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Введите 2-е число");
                int num2 = Convert.ToInt32(Console.ReadLine());
                int ym = num1 * num2;
                return ym;
            }
            static int del()
            {
                Console.WriteLine($"Введите 1-е число");
                int num1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Введите 2-е число");
                int num2 = Convert.ToInt32(Console.ReadLine());
                int del = num1 / num2;
                return del;
            }
            static void Main(string[] args)
            {
                Console.WriteLine("-Калькулятор-");
                Console.WriteLine("Выбирете(+, -, *, /)");
                string voddd = Console.ReadLine();
                switch (voddd)
                {
                    case "+":
                        Console.WriteLine(summa());
                        break;
                    case "-":
                        Console.WriteLine(minys());
                        break;
                    case "*":
                        Console.WriteLine(ymno());
                        break;
                    case "/":
                        Console.WriteLine(del());
                        break;
                    default:
                        Console.WriteLine($"Невернj");
                        break;
                }
            }
        }
    }

