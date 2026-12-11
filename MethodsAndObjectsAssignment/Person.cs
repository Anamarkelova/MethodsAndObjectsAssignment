
using System;

namespace MethodsAndObjectsAssignment
{
    public class Person
    {
        // Store the person's first and last names.
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";

        // Display the full name without returning a value.
        public void SayName()
        {
            Console.WriteLine($"Name: {FirstName} {LastName}");
        }
    }
}
