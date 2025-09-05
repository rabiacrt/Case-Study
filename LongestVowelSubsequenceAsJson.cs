using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class Program
{
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
            return "[]";

        var vowels = "aeiouAEIOU";

        var result = words.Select(word =>
        {
            string longest = "";
            string current = "";

            foreach (var ch in word)
            {
                if (vowels.Contains(ch))
                {
                    current += ch;
                    if (current.Length > longest.Length)
                        longest = current;
                }
                else
                {
                    current = "";
                }
            }

            return new
            {
                word,
                sequence = longest,
                length = longest.Length
            };
        }).ToList();

        return JsonSerializer.Serialize(result);
    }

    public static void Main()
    {
        var inputs = new List<List<string>>
        {
            new List<string> { "aeiou", "bcd", "aaa" },
            new List<string> { "miscellaneous", "queue", "sky", "cooperative" },
            new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" },
            new List<string> { "algorithm", "education", "idea", "strength" },
            new List<string> { }
        };

        foreach (var input in inputs)
        {
            Console.WriteLine(LongestVowelSubsequenceAsJson(input));
        }
    }
}