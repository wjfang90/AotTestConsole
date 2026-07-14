namespace AotTestConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //dotnet publish -c Release -r win-x64 --self-contained true -p:PublishAot=true            
            Console.WriteLine("Hello, Native AOT!");
            Console.ReadKey(); 
        }
    }
}
