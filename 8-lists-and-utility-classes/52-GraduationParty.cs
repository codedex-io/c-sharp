// Graduation Party 🎓
// Codédex

using System;
using System.Collections.Generic;

class GraduationParty
{
  static void Main()
  {
    Console.WriteLine("o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o");
    Console.WriteLine("|                                                     |");
    Console.WriteLine("|             Y O U   A R E   I N V I T E D           |");
    Console.WriteLine("|                     T O   A                         |");
    Console.WriteLine("|                                                     |");
    Console.WriteLine("|    ______     _____ _    _          _____  _____    |");
    Console.WriteLine("|   /  _____|   / _____| |  | |   /\\   |  __ \\|  __ \\  |");
    Console.WriteLine("|  |  /       | (____ | |__| |  /  \\  | |__) | |__) | |");
    Console.WriteLine("|  |  |        \\____ \\|  __  | / /\\ \\ |  _  /|  ___/   |");
    Console.WriteLine("|  |  \\____    ____) | |  | |/ ____ \\| | \\ \\| |       |");
    Console.WriteLine("|   \\_____|   |_____/|_|  |_/_/    \\_\\_|  \\_\\_|       |");
    Console.WriteLine("|                                                     |");
    Console.WriteLine("|         G R A D U A T I O N   P A R T Y             |");
    Console.WriteLine("|                                                     |");
    Console.WriteLine("o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o*o");
    Console.WriteLine();
    Console.WriteLine("                   {   }   {   }");
    Console.WriteLine("                  _|_ _|_ _|_ _|_");
    Console.WriteLine();
    Console.WriteLine("                 |               |");
    Console.WriteLine("                 |  0 or 1 == 1  |");
    Console.WriteLine("                 |_______________|");
    Console.WriteLine("                 |               |");
    Console.WriteLine("                 |  HELLO WORLD! |");
    Console.WriteLine("                 |_______________|");
    Console.WriteLine();

    // Create a guest list
    List<string> guests = new List<string>();

    guests.Add("Maya");
    guests.Add("Alex");
    guests.Add("Jordan");
    guests.Add("Sam");
    guests.Add("Taylor");
    guests.Add("Riley");

    // Remove a guest who can't attend
    guests.Remove("Riley");

    // Print guest information
    Console.WriteLine("Guests attending: " + guests.Count);
    Console.WriteLine("First guest: " + guests[0]);

    // Generate a lucky ticket number
    Random random = new Random();
    int ticket = random.Next(1, 101);

    Console.WriteLine();
    Console.WriteLine("Lucky ticket: " + ticket);

    // Check whether a mistakenly added guest is on the list
    Console.WriteLine();
    Console.WriteLine("Does the guest list contain Casey?");
    Console.WriteLine(guests.Contains("Casey"));

    // Compare the number of desserts and drinks
    int desserts = 8;
    int drinks = 12;
    int moreItems = Math.Max(desserts, drinks);

    Console.WriteLine();
    Console.WriteLine("Desserts: " + desserts);
    Console.WriteLine("Drinks: " + drinks);
    Console.WriteLine("More items: " + moreItems);

    // Print a celebratory message
    Console.WriteLine();
    Console.WriteLine("YOU DID IT!".ToUpper());
    Console.WriteLine("Happy graduation, C# coder!");
    Console.WriteLine("========================================");
  }
}