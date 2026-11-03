// Banned Words 🚫
// Codédex

using System;
using System.Collections.Generic;

class BannedWords
{
  static void Main()
  {
    string message = "That was a stupid idea!";
    string lowercaseMessage = message.ToLower();

    List<string> bannedWords = new List<string>();

    bannedWords.Add("damn");
    bannedWords.Add("crap");
    bannedWords.Add("wtf");
    bannedWords.Add("moron");
    bannedWords.Add("loser");
    bannedWords.Add("idiot");
    bannedWords.Add("shut up");
    bannedWords.Add("stupid");

    Console.WriteLine("Contains 'damn': " + lowercaseMessage.Contains("damn"));
    Console.WriteLine("Contains 'stupid': " + lowercaseMessage.Contains("stupid"));
    Console.WriteLine("Contains 'shut up': " + lowercaseMessage.Contains("shut up"));
  }
}