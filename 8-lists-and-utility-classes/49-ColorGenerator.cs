// Color Generator 🎨
// Codédex

using System;

class ColorGenerator
{
  static void Main()
  {
    Random random = new Random();

    int red = random.Next(0, 256);
    int green = random.Next(0, 256);
    int blue = random.Next(0, 256);

    Console.WriteLine("RGB: " + red + ", " + green + ", " + blue);
  }
}