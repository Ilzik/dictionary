using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создаём словарҗ
            Dictionary<string, int> ages = new Dictionary<string, int>();

            // Добавляем ээлементы
            ages.Add("Ноу", 20);
            ages.Add("Ильзиля", 18);
            ages["кто-то"] = 28; 


            // Проверка наличия ключа
            if (ages.ContainsKey("Ильзиля"))
            {
                Console.WriteLine($" Мой возраст: {ages["Ильзиля"]}");
            }

            // Получение значения
            if (ages.TryGetValue("Ноу", out int NoyAge))
            {
                Console.WriteLine($"Возраст Ноу: {NoyAge}");
            }

            // Перебор элементов
            Console.WriteLine("Все люди:");
            foreach (KeyValuePair<string, int> item in ages)
            {
                Console.WriteLine($"{item.Key}: {item.Value} лет");
            }

            // Удаление элемента
            ages.Remove("Ильзиля");
            Console.WriteLine($"После удаления: {ages.Count} элемента");
        }
    }
}
    