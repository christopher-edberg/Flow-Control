using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.Repeat
{
    public class Repetition
    {
        public static void Repeat()
        {
            string input = InputVerification.String($"Skriv in en sträng att upprepa 10 gånger.");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(input);
            }
            Console.WriteLine(Environment.NewLine);
        }
    }
}
