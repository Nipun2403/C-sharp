using System;

class Person
{
    // Properties
    public string Name { get; set; }
    public int Age { get; set; }

    // Method
    public void Introduce()
    {
        Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
    }
}

class Program
{
    static void Main()
    {
        // Creating objects
        Person firstPerson = new Person();
        firstPerson.Name = "Alice";
        firstPerson.Age = 25;

        Person secondPerson = new Person();
        secondPerson.Name = "Bob";
        secondPerson.Age = 30;

        Person thirdPerson = new Person();
        thirdPerson.Name = "Charlie";
        thirdPerson.Age = 35;

        // Calling method
        firstPerson.Introduce();
        secondPerson.Introduce();
        thirdPerson.Introduce();
    }
}