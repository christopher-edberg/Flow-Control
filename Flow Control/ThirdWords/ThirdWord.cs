using Flow_Control.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.ThirdWords
{
    public class ThirdWord
    {
        /// <summary>
        /// Asks the user for an input.
        /// Checks if the input is a string of atleast 3 words or digits not counting whitespaces.
        /// Types the third word out in the console.
        /// </summary>
        public static void Third()
        {
            string input = InputVerification.StringNoWhiteSpace("Skriv in en mening på minst 3 ord");
            Console.WriteLine(input + Environment.NewLine);
        }
    }
}
