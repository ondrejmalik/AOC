namespace AdventOfCode.Year2026;

public class Day03 : BaseSolver
{
    public override int Year => 2026;
    public override int Day => 3;

    List<List<int>> Parse(string[] input)
    {
        List<List<int>> treesOnRow = [];
        int width = input[0].Length;
        int height = input.Length;

        for (int y = 0; y < height; y++)
        {
            treesOnRow.Add([]);
            for (var x = 0; x < width; x++)
            {
                if (input[y][x] == '#')
                    treesOnRow[y].Add(x);
            }
        }

        return treesOnRow;
    }

    public string Solve(List<List<int>> treesOnRow)
    {
        int squares = 0;
        for (int y = 0; y < treesOnRow.Count; y++)
        {
            for (int xIndex = 0; xIndex < treesOnRow[y].Count; xIndex++)
            {
                for (int otherXIndex = xIndex + 1; otherXIndex < treesOnRow[y].Count; otherXIndex++)
                {
                    int x = treesOnRow[y][xIndex];
                    int otherX = treesOnRow[y][otherXIndex];

                    int dist = otherX - x;
                    //does bottom left corner exist?
                    int botLeftY = y + dist;
                    int botLeftX = x;

                    int botRightY = y + dist;
                    int botRightX = otherX;


                    if (botLeftY < treesOnRow.Count && botRightY < treesOnRow.Count &&
                        treesOnRow[botLeftY].Contains(botLeftX) &&
                        treesOnRow[botRightY].Contains(botRightX))
                        squares++;
                }
            }
        }


        return squares.ToString();
    }

    public string SolvePart2(List<List<int>> treesOnRow)
    {
        int squares = 0;
        for (int yIndex = 0; yIndex < treesOnRow.Count; yIndex++)
        {
            for (int xIndex = 0; xIndex < treesOnRow[yIndex].Count; xIndex++)
            {
                for (int otherYIndex = yIndex; otherYIndex < treesOnRow.Count; otherYIndex++)
                {
                    for (int otherXIndex = 0; otherXIndex < treesOnRow[otherYIndex].Count; otherXIndex++)
                    {
                        if (otherYIndex == yIndex && otherXIndex <= xIndex)
                            continue;


                        int x = treesOnRow[yIndex][xIndex];
                        int otherX = treesOnRow[otherYIndex][otherXIndex];

                        if (otherX <= x)
                            continue;

                        int distX = otherX - x;
                        int distY = otherYIndex - yIndex;
                        //does bottom left corner exist?
                        int botLeftY = yIndex + distX;
                        int botLeftX = x - distY;

                        int botRightY = otherYIndex + distX;
                        int botRightX = otherX - distY;


                        if (botLeftY < treesOnRow.Count && botRightY < treesOnRow.Count &&
                            treesOnRow[botLeftY].Contains(botLeftX) &&
                            treesOnRow[botRightY].Contains(botRightX))
                            squares++;
                    }
                }
            }
        }


        return squares.ToString();
    }

    public override string SolvePart1(string[] input) => Solve(Parse(input));


    public override string SolvePart2(string[] input) => SolvePart2(Parse(input));
}

// prvni cast byla lehka ale rikam si ze uz si musim pro tyhle zadani udelat grid knihovnu zatim me napada GetOrDefault aby to nehazelo chybu a operation overloading treba jeste neco vymyslim
// Jediny co jsem tak premyslel jestli pouzit Primo string[] nebo array[,] nebo List<list> nebo dictionary s y jako klic nakonec jsem vzal List<List<int>> 
// problem byl s timhle pristupem jen v tom ze jsem si pletl u vnitrniho listu index a hodnotu protoze se do listu davaji jen x kde je strom
// druha cast byla mnohem slozitejsi
// ze zacatku me matlo jestli otocene ctverce mam generovat nebo hledat kdyz najdu druhy bod nakonec jsem skoncil u O(n^4) a jeste k tomu s dvema Contains coz je kazdy O(n) kde hledam pary vsech hornich hran a k nim rotace pres distX a distY
// u toho mi pomohlo si to namalovat a programovat podle obrazku napriklad ze pravy spodni bod je otherX - distY coz by bez obrazku bylo neintuitivni.
// dalsi problem byl ze vznikaly duplicity protoze jsem pouzil < misto <= u otherX <= x a ten samy ctverec se tam cpal 2 krat protoze kdyz je strom primo pod nim tak je chycen uz hned pri puvodni verzi z prvni casti kterou druha taky obsahuje hned jako prvni krok - tedy bez otoceni
// u druhe casti jsem si taky musel uvedomit ze se otaci jem po smeru hodinovych rucicek a nemusim otacet i naopak