namespace Cheese
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fridge fridgeData = FileManager.LoadFile("sajtok.csv");
            Console.WriteLine(fridgeData);
        }
    }
}
