using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите пароль: ");
            string parol = Console.ReadLine();
            PrintReport(parol);
        }

       //длина пароля
        static bool CheckLength(string parol)
        {
            return parol.Length >= 8;
        }

        //наличие цифр
        static bool CheckDigit(string parol)
        {
            return parol.Any(char.IsDigit);
        }

        //наличие заглавных букв
        static bool CheckUpper(string parol)
        {
            return parol.Any(char.IsUpper);
        }

        // общий результат
        static bool IsPasswordStrong(string parol)
        {
            return CheckLength(parol) && CheckDigit(parol) && CheckUpper(parol);
        }

        // отчёт
        static void PrintReport(string parol)
        {
            Console.WriteLine("Результаты проверки");

            bool lengthh = CheckLength(parol);
            Console.WriteLine($"Длина >= 8: {(lengthh? "Выполнено":"Не выполнено")}");

            bool digitt = CheckDigit(parol);
            Console.WriteLine($"Наличие цифр: {(digitt? "Выполнено":"Не выполнено")}");

            bool upperr = CheckUpper(parol);
            Console.WriteLine($"Наличие заглавных букв: {(upperr ? "Выполнено":"Неволнено")}");

            bool strongg = IsPasswordStrong(parol);
            Console.WriteLine($"Итог:{(strongg? "Пароль надёжный":"Пароль не надёжный")}");
        }
    }
}
    