using System;
using System.Numerics;

namespace Lektion_02;

public class Hemuppg_metoder
{
    public static void hemuppg_metoder()
    {

        // uppg1
        double tal1 = 523.23;
        Console.WriteLine($"double {tal1} int {convertDoubleToInt(tal1)} ");

        static int convertDoubleToInt(double a)
        {
            return Convert.ToInt32(a); // (int)a
        }

        // uppg2
        Console.Write("Mata in ett heltal: ");
        int input = int.Parse(Console.ReadLine());
        kontrolleraTal(input);

        static void kontrolleraTal(int a)
        {
            if (a < 0)
            {
                Console.WriteLine("Talet är negativt");
            }
            else if (a == 0)
            {
                Console.WriteLine("Talet är inte negativt hellre positivt");
            }
            else
            {
                Console.WriteLine("Talet är positivt");
                if (a % 2 == 0)
                {
                    Console.WriteLine("Talet är även jämnt");
                }
                else
                {
                    Console.WriteLine("Talet är även udda");
                }
            }
        }

        // uppg3
        Console.Write("Mata in points:");
        int point = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ditt betyg är " +visaBetyg(point));

        static string visaBetyg(int point)
        {
            string grade = "";
            switch (point / 10)
            {
                case 10:
                    grade = "A";
                    break;
                case 9:
                    grade = "A";
                    break;
                case 8:
                    grade = "B";
                    break;
                case 7:
                    grade = "C";
                    break;
                case 6:
                    grade = "D";
                    break;
                default:
                    grade = "F";
                    break;
            }
            return grade;
        }

        // uppg4
        Console.WriteLine("Mata in ett tecken");
        char tecken = Convert.ToChar(Console.ReadLine());
        visaTecken(tecken);

        static void visaTecken(char ch)
        {
            if (Char.IsDigit(ch))
            {
                Console.WriteLine("Tecken ar en siffra"); // decimal digit
            }
            else if (Char.IsUpper(ch))
            {
                Console.WriteLine("Tecken ar en versal"); // uppercase
            }
            else if (Char.IsLower(ch))
            {
                Console.WriteLine("Tecken ar gemen bokstav"); //lowercase

            }
            else
            {
                Console.WriteLine("Tecken ar ett specialtecken");
            }

        }


        //uppg5
        Console.WriteLine("Choose \"I\" or \"You\" or \"Everyone\"");
        string subject = Console.ReadLine();

        Display(subject);

        static void Display(string text)
        {
            Console.WriteLine($"{text} C# programmering language");
        }

        // uppg6
        Console.WriteLine(subject + " " + DisplayReturn());

        static string DisplayReturn()
        {
            string output = "C# programming language";
            return output;
        }

        // uppg7
        CalculateTotalPrice(100, discount: 0.25); // give value to the third parameter
        static double CalculateTotalPrice(double price, double taxRate = 0.25, double discount = 0)
        {
            double TotalPrice = price * (1 - discount) * (1 + taxRate);
            return TotalPrice;
        }
    }
}
