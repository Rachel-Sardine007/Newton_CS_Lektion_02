using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Lektion_02;

public class Hemuppg_loopar
{
    public void loopar()
    {
        // int heltal = 0;

        // // uppg1
        // int sum = 0;

        // Console.WriteLine("Mata in ett heltal (avbryta med 0): ");
        // do
        // {
        //     heltal = Convert.ToInt32(Console.ReadLine()); // int.Parse
        //     sum += heltal;
        // } while (heltal != 0);
        // Console.WriteLine($"Summan är {sum}");


        // //uppg2
        // Console.Write("Ange ett heltal: ");
        // heltal = int.Parse(Console.ReadLine());
        // for (int i = 1; i < 10; i++)
        // {
        //     Console.WriteLine($"{heltal} * {i} = {heltal * i}");
        // }

        // skapa en lista med heltal
        Random slump = new Random();
        List<int> siffor = new List<int>();

        // uppg3
        Console.Write("Ange ett specifikt tal: ");
        int specialNbr = int.Parse(Console.ReadLine());
        int count = 0;

        // skapa nya slumptal och jamfora
        for (int i = 0; i < 10; i++)
        {
            siffor.Add(slump.Next(1, 10)); // how to add new values into the list
            if (siffor[i] == specialNbr)
            {
                count++;
            }
        }


        // // skriv ut resultat - if count !=0 annars gång istället
        // Console.WriteLine(string.Join(",", siffor));
        // if (count <= 1)
        // {
        //     Console.WriteLine($"Ditt tal förekommer i listan {count} gång");
        // }
        // else
        // {
        //     Console.WriteLine($"Ditt tal förekommer i listan {count} gånger");
        // }


        // uppg4 
        List<int> jamnt = new List<int>();
        foreach (int siffa in siffor)
        {
            if (siffa % 2 != 0)
            {
                jamnt.Add(siffa);
            }
        }
        Console.WriteLine(string.Join(",", jamnt));


        // uppg5
        Console.WriteLine("Ange ditt losenord");
        string password = Console.ReadLine();

        if (vaildLength(password) && checkVersal(password) && checkTecken(password))
        {
            Console.WriteLine("Valid password");
        }
        else if (!vaildLength(password) && checkVersal(password) && checkTecken(password))
        {
            Console.WriteLine("Invalid length");
        }
        else if (vaildLength(password) && !checkVersal(password) && checkTecken(password))
        {
            Console.WriteLine("Uppercase not included");
        }
        else if (vaildLength(password) && checkVersal(password) && !checkTecken(password))
        {
            Console.WriteLine("Special Character not included");
        }




        // uppg6
            int[] sifforArray = siffor.ToArray();
        int max = sifforArray[0];
        for (int i = 1; i < sifforArray.Length; i++)
        {
            if (max < sifforArray[i])
            {
                max = sifforArray[i];
            }
        }
        Console.WriteLine(max);

    }


        // uppg5 - losenord
        static bool vaildLength(string password)
        {
            return password.Length >= 8;
        }

        static bool checkVersal(string password)
        {
            return password.Any(ch => char.IsUpper(ch));
            
            // // foreach loop
            // foreach (char c in password)
            // {
            //     if (char.IsUpper(c))
            //     {
            //         return true;
            //     }
            // }
            // return false;
        }

    static bool checkTecken(string password)
    {
        // using linq and Any method 
        return password.Any(ch => !char.IsLetterOrDigit(ch));


        // // using indexOfAny method
        
        Char[] specialChars = "!@#$%^&*()-_=+[{]};:’\"|\\,<.>/?\"".ToCharArray();
        // return password.IndexOfAny(specialChars) != -1;

        // foreach
        // string speicalCharacters = "!@#$%^&*()-_=+[{]};:’\"|\\,<.>/?\"";
        // foreach (char c in password)
        // {
        //     if (specialChars.Contains(c))
        //     {
        //         return true;
        //     }
        // }
        // return false;
    }

        

        



        

    

}


