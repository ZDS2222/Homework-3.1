
string Client, Product, Street;
double Price;
int House;

Console.WriteLine("Hello World!");

Console.WriteLine("Add Order Info:");

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine("\nEnter Order " + i + " Info:");
    Console.Write("Client name: ");
    Client = Console.ReadLine();
    Console.Write("Product name: ");
    Product = Console.ReadLine();
    Console.Write("Product price: ");
    Price = double.Parse(Console.ReadLine());
    Console.Write("Street: ");
    Street = Console.ReadLine();
    Console.Write("House: ");
    House = int.Parse(Console.ReadLine());

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("\nOrder ");
    Console.ResetColor();
    Console.Write("No ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(i);

    Console.Write("Client: ");
    Console.ResetColor();
    Console.WriteLine(Client + ".");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Product: ");
    Console.ResetColor();
    Console.Write(Product);

    Console.Write(", price ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write(Price);
    Console.ResetColor();
    Console.WriteLine(" EUR.");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Address: ");
    Console.ResetColor();
    Console.Write(Street + ", ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write(House);
    Console.ResetColor();
    Console.WriteLine(".");
}
