using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr
{
    internal class Program
    {
        static int Countwords(string text)//метод для подсчета слов
        { 
            string[] words=text.Split(new char[] {' ','.',',',':',';','?','!'},StringSplitOptions.RemoveEmptyEntries);//разбиваем на слова и убирая лишние пробелы
            return words.Length;//возвращаем количество слов
        }
        static int CountsSymbolsWithoutSpaces(string text)
        {
            int counter = 0;
            foreach(char symbol in text)
            {
               if(symbol != ' ')
                counter++;
               
            }return counter;
        }
        static string SerachVeryLongWord(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', ':', ';', '?', '!' }, StringSplitOptions.RemoveEmptyEntries);
            string veryLong = "";
            foreach (string word in words) {
                if (word.Length > veryLong.Length)
                    veryLong = word;
                    } return veryLong;
        }

      static bool IsItQuestion(string text)
        {
            string clearText = text.Trim();
            if(clearText.Length == 0)
                return false;
            return clearText[clearText.Length - 1] == '?';
        }
        static void Main(string[] args)
        {

        }
    }
}
//дз есть
