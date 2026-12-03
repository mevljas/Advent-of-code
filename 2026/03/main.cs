#!/usr/bin/env dotnet
#:include Position.cs

// Returns an array of waypoints (path).
char[][] readInput(string fileName)
{

    String filePath = Path.Combine(Environment.CurrentDirectory, fileName);

    System.Console.WriteLine($"Reading input from: {filePath}");

    if (!File.Exists(filePath))
    {
        throw new FileNotFoundException($"The file at {fileName} was not found.");
    }

    var lines = File.ReadLines(fileName);
    var result = new List<char[]>();

    foreach (var line in lines)
    {
        result.Add(line.Trim().ToCharArray());
    }

    return result.ToArray();
}

void printForest(char[][] forest)
{
    foreach (var row in forest)
    {
        Console.WriteLine(new string(row));
    }
}

bool isSquare(char[][] forest, int width, int height, Position p0, Position p1)
{

    return '#' == forest[p0.y][p0.x] && '#' == forest[p0.y][p1.x] && '#' == forest[p1.y][p0.x] && '#' == forest[p1.y][p1.x];
}



int countSquares(char[][] forest, int forestWidth, int forestHeight, Position p0, Position p1, HashSet<(int, int, int, int)> visited)
{
    // there must be at least 1 difference in x and y to form a square
    if (p1.x - p0.x < 1 || p1.y - p0.y < 1)
    {
        return 0;
    }


    if (p1.x >= forestWidth || p1.y >= forestHeight)
    {
        return 0;
    }

    if (!visited.Add((p0.x, p0.y, p1.x, p1.y)))
    {
        return 0;
    }

    int count = 0;


    // Check the current square
    if (isSquare(forest, forestWidth, forestHeight, p0, p1))
    {
        // Console.WriteLine($"Found square at: ({p0.x}, {p0.y}) to ({p1.x}, {p1.y})");
        count = 1;
    }


    // search all directions for squares
    count += countSquares(forest, forestWidth, forestHeight, new Position(p0.x, p0.y), new Position(p1.x + 1, p1.y + 1), visited);
    count += countSquares(forest, forestWidth, forestHeight, new Position(p0.x + 1, p0.y), new Position(p1.x + 1, p1.y), visited);
    count += countSquares(forest, forestWidth, forestHeight, new Position(p0.x, p0.y + 1), new Position(p1.x, p1.y + 1), visited);


    return count;

}




void solvePart1(String inputFile)
{
    Console.WriteLine($"Solving Part 1 for input file: {inputFile}");


    var forest = readInput(inputFile);

    printForest(forest);

    int forestWidth = forest[0].Length;
    int forestHeight = forest.Length;

    int totalSquares = countSquares(forest, forestWidth, forestHeight, new Position(0, 0), new Position(1, 1), new HashSet<(int, int, int, int)>());

    Console.WriteLine($"Total squares found: {totalSquares}");


    Console.WriteLine("");


}





solvePart1("2026/03/input1.txt");
solvePart1("2026/03/input2.txt");
solvePart1("2026/03/input3.txt");
solvePart1("2026/03/input4.txt");
solvePart1("2026/03/input5.txt");
solvePart1("2026/03/input6.txt");
solvePart1("2026/03/input7.txt");
solvePart1("2026/03/input8.txt");
solvePart1("2026/03/input9.txt");
solvePart1("2026/03/input10.txt");
solvePart1("2026/03/input11.txt");