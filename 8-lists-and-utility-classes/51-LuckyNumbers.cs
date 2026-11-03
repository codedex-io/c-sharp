// Lucky Numbers 🔢
// Codédex

using System;

class LuckyNumbers
{
  static void Main()
  {
    string amount = "     WIN UP TO $1,500,000!     ";

    string cleanedAmount = amount.Trim();
    string updatedAmount = cleanedAmount.Replace("$1,500,000", "$2,400,000");

    string winners = "Alex, Jordan, Sam";
    string[] winnerNames = winners.Split(", ");

    Console.WriteLine(updatedAmount);
    Console.WriteLine("Winners:");

    Console.WriteLine(winnerNames[0]);
    Console.WriteLine(winnerNames[1]);
    Console.WriteLine(winnerNames[2]);
  }
}