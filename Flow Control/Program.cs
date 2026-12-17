using System.Xml.Serialization;

namespace Flow_Control
{
    internal class Program
    {
        static void Main()
        {
            bool running;
            do
            {
                PrintUtil.PrintMenu();
                string selection = Console.ReadLine() ?? string.Empty; //implement custom readline with verification.
                running = MainCode.Choice(selection);
            }
            while (running);
            

        }
    }
}
