using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringProject.Classes
{
    internal class TextAnalyzer
    {
        private char[] delimiters = new char[] { ' ', ',', ';', '!', '.', '?', ':' };
        /// <summary>
        /// Разбивает текст на слова (игнорируя знаки препинания)
        /// Подсчитывает частоту каждого слова (регистронезависимо)
        /// Возвращает словарь слово-количество
        /// </summary>
        /// <param name="text">Исходная строка</param>
        /// <returns>Словарь из СЛОВО - Кол-во повторений в предложении (регистронезависимо)</returns>
        Dictionary<string, int> GetWordFrequency(string text)
        {
            // массив символов, которые могут использоваться как разделители

            Dictionary<string, int> result = new Dictionary<string, int>();

            string[] words = text.Split(delimiters, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var smth = words.GroupBy(wrd => wrd.ToUpper());

            foreach (var item in smth)
            {
                result.Add(item.Key, item.Count());
            }

            return result;
        }

        /// <summary>
        /// Использует предыдущий метод для нахождения самого частого слова
        /// Возвращает это слово и его частоту
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string FindMostFrequentWord(string text)
        {
            var res1 = GetWordFrequency(text);
            var smth = res1.OrderByDescending(r => r.Value).First();
            string res2 = smth.Key;
            int res3 = smth.Value;

            return $"Самое частое слово: {res2} | кол-во раз: {res3}";
        }

        /// <summary>
        /// Разбивает текст на слова
        /// </summary>
        /// <remarks>Пример: "C# это интересно" → "интересно это C#"</remarks> 
        /// <param name="text"></param>
        /// <returns>Возвращает строку с обратным порядком слов</returns>
        public string ReverseWords(string text)
        {
            var strs = text.Split(delimiters, StringSplitOptions.RemoveEmptyEntries).Reverse();
            return string.Join(' ', strs);
        }

        /// <summary>
        /// Проверяет, является ли строка палиндромом (игнорируя пробелы и регистр)
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public bool IsPalindrome(string text)
        {
            string reversestring = text.Trim().Reverse().ToString();
            if (text.ToUpper() == reversestring.ToUpper())
            {
                return true;
            }
            else
                return false;
        }
    }
}
