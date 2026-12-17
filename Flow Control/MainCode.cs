using System;
using System.Collections.Generic;
using System.Text;
using Flow_Control.Movie;
using Flow_Control.Repeat;
using Flow_Control.ThirdWords;

namespace Flow_Control
{
    public class MainCode
    {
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
                    Console.WriteLine($"Incorrect input! Try again!{ Environment.NewLine}");
                    Console.ResetColor();
                    break;


            }
            return true;
        }
    }
}
