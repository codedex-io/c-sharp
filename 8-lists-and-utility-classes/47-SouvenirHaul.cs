// Souvenir Haul 🌅
// Codédex

using System;
using System.Collections.Generic;

class SouvenirHaul
{
  static void Main()
  {
    List<string> souvenirs = new List<string>();

    souvenirs.Add("Magnet");
    souvenirs.Add("Snow globe");
    souvenirs.Add("Plushie");
    souvenirs.Add("Sweatshirt");
    souvenirs.Add("Postcard");

    Console.WriteLine(souvenirs[2]);
    Console.WriteLine(souvenirs.Count);

    souvenirs.Remove("Plushie");
    souvenirs.Remove("Sweatshirt");

    Console.WriteLine(souvenirs.Count);
  }
}