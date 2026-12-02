using System.Runtime.InteropServices;
using System.Text;

namespace AdventOfCode.Year2026;

public class Day02 : BaseSolver
{
    public override int Year => 2026;

    public override int Day => 2;

//waypoints
//red (r)
//orange (o)
//yellow (y),
//green (g),
//blue (b),
//and violet (v)
    string Solve(string program)
    {
        int current = 0;
        int distanceTraveled = 0;
        char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
        int waypointsLength = waypoints.Length;

        for (int i = 0; i < program.Length; i++)
        {
            char nextPoint = program[i];

            var indexOfNextPoint = waypoints.IndexOf(nextPoint);

            //we are past OR AT the waypoint for this set
            int posInSet = current % waypointsLength;
            if (indexOfNextPoint <= posInSet)
            {
                //skip to next set
                //by adding how many points to end of set and how many to the point from the start of the next set
                int lengthToEnd = waypointsLength - posInSet;
                int lengthToNextOccur = lengthToEnd + indexOfNextPoint;
                distanceTraveled += lengthToNextOccur;
                current = indexOfNextPoint;
            }
            //we are before  the waypoint for this set
            else
            {
                distanceTraveled += indexOfNextPoint - current;
                current = indexOfNextPoint;
            }
        }

        //int[] waypointsNumbers = waypoints.Select(c => c - 97).ToArray();


        return distanceTraveled.ToString();
    }

    string SolvePart2(Dictionary<char, int> dictionary)
    {
        int current = 0;
        int distanceTraveled = 0;
        char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
        int waypointsLength = waypoints.Length;

        while (dictionary.Count > 0)
        {
            (char key, int length) bestKey = ('a', 0);
            foreach (var kvp in dictionary)
            {
                var indexOfNextPoint = waypoints.IndexOf(kvp.Key);


                int posInSet = current % waypointsLength;
                if (indexOfNextPoint <= posInSet)
                {
                    int lengthToEnd = waypointsLength - posInSet;
                    int lengthToNextOccur = lengthToEnd + indexOfNextPoint;

                    if (lengthToNextOccur > bestKey.length)
                    {
                        bestKey.key = kvp.Key;
                        bestKey.length = lengthToNextOccur;
                    }
                }
                else
                {
                    int lengthToNextOccur = indexOfNextPoint - current;
                    if (lengthToNextOccur > bestKey.length)
                    {
                        bestKey.key = kvp.Key;
                        bestKey.length = lengthToNextOccur;
                    }
                }
            }

            dictionary[bestKey.key] -= 1;
            distanceTraveled += bestKey.length;
            current = (current + bestKey.length) % waypointsLength;
            if (dictionary[bestKey.key] == 0)
                dictionary.Remove(bestKey.key);

            Console.WriteLine($"{bestKey.key} {bestKey.length}");
        }

        return distanceTraveled.ToString();
    }

    string Parse(string[] input)
    {
        return input[0];
    }

    Dictionary<char, int> ParsePart2(string[] input)
    {
        Dictionary<char, int> dictionary = new Dictionary<char, int>();


        foreach (var c in input[0])
        {
            if (!dictionary.TryAdd(c, 1))
                dictionary[c] += 1;
        }

        return dictionary;
    }

    public override string SolvePart1(string[] input) => Solve(Parse(input));

    public override string SolvePart2(string[] input) => SolvePart2(ParsePart2(input));
}

// v prvni castli jsem si nejdriv spletl co je program a co jsou waypoints a prohodil je
// kdyz jsem si tu chybu uvedomil tak jse pochopil ze problem bude v tom ze nechci alokovat pro opakujicich par waypointu
// tak jsem to vyresil pres %
// taky me matlo v zadani veta
// "an instruction of o would cause it to travel a distance of 1 (to the waypoint directly in front of it)"
// pochopil jsem to jako pravidlo ze musi jit na waypoint vzdy za ten ktery hleda jako ze indexOfOccurence +1 ale bylo to myslena jako priklad s o protoze je hned za r tak proto directly in front of it
// zase byl jako vzdy problem s tim ze nevim jak fungujou v c# reference a methody ke kolekcim tak abych mohl kontrolovat jestli neco existuje treba u dictionary a jinak vlozit s tim mi poradil linter
// u druhe casti jsem hned pochopil ze musim pouzit dictionary chyba byla v tom ze jsem pro kazde pismeno vlozil pismeno - 0 aby byly inicializovane a mohl udelat dict[key] +=1
// jenze v solveru to pak u foreach loopu rozbilo lokgiku ze vse co je 0 musi byt removed
// takze jsem musel prijit na to jak vlozit nebo incrementovat nejdriv jsem udelal if Contains +=1 else = 1 a tady uz linter vedel ze mam pouzit tryAdd
// v solveru jsem taky zapomnel ze musim zmenit current po prechodu na dalsi pismeno nenapadlo me to protoze zmenu current jsem musel odstranit pri hledani nejdelsi vzdalenosti ve foreach loopu aby to bylo idempotent
// puvodne jsem si myslel ze to telo loopu musim zkopirovat jeste dolu tak jsem chtel udelat funkci ktera by byla stejna pro loop i pro to dole kde uz zname nejdelsi vzdalenost akorat bych musel nejak udelat aby ta dolni verze zmenila current a ta horni ne
// ale to se mi nelibilo z hlediska perf passovat flag ktery bude v if statementu v hot loopu evaluovan
// nakonec fakt stacilo jen zmenit current dole a bylo to funkcni