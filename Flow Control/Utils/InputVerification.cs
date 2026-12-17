using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.Utils
{
    public class InputVerification
    {
        /// <summary>
        /// Types out an error messsage for incorrect or inappropriate inputs.
        /// </summary>
        private static void ErrorMessage()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Inkorrekt input, försök igen!{Environment.NewLine}");
            Console.ResetColor();
        }
        /// <summary>
        /// Types out a prompt for the user to read.
        /// Performs input validation on user input to ensure it is appropriate.
        /// </summary>
        /// <param name="prompt">The text to type out to prompt the user for an appropriate input.</param>
        /// <param name="ageVerifcation">Optional parameter based on if we want to enable age verification for movie tickets. i.e. we check if the age is reasonable such as less than 120 years of age.</param>
        /// <returns>Returns the user input converted to an integer.</returns>
        public static int Number(string prompt, bool ageVerifcation = false)
        {
            Console.WriteLine(prompt + Environment.NewLine);
            int result;
            while (true)
            {
                string input = Console.ReadLine()!;
                bool ok = int.TryParse(input, out result);
                if (!ok || result < 0 || (ageVerifcation && result > 120))
                {
                    ErrorMessage();
                    continue;

                }
                break;
            }
            return result;
        }
        /// <summary>
        /// Prompts the user for an input and performs validation checks such as ensuring there is an input. We allow for numbers by choice.
        /// </summary>
        /// <param name="prompt">Text to prompt the user what to input.</param>
        /// <returns>Returns the user input.</returns>
        public static string String(string prompt)
        {
            string input;
            do
            {
                Console.WriteLine($"{prompt}{Environment.NewLine}");
                input = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(input)) { 
                    ErrorMessage();
                }
                else break;
            }
            while (true);
            return input;
        }
        /// <summary>
        /// Prompts the user for an input and performs validation checks such as ensuring there is an input. Allows for numbers by choice.
        /// Removes whitespaces and checks that the entered sentence is 3 or more words in length.
        /// </summary>
        /// <param name="prompt">Text to prompt the user what to input.</param>
        /// <returns>Returns the third word of the user input not counting whitespaces.</returns>
        public static string StringNoWhiteSpace(string prompt)
        {
            string input, result;
            do
            {
                Console.WriteLine($"{prompt}{Environment.NewLine}");
                input = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(input) || !StripDuplicateWhiteSpace(input, out result))
                {
                    ErrorMessage();
                }
                else break;
            }
            while (true);
            return result;
        }
        /// <summary>
        /// Splits a string into parts based on whitespaces.
        /// Removes whitespaces and and removes empty entries from the split.
        /// </summary>
        /// <param name="input">The user input string.</param>
        /// <param name="result">The variable to contain the third word in a sentence.</param>
        /// <returns>Returns a boolean indicating if there were three or more words in the string. Allows for numbers.</returns>
        public static bool StripDuplicateWhiteSpace(string input, out string result)
        {
            result = string.Empty;
            var inputs = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (inputs.Length < 3) return false;
            result = inputs[2];
            return true;
                
        }
    }
}


