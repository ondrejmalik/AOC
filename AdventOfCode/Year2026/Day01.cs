using System.Collections;
using System.Collections.Immutable;
using System.Globalization;

namespace AdventOfCode.Year2026;

public class Day01 : BaseSolver
{
    public override int Year => 2026;
    public override int Day => 1;

    Dictionary<int, int> Parse(string[] input)
    {
        Dictionary<int, int> dictionary = new Dictionary<int, int>();

        foreach (var line in input)
        {
            var keyNumber = int.Parse(line);

            dictionary.TryGetValue(keyNumber, out var valueNumber);
            dictionary[keyNumber] = valueNumber + 1;
        }

        return dictionary;
    }

    string Solve(Dictionary<int, int> dictionary)
    {
        int product = 1;
        foreach (var kvp in dictionary.OrderByDescending(pair => pair.Value).Take(3))
        {
            product *= kvp.Key;
            Console.WriteLine($"{kvp.Key} {kvp.Value}");
        }

        return product.ToString();
    }

    string SolvePart2(Dictionary<int, int> dictionary)
    {
        int product = 1;
        foreach (var kvp in dictionary.OrderBy(pair => pair.Value).Take(3))
        {
            product *= kvp.Key;
            Console.WriteLine($"{kvp.Key} {kvp.Value}");
        }

        return product.ToString();
    }

    public override string SolvePart1(string[] input) => Solve(Parse(input));

    public override string SolvePart2(string[] input) => SolvePart2(Parse(input));
}
// Zasekl jsem se jen na nazvu funkce OrderBy myslel jsem si ze se jmenuje SortBy - zjevne se dotnet team inpiroval SQL vic nez funkcnimi jazyky jmenama
// Pak jsem taky zapomnel rozdelit problem na Parse() a Solve()