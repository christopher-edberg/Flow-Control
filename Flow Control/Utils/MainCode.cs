using System;
using System.Collections.Generic;
using System.Text;
using Flow_Control.Movie;
using Flow_Control.Repeat;
using Flow_Control.ThirdWords;

namespace Flow_Control.Utils
{
    public class MainCode
    {
        /// <summary>
        /// Selects the appropriate action based on user input.
        /// </summary>
        /// <param name="selection">The input string from the user.</param>
        /// <returns>Returns true for all choices except 0 when the user elects to exit the program.</returns>
        public static bool Choice(string selection)
        {
            switch (selection)
            {
                case "0":
                    return false;
                case "1":
                    MovieTheater.Solo();
                    break;
                case "2":
                    MovieTheater.Party();
                    break;
                case "3":
                    Repetition.Repeat();
                    break;
                case "4":
                    ThirdWord.Third();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Inkorrekt input, försök igen!{ Environment.NewLine}");
                    Console.ResetColor();
                    break;


            }
            return true;
        }
    }
}
