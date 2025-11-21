using GarbageCollection.Classes;

Console.WriteLine("\tStart task 1.1.");

CreateAndAbandonObject();
Console.WriteLine("Метод CreateAndAbandonObject завершился.");
GC.Collect();
GC.WaitForPendingFinalizers();

Console.WriteLine("Программа завершает работу.");


Console.WriteLine("\tStart task 2.1.");

Console.WriteLine("\t\tStart task 2.2.a");
FileHandler reportfile = new("report.txt");
Console.WriteLine("Работаем с файлом {0}...", reportfile);

//Console.WriteLine("\t\tStart task 2.2.b");
//using (FileHandler datafile = new FileHandler("data.log"))
//{
//    Console.WriteLine("Обрабатываем {0}...", datafile);
//}


Console.WriteLine("\tStart task 3.1.");

var strongRef = new ExpensiveData();

var weakRef = new WeakReference<ExpensiveData>(strongRef);

Console.WriteLine("--- Проверка 1: Объект жив ---");
GC.Collect();
GC.WaitForPendingFinalizers();
if (weakRef.TryGetTarget(out ExpensiveData data1))
{
    Console.WriteLine("Объект все еще доступен через weakRef.");
}
else
{
    Console.WriteLine("Объект был собран (weakRef).");
}

Console.WriteLine("--- Обнуляем сильную ссылку (strongRef = null) ---");
strongRef = null;
GC.Collect();
GC.WaitForPendingFinalizers();
if (weakRef.TryGetTarget(out ExpensiveData data2))
{
    Console.WriteLine("Объект все еще доступен через weakRef.");
}
else
{
    Console.WriteLine("Объект был собран (weakRef).");
}


static void CreateAndAbandonObject()
{
    GarbageDemo garbageDemo = new GarbageDemo("Объект А");
}