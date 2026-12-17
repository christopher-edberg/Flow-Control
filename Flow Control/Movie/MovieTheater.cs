using System;
using System.Collections.Generic;
using System.Text;

namespace Flow_Control.Movie
{
    public class MovieTheater
    {
        public static int YouthOrAged(out int age)
        {
            int number = InputVerification.Number($"Write your age{Environment.NewLine}",true);
            age = number;
            switch (number)
            {
                case <5:
                    number = 0;
                    break;
                case < 20:
                    number = 80;
                    break;
                case > 100:
                    number = 0;
                    break;
                case > 64 :
                    number = 90;
                    break;
                default:
                    number = 120;
                    break;
            }

            return number;
        }
        public static void Solo()
        {
            int number = MovieTheater.YouthOrAged(out int age);
            if (age<5 ) Console.WriteLine($"Barn under 5: 0kr{Environment.NewLine}");
            else if (age > 100) Console.WriteLine($"Pensionär över 100: 0kr{Environment.NewLine}");
            else Console.WriteLine($"{(Age)number}: {number}kr{Environment.NewLine}");
        }
        public static void Party()
        {
            int number = InputVerification.Number("Skriv in antal gäster:");
            int cost = 0;
            Console.WriteLine("För varje gäst, skriv in åldern en och en" + Environment.NewLine);
            for (int i = 0; i < number; i++)
            {
                cost += YouthOrAged(out _);
            }
            Console.WriteLine($"{Environment.NewLine}{number} personer {Environment.NewLine}TotalKostnad: {cost}{Environment.NewLine}");
        }
    }
}
