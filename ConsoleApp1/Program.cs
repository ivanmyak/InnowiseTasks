using ConsoleApp1.Classes;
using ConsoleApp1.Structures;

Console.WriteLine("\tStart task 1.1.");

Pen pen1 = new Pen() { Color = "Blue" };
Pen pen2 = pen1;
Console.WriteLine($"Start color : {pen1.Color}");
pen2.Color = "Red";
Console.WriteLine($"Final color : {pen1.Color}");

Console.WriteLine("\tStart task 1.2.");

Dimensions dimensions1 = new Dimensions() { Height = 50, Width = 100 };
Dimensions dimensions2 = dimensions1;
Console.WriteLine($"Start width : {dimensions1.Width}");
dimensions2.Width = 999;
Console.WriteLine($"Final width : {dimensions1.Width}");

Console.ReadKey();


Console.WriteLine("\n\tStart task 2.1.");

string[] names = ["Sword", "Bow", "Helmet", "Hammer", "Staff", "Stone"];
Random random = new Random();
List<PlayerItemClass> list = new List<PlayerItemClass>();

foreach (string name in names)
    list.Add(new PlayerItemClass() { Name = name, Durability = random.Next(1, 100) });
list[2] = new PlayerItemClass() { Name = list[2].Name, Durability = 10 };

Console.WriteLine("Items before Repairing:");

Console.WriteLine(string.Join("\n", list.Select(pic => $"\t{pic.Name}\t{pic.Durability}")));
RepairItem(list, "Helmet");

Console.WriteLine("Items after Repairing:");
Console.WriteLine(string.Join("\n", list.Select(pic => $"\t{pic.Name}\t{pic.Durability}")));

Console.ReadKey();


Console.WriteLine("\n\tStart task 3.1.");

BattleDroid droidOriginal = new BattleDroid() { Model = "B1", Brain = new AIModule() { Version = "1.2" } };
BattleDroid droidShallow = droidOriginal.ShallowClone();
BattleDroid droidDeep = droidShallow.DeepClone();
BattleDroid droidClone = droidOriginal;
Console.WriteLine($"\tOriginal:\t{droidOriginal}");
droidOriginal.Brain.Version = "1.3";
Console.WriteLine($"\tPatched:\t{droidOriginal}");
Console.WriteLine($"\tShallow:\t{droidShallow}");
Console.WriteLine($"\tDeep:\t\t{droidDeep}");
Console.WriteLine($"\tClone:\t\t{droidClone}");

Console.ReadKey();


static void RepairItem(List<PlayerItemClass> playerItems, string itemName)
{
    int indexItem = playerItems.FindIndex(p => p.Name == itemName);
    PlayerItemClass selectedItem = new PlayerItemClass() { Name = playerItems[indexItem].Name, Durability = 100 };
    playerItems[indexItem] = selectedItem;

}