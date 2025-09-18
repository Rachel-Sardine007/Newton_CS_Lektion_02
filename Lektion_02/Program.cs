using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography.X509Certificates;
using Lektion_02;

internal class Program
{
    private static void Main(string[] args)
    {
        // connect hemuppg_loopar
        Hemuppg_loopar loppar = new Hemuppg_loopar();
        loppar.loopar();


        // // connect hemuppg_metoder.cs
        // Hemuppg_metoder hemuppp = new Hemuppg_metoder();
        // //Hemuppg_metoder.hemuppg_metoder();


        // // connect Person.cs
        // Person person1 = new Person("Alice", 23);
        // Console.WriteLine(person1.alder);

        // person1.alder = 24;

        // // objekt.metod
        // person1.birthday();


        

        // Ovning_loopar();

        static void Ovning_loopar()
        {
            // uppg1
            int sum = 0;
            for (int i = 0; i < 100; i++)
            {
                sum += i;
            }

            Console.WriteLine(sum);

            // uppg2 5!
            int fakultet = 5;
            for (int i = fakultet - 1; i > 0; i--)
            {
                fakultet *= i;
            }

            Console.WriteLine(fakultet);

            // uppg3
            int tal = 0;
            while (tal < 20)
            {
                tal++;
                if (tal % 2 == 0)
                {
                    continue;
                }
                Console.WriteLine(tal);
            }

            // uppg4
            List<int> numbers = new List<int> { 1, 2, 43, 5, 22, 34 };
            int j = 0; int count = 0;
            while (j < numbers.Count) // control conditions with list in a while loop
            {
                if (numbers[j] % 2 != 0)
                {
                    count++;
                }
                j++;
            }

            Console.WriteLine(count);

            // uppg5
            int rattTal = 2;
            int gissning;
            do
            {
                Console.WriteLine("Gissa talet");
                gissning = Convert.ToInt32(Console.ReadLine());

            } while (gissning != rattTal);

            Console.WriteLine("Du har gissat korrekt!");

            // uppg6
            List<int> talList = new List<int>();
            string input = "";
            int inputTal;
            while (input != "exit")
            {
                Console.WriteLine("Mata in ett tal. Skriv \"exit\" for att avbryta");
                input = Console.ReadLine();
                if (input == "exit")
                {
                    break;
                }
                inputTal = Convert.ToInt32(input);
                talList.Add(inputTal);
            }
            Console.WriteLine(string.Join(",", talList));

            // uppg 7
            List<string> nameList = new List<string>();

            nameList.Add("Illy");
            nameList.Add("Issac");

            foreach (string name in nameList)
            {
                Console.WriteLine(name);
            }

            // upp8
            int raknar = 0;
            foreach (int number in numbers)
            {
                if (number > 10)
                {
                    raknar++;
                }
            }
            Console.WriteLine(raknar);


        }

        static void guess()
        {
            // guess right number 
            int hemligt = 7;
            int gissning = -1;

            while (gissning != hemligt)
            {
                Console.WriteLine("Gissa talet");
                gissning = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Du har gissat korrekt!");


            // do-while 至少运行一次
            do
            {
                Console.WriteLine("Gissa talet");
                gissning = Convert.ToInt32(Console.ReadLine());
            } while (gissning != hemligt);


            // continue hoppar till nasta ineration, varv
            for (int i = 0; i < 10; i++)
            {
                if (i == 0)
                {
                    continue; // 省略打印0
                }
                Console.WriteLine(i);
            }

        }


        // Ovning Anropa Metoder 
        // skrivUtHalsningsfras("Anna");

        // List<int> list = new List<int> { 2, 1 ,2, 4,0,5};
        // taBortVardeFranLista(list, 7);
        // foreach (int i in list)
        // {
        //     Console.WriteLine(i);
        // }

        // Console.WriteLine(summaUppTvaHeltal(90,12));

        // Console.WriteLine(returnHalsningsfras("Meline"));
        // string halsning = returnHalsningsfras("Melaine");
        // Console.WriteLine("Halsning");

        // Console.WriteLine(raknaAntalOrdAvMening("Hello world!"));

        // int tal1 = 2;
        // int tal2 = 3;
        // Console.WriteLine($"Det största av {tal1} och {tal2} är " + storstAvTvaHeltal(tal1, tal2));


        static void Ovning_loop()
        {
            // ovn1
            for (int j = 10; j <= 1000; j++)
            {
                Console.WriteLine(j);
            }

            // ovn2
            for (int t = 2; t <= 100; t += 2)
            {
                Console.WriteLine(t);
            }

            // ovn3
            for (int m = 5; m >= 0; m--)
            {
                Console.WriteLine(m);
            }
        }


        static void skrivUtHalsningsfras(string namn)
        {
            Console.WriteLine($"Hej, {namn}!");
        }

        static void taBortVardeFranLista(List<int>values, int a) // list<type>name
        {
            if (values.Contains(a))
            {
                values.Remove(a);
                Console.WriteLine($"{a} har tagits bort.");
            }
            else
            {
                Console.WriteLine($"{a} finns inte i listan.");
            }
        }

        static int summaUppTvaHeltal( int a, int b)
        {
            return a + b;
        }

        static string returnHalsningsfras( string namn)
        {
            return $"Hej, {namn}!";
        }

        static int raknaAntalOrdAvMening( string mening ) 
        {
            List<string> list = mening.Split(' ').ToList(); // .Split(): spilt mening from space to array
            string[] words = mening.Split(' ');
            return words.Length;
        }

        static int storstAvTvaHeltal( int a , int b) {
            int MAX = a;
            if (MAX < b)
            {
                MAX = b;
            }
            return MAX; // Math.MAX(a,b); >> (a >= b) ? a : b;
        }


        static void Arrayer()
        {
            //initiera 
            int[] num1 = new int[2];
            int[] num2 = new int[] { 1, 2, 3, };

            //skrivUt
            Console.WriteLine(num2); // System.Int32[]

            //vanlig for-loop
            for (int i = 0; i < num2.Length; i++)
            {
                Console.WriteLine(num2[i]);
            }

            // foreach
            foreach (int nbr in num2)
            {
                Console.WriteLine(nbr);
            }

        }

        static void Listor()
        {
            List<int> numbers = new List<int> { 10, 30, 23, 59 };
            List<string> names = new List<string>();

            // metoder for List<T>
            names.Add("Sarah");
            names.Add("Sally");
            names.Add("Sam");
            names.Insert(3, "Siri");
            int storlek = names.Count;
            names.Sort(); // sortera numerisk/alfabetisk ordning
            numbers.RemoveAt(2);

            names.ToArray();

            // Console.WriteLine(names); // System.Collections.Generic.List`1[System.String]

            // List --> Array
            string[] names2 = new string[storlek];
            int i = 0;
            foreach (string name in names)
            {
                names2[i] = name;
                i++;
            }

            // vanlig for-loop
            // names2[i] = names [i];
        }

        static void Uppg_hanteraKlasslista()
        {
            // steg 1 skapa en array
            string[] namn = { "Anna", "Andy", "Amy" }; // klassArray

            // steg 2 konvertera arrayen till en lista
            // List<string> listNamn = new List<string>();
            // listNamn = namn.ToList();
            List<string> listNamn = new List<string>(namn); // elevLista

            // steg 3 lagg till 2 nya elever
            listNamn.Add("Alice");
            listNamn.Add("Ali");

            // steg 4 ta bort ett elev 
            listNamn.RemoveAt(1);

            // steg 5 skriv ut listan
            foreach (string name in listNamn)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine(string.Join(", ", listNamn));
        }

        static void SwtichCaseSats()
        {
            int point = 92;

            if (point >= 90)
            {
                Console.WriteLine("You get level A");
            }
            else if (point >= 80)
            {
                Console.WriteLine("You get level B");
            }
            else if (point >= 70)
            {
                Console.WriteLine("You get level C");
            }
            else
            {
                Console.WriteLine("You didn't pass");
            }

            //Swtich case
            switch (point / 10)
            {
                case 9: // a value not condition
                    Console.WriteLine("You get level A");
                    break;
                case 8:
                    Console.WriteLine("You get level B");
                    break;
                case 7:
                    Console.WriteLine("You get level C");
                    break;
                default:
                    Console.WriteLine("You didn't pass");
                    break;
            }
        }

        static void Uppg_KontaktLista()
        {
            // steg 1 skapa en lista 
            List<string> kontaktList = new List<string>();

            // steg 2 lagg till nya kontakter
            kontaktList.Add("Billie");
            kontaktList.Add("Ben");
            kontaktList.Add("Bob");

            // steg 3 kontrollera 
            string kontakt1 = "Amy";
            if (kontaktList.Contains(kontakt1))
            {
                Console.WriteLine($" {kontakt1} finns i listan");
            }
            else
            {
                Console.WriteLine($" {kontakt1} finns inte i listan");
            }

            // steg 4
            kontaktList.Remove("Ben");

            // steg 5 lagg till en kontakt pa en specifik position
            kontaktList.Insert(2, "Matty");

            // steg 6 sortera
            kontaktList.Sort();

            // steg 7 skriv ut 
            foreach (string kontakt in kontaktList)
            {
                Console.WriteLine(kontakt);
            }

        }

        static void Ovning1_lektion6()
        {
            // vilket tal som ar storst
            int tal1, tal2, tal3;
            Console.WriteLine("Ange ett heltal: ");
            tal1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ange annat heltal: ");
            tal2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ange tredje heltal: ");
            tal3 = Convert.ToInt32(Console.ReadLine());

            int MAX = tal1;

            if (MAX < tal2)
            {
                MAX = tal2;
            }
            else if (MAX < tal3)
            {
                MAX = tal3;
            }

            Console.WriteLine($"{MAX} are the biggest");

            // motsvarande veckodag
            int veckotal;
            Console.WriteLine("Mata in ett tal mellan 1 och 7: ");
            veckotal = Convert.ToInt32(Console.ReadLine());

            switch (veckotal)
            {
                case 1:
                    Console.WriteLine("Mandag");
                    break;
                case 2:
                    Console.WriteLine("tisdag");
                    break;
                case 3:
                    Console.WriteLine("Onsdag");
                    break;
                case 4:
                    Console.WriteLine("Torsdag");
                    break;
                case 5:
                    Console.WriteLine("Fredag");
                    break;
                case 6:
                    Console.WriteLine("Lordag");
                    break;
                case 7:
                    Console.WriteLine("Sondag");
                    break;
                default:
                    Console.WriteLine("Ogiltig dag");
                    break;
            }

        }
        
        


    }
}