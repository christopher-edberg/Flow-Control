using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control
{
    public class InputVerification
    {

        private static void ErrorMessage()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Inkorrekt input, försök igen!{Environment.NewLine}");
            Console.ResetColor();
        }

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

        public static bool StripDuplicateWhiteSpace(string input, out string result)
        {
            result = string.Empty;
            string[] inputs = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (inputs.Length < 3) return false;
            result = inputs[2];
            return true;
                
        }
    }
}


