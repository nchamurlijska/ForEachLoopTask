namespace ForEachLoopTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Print names from an array using a foreach loop.
            string[] names = { "Petar", "Maria", "Stefan", "Ivan", "Dimitar" };
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
