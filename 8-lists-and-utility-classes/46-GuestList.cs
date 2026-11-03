// Guest List 🐩
// Codédex

using System;
using System.Collections.Generic;

class GuestList
{
  static void Main()
  {
    List<string> dogs = new List<string>();

    dogs.Add("Biscuit");
    dogs.Add("Pickles");
    dogs.Add("Waffles");
    dogs.Add("Peanut");

    Console.WriteLine(dogs[3]);
  }
}