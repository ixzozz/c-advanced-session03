using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Exercise 1: Student Grade Manager
        // 1
        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

        // 2
        Console.WriteLine(string.Join(", ", grades));
        Console.WriteLine($"Count: {grades.Count}");
        Console.WriteLine($"First: {grades[0]}, Last: {grades[grades.Count - 1]}");

        // 3
        grades.Sort();
        Console.WriteLine(string.Join(", ", grades));

        // 4
        int firstAbove90 = grades.Find(g => g > 90);
        Console.WriteLine(firstAbove90);

        // 5
        List<int> failingGrades = grades.FindAll(g => g < 75);
        Console.WriteLine(string.Join(", ", failingGrades));

        // 6
        grades.RemoveAll(g => g < 75);

        // 7
        bool has100 = grades.Contains(100);
        Console.WriteLine(has100);

        // 8
        List<string> gradeStrings = grades.ConvertAll(g => $"Grade: {g}");
        Console.WriteLine(string.Join(", ", gradeStrings));

        // Exercise 2: Leaderboard
        // 1
        SortedList<int, string> leaderboard = new SortedList<int, string>();
        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");

        // 2
        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"{entry.Key} = {entry.Value}");
        }

        // 3
        Console.WriteLine($"First Key: {leaderboard.Keys[0]}, First Value: {leaderboard.Values[0]}");

        // 4
        Console.WriteLine(leaderboard.ContainsKey(500));

        // 5
        if (leaderboard.TryGetValue(999, out var player))
            Console.WriteLine(player);
        else
            Console.WriteLine("Not Found");

        // 6
        leaderboard.Remove(200);
        foreach (var entry in leaderboard)
        {
            Console.WriteLine($"{entry.Key} = {entry.Value}");
        }

        // Exercise 3: Phone Book
        // 1
        Dictionary<string, string> phoneBook = new Dictionary<string, string>
        {
            { "Ahmed", "01011111111" },
            { "Sara", "01022222222" },
            { "Ali", "01033333333" },
            { "Mona", "01044444444" }
        };

        // 2
        phoneBook["Omar"] = "01055555555";

        // 3
        try
        {
            phoneBook.Add("Ahmed", "01099999999");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        // 4
        bool added = phoneBook.TryAdd("Ahmed", "01099999999");
        Console.WriteLine(added);

        // 5
        bool exists = phoneBook.ContainsKey("Youssef");
        Console.WriteLine(exists);

        // 6
        string result = phoneBook.GetValueOrDefault("Youssef", "Not Found");
        Console.WriteLine(result);

        // 7
        Console.WriteLine(string.Join(", ", phoneBook.Keys));
        Console.WriteLine(string.Join(", ", phoneBook.Values));

        // Exercise 4: Unique Email Validator
        // 1
        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 2
        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");

        // 3
        Console.WriteLine(emails.Count);

        // 4
        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

        // 5
        HashSet<int> unionSet = new HashSet<int>(setA);
        unionSet.UnionWith(setB);
        Console.WriteLine("UnionWith: " + string.Join(", ", unionSet));

        HashSet<int> intersectSet = new HashSet<int>(setA);
        intersectSet.IntersectWith(setB);
        Console.WriteLine("IntersectWith: " + string.Join(", ", intersectSet));

        HashSet<int> exceptSet = new HashSet<int>(setA);
        exceptSet.ExceptWith(setB);
        Console.WriteLine("ExceptWith: " + string.Join(", ", exceptSet));

        // 6
        HashSet<int> subSet = new HashSet<int> { 1, 2 };
        Console.WriteLine(subSet.IsSubsetOf(setA));
    }
}
