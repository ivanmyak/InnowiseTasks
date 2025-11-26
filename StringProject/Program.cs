using StringProject.Classes;
using System.Text;

Console.WriteLine("\tStart task 1.1.");

string firstName = "Иван",
    lastName = "Петров",
    city = "Москва";

string str1 = "Здравствуйте, " + firstName + " " + lastName + " из " + city + "!";
string str2 = string.Format("Здравствуйте, {0} {1} из {2}!", firstName, lastName, city);
string str3 = $"Здравствуйте, {firstName} {lastName} из {city}!";

Console.WriteLine(str1);
Console.WriteLine(str2);
Console.WriteLine(str3);

Console.WriteLine($"Длинна каждой строки:\n\tfirstName:{firstName.Length}\n\tlastName:{lastName.Length}\n\tcity:{city.Length}");
Console.WriteLine($"Содержит ли firstName букву \"в\":{firstName.Contains("в")}");
Console.WriteLine($"Форматируем lastName {lastName} в {lastName.ToUpper()}");
Console.WriteLine($"Меняем  букву \"о\" на \"а\" в city: {city} -> {city.Replace('о', 'а')}");

Console.WriteLine("\tStart task 2.1.");
int iterations = 10000;
var watch = System.Diagnostics.Stopwatch.StartNew();

BuildLongStringWithConcatenation(iterations);
watch.Stop();
Console.WriteLine($"Время выполнения: {watch.ElapsedMilliseconds} мс");

watch.Restart();
BuildLongStringWithStringBuilder(iterations);
watch.Stop();
Console.WriteLine($"Время выполнения: {watch.ElapsedMilliseconds} мс");

Console.WriteLine("\tStart task 2.2.");

string testText = @"C# - это современный объектно-ориентированный язык программирования. 
C# позволяет разрабатывать различные приложения: от веб-сайтов до мобильных приложений. 
C# постоянно развивается и улучшается.";

Console.WriteLine("\tФраза: \n{0}", testText);
TextAnalyzer analyzer = new TextAnalyzer();

Console.WriteLine("Погнали, наXOZ!");

Console.WriteLine("{0}", analyzer.FindMostFrequentWord(testText));
Console.WriteLine("А теперь наоборот:\n{0}", analyzer.ReverseWords(testText));
Console.WriteLine("Это строка - палиндром: {0}", analyzer.IsPalindrome(testText));




static string BuildLongStringWithConcatenation(int iterations)
{
    Console.WriteLine("\tИспользование строк в цикле из {0}", iterations);
    string result = "";
    for (int i = 0; i < iterations; i++)
        result += i + " ";
    return result;
}

static string BuildLongStringWithStringBuilder(int iterations)
{
    Console.WriteLine("\tИспользование строителя строк в цикле из {0}", iterations);

    StringBuilder result = new StringBuilder();

    for (int i = 0; i < iterations; i++)
        result.Append(i + " ");
    return result.ToString();
}