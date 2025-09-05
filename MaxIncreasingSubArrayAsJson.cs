using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class Program
{
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return "[]";

        var subsequences = new List<List<int>>();
        var current = new List<int>();

        foreach (var number in numbers)
        {
            if (current.Count == 0 || number > current.Last())
            {
                current.Add(number);
            }
            else
            {
                subsequences.Add(new List<int>(current));
                current = new List<int> { number };
            }
        }

        if (current.Count > 0)
            subsequences.Add(current);

        var best = subsequences
            .OrderByDescending(seq => seq.Sum())
            .FirstOrDefault() ?? new List<int>();

        return JsonSerializer.Serialize(best);
    }

 
    public static void Main()
    {
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int>{1,2,3,1,2}));   
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int>{2,5,4,3,2,1}));
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int>{1,2,2,3}));     
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int>{1,3,5,4,7,8,2})); 
        Console.WriteLine(MaxIncreasingSubarrayAsJson(new List<int>()));            
    }
}