// Dream Job 👩‍🚀
// Codédex

using System;

class DreamJob
{
    public string title;
    public int salary;
}

class Program
{
    static void Main()
    {
        Job dreamJob = new Job();
        dreamJob.title = "Pop Star";
        dreamJob.salary = 100000;

        Console.WriteLine(dreamJob.title);
        Console.WriteLine(dreamJob.salary);
    }
}
