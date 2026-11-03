// Hot Ones 🥵
// Codédex

using System;
using System.Collections.Generic;

class HotOnes
{
  static void Main()
  {
    List<int> sauceRatings = new List<int> { 10000, 23000, 50000, 100000, 135600, 250000, 500000, 693000, 1000000, 2000000 };

    int highest = sauceRatings[0];
    int lowest = sauceRatings[0];

    foreach (int rating in sauceRatings)
    {
      highest = Math.Max(highest, rating);
      lowest = Math.Min(lowest, rating);
    }

    Console.WriteLine($"Hottest sauce: {highest} SHU");
    Console.WriteLine($"Mildest sauce: {lowest} SHU");
  }
}