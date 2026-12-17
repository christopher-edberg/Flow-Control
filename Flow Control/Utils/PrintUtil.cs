using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.Utils
{
    public class PrintUtil
    {
        /// <summary>
        /// Writes out the menu for the program.
        /// </summary>
        public static void PrintMenu()
        {
            Console.WriteLine($"Välkommen till menyn. {Environment.NewLine}" +
                $"Välj vad du vill göra med hjälp av siffrorna 0 till 4. {Environment.NewLine}" +
                $"0. För att avsluta programmet. {Environment.NewLine}" +
                $"1. För att se kostnaden av en biobioljett. {Environment.NewLine}" +
                $"2. För att se kostnaden av biobiljetter för en grupp.{Environment.NewLine}" +
                $"3. Repetera en text 10 gånger. {Environment.NewLine}" +
                $"4. Välj ut det tredje ordet ur en mening. {Environment.NewLine}");
        }
    }
}
