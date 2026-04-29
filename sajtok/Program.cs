namespace sajtok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            huto hutoLista = FileManager.ReadFile("sajtok.csv");

            Console.WriteLine(hutoLista);
        }
    }
}
