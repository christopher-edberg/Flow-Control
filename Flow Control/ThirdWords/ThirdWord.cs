using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.ThirdWords
{
    public class ThirdWord
    {
        public static void Third()
        {
            string input = InputVerification.StringNoWhiteSpace("Skriv in en mening på minst 3 ord");
            Console.WriteLine(input + Environment.NewLine);
        }
    }
}
