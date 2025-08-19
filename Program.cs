using System;


public class Program
{
    public static void Main()
    {
        SortedSet<int> sortedSet = new SortedSet<int> { 4, 2, 5, 1, 3 };


        Console.WriteLine($"Min: {sortedSet.Min}, Max: {sortedSet.Max}"); // Output: Min: 1, Max: 5
    }
}