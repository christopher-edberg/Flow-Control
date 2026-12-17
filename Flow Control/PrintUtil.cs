using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control
{
    public class PrintUtil
    {
        public static void PrintMenu()
        {
            Console.WriteLine($"Welcome to the Menu. {Environment.NewLine}" +
                $"You will select where to go with the use of numbers. {Environment.NewLine}" +
                $"0. To shutdown the program. {Environment.NewLine}" +
                $"1. To see the cost of a movie theater ticket. {Environment.NewLine}" +
                $"2. To calculate the cost for an entire party to see the movie.{Environment.NewLine}" +
                $"3. Repeat a text 10 times. {Environment.NewLine}" +
                $"4. Select the third word out of a sentence. {Environment.NewLine}");
        }
    }
}
