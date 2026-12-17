using Flow_Control.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.Movie
{
    /// <summary>
    /// Provides movie ticket pricing calculations for individual and group customers.
    /// </summary>
    public class MovieTheater
    {
        /// <summary>
        /// Writes out the cost of a movie ticket based on age.
        /// </summary>
        /// <param name="age">The users age input.</param>
        public static void Cost(int age)
        {
            if (age < 20)
            {
                if (age < 5)
                {
                    Console.WriteLine($"Barn under 5: 0kr{Environment.NewLine}");
                }
                else
                {
                    Console.WriteLine($"Ungdomspris: 80kr{Environment.NewLine}");
                }
            }
            else if (age > 64)
            {
                if (age > 100)
                {
                    Console.WriteLine($"Pensionär över 100: 0kr{Environment.NewLine}");
                }
                else
                {
                    Console.WriteLine($"Pensionärspris: 90kr{Environment.NewLine}");
                }
            }
            else
            {
                Console.WriteLine($"Standardpris: 120kr{Environment.NewLine}");
            }

        }
        /// <summary>
        /// Calculates the cost based on their age.
        /// </summary>
        /// <returns>Returns the cost for a attendee.</returns>
        public static int YouthOrAged()
        {
            int number = InputVerification.Number($"Skriv in din ålder.{Environment.NewLine}", true);
            number = number switch
            {
                < 5 => 0,
                < 20 => 80,
                > 100 => 0,
                > 64 => 90,
                _ => 120,
            };
            return number;
        }
        
        
        /// <summary>
        /// Calculates the cost for a solo attendee based on age.
        /// </summary>
        public static void Solo()
        {
            int number = InputVerification.Number($"Skriv in din ålder.{Environment.NewLine}", true);
            Cost(number);
        }
        /// <summary>
        /// Calculates the cost for an entire party based on age.
        /// </summary>
        public static void Party()
        {
            int number = InputVerification.Number("Skriv in antal gäster:");
            int cost = 0;
            Console.WriteLine("För varje gäst, skriv in åldern en och en" + Environment.NewLine);
            for (int i = 0; i < number; i++)
            {
                cost += YouthOrAged();
            }
            Console.WriteLine($"{Environment.NewLine}{number} personer {Environment.NewLine}TotalKostnad: {cost}{Environment.NewLine}");
        }
    }
}
