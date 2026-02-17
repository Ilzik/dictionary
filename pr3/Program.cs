using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace pr3
{
    internal class Program
    {
        static void Main(string[] args)
        {


            // 1. Создаем словарь-переводчик
            Dictionary<int, string> Translator = new Dictionary<int, string>();
            Translator.Add(5, "отлично");
            Translator.Add(4, "хорошо");
            Translator.Add(3, "удовлетворительно");
            Translator.Add(2, "неудовлетворительно");

            Console.WriteLine("Текущие оценки в словаре:");
            if (Translator.Count == 0)
            {
                Console.WriteLine("Empty");
            }
            else
            {
                int counter = 1;
                foreach (var grade in Translator)
                {
                    Console.WriteLine($"{counter}. {grade.Key} -> {grade.Value}");
                    counter++;
                }
            }
            Console.WriteLine();

            //  Принимаем оценки от пользователя
            Console.WriteLine("Введите оценки через пробел:");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Оценки не введены!");
            }
            else
            {
                
                string[] gradeStrings = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                Console.WriteLine("Результаты перевода:");
                foreach (string gradeStr in gradeStrings)
                {
                    if (int.TryParse(gradeStr, out int grade))
                    {
                        if (Translator.TryGetValue(grade, out string description))
                        {
                            Console.WriteLine($"{grade} -> {description}");
                        }
                        else
                        {
                            Console.WriteLine($"{grade} -> нет такой оценки");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"'{gradeStr}' -> не является числом");
                    }
                }
            }
        }
    }
}
    
    