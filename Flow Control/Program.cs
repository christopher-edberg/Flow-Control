using Flow_Control.Utils;
using System.Xml.Serialization;

namespace Flow_Control
{
    internal class Program
    {
        /// <summary>
        /// Prints out the menu and then allows the user to select an option on the menu.
        /// Then it runs the appropriate choice if a correct choice is selected.
        /// </summary>
        static void Main()
        {
            bool running = true;
            while(running)
            {
                PrintUtil.PrintMenu();
                string selection = Console.ReadLine() ?? string.Empty; 
                running = MainCode.Choice(selection);
            }      
        }
    }
}
