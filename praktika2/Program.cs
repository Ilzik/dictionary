using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika2
{
    internal class Program
    {
        static int cofe = 10;
        static int milk = 5;
        static int sugar = 15;
        static bool check(int c, int m, int s)
        {
            if (cofe >= c && milk >= m && sugar >= s)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static void gotovka(int c, int m, int s)
        {
            cofe = cofe - c;
            milk = milk - m;
            sugar = sugar - s;
            Console.WriteLine($"Напиток готов");
        }
        static void ost()
        {
            Console.WriteLine($"Остатки по ингредиентам");
            Console.WriteLine($"Кофе: {cofe} порций");
            Console.WriteLine($"Молоко: {milk} порций");
            Console.WriteLine($"Сахар: {sugar} порций");
        }
        static void zapravka()
        {
            Console.WriteLine($"Заправка");
            cofe = 10;
            milk = 5;
            sugar = 15;
            Console.WriteLine("Кофемашинка заправлена");
            ost();
        }
        static void espresә()
        {
            if (check(1, 0, 0))
            {
                gotovka(1, 0, 0);
            }
            else
            {
                Console.WriteLine($"не хватает ингридиентов");
            }
        }
        static void latte()
        {
            if (check(1, 2, 0))
            {
                gotovka(1, 2, 0);
            }
            else
            {
                Console.WriteLine($"не хватает ингридиентов");
            }
        }
        static void caapychino()
        {
            if (check(1, 1, 0))
            {
                gotovka(1, 1, 0);
            }
            else
            {
                Console.WriteLine($"Не хватает ингридиентов");
            }
        }
        static void sahar()
        {
            if (check(0, 0, 1))
            {
                sugar = sugar - 1;
                Console.WriteLine($"Сахар добавлен");
            }
            else
            {
                Console.WriteLine($"сахара не хватает");
            }
        }
        static void Main(string[] args)
        {
            int a = 0;
            while (a != 7)
            {
                Console.WriteLine($"Меню:");
                Console.WriteLine("1.Эспрессо (1 кофе, 0 молока, 0 сахара)");
                Console.WriteLine("2.Латте (1 кофе, 2молока, 0 сахара)");
                Console.WriteLine("3.Капучино (1 кофе, 1 молоко, 0 сахара)");
                Console.WriteLine("4.Добавить сахар");
                Console.WriteLine("5.Показать остатки");
                Console.WriteLine("6.Заправить кофемашину");
                Console.WriteLine("7.Выход");
                Console.Write("Выберите действие:");
                a = Convert.ToInt32(Console.ReadLine());
                switch (a)
                {
                    case 1:
                        espresә();
                        break;
                    case 2:
                        latte();
                        break;
                    case 3:
                        caapychino();
                        break;
                    case 4:
                        sahar();
                        break;
                    case 5:
                        ost();
                        break;
                    case 6:
                        zapravka();
                        break;
                    case 7:
                        Console.WriteLine($"Выход из программы");
                        break;
                    default:
                        Console.WriteLine($"Неверный ввод.Попробуйте снова");

                        break;
                }
            }
        }
    }
}
