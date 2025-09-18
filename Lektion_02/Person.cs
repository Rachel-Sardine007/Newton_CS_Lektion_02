using System;

namespace Lektion_02;

public class Person // Uppercase the first character
{
    // attribut egenskaper
    public string namn;
    public int alder;

    // konstruktor

    public Person(string name, int age) // angiv varden
    {
        namn = name;
        alder = age;
    }

    public void birthday()
    {
        alder++;
        Console.WriteLine("Grattis!");
    }
}
