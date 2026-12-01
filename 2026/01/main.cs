int[] readInput(string fileName)
{

    String filePath = Path.Combine(Environment.CurrentDirectory, fileName);

    System.Console.WriteLine($"Reading input from: {filePath}");

    if (!File.Exists(filePath))
    {
        throw new FileNotFoundException($"The file at {fileName} was not found.");
    }

    return File.ReadAllText(filePath).Split('\n').Select(int.Parse).ToArray();
}


Dictionary<int, int> countOccurrences(int[] array)
{
    var counts = new Dictionary<int, int>();
    foreach (int value in array)
    {
        if (counts.ContainsKey(value))
        {
            counts[value]++;
        }
        else
        {
            counts[value] = 1;
        }
    }
    return counts;
}

List<int> getSortedOccurrences(Dictionary<int, int> counts, bool ascending = false)
{
    if (ascending)
    {
        return counts.OrderBy(kv => kv.Value).Select(kv => kv.Key).ToList();
    }
    else
    {
        return counts.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).ToList();
    }
}

void solvePart1(String inputFile)
{
    Console.WriteLine($"Solving Part 1 for input file: {inputFile}");
    int[] input1 = readInput(inputFile);

    Dictionary<int, int> count1 = countOccurrences(input1);
    List<int> sortedOccurrences1 = getSortedOccurrences(count1);

    //Console.WriteLine($"Sorted occurrences: [{string.Join(", ", sortedOccurrences1)}]");

    int mul = sortedOccurrences1[0] * sortedOccurrences1[1] * sortedOccurrences1[2];

    Console.WriteLine($"The product of the three most common numbers is: {mul}");
}

void solvePart2(String inputFile)
{
    Console.WriteLine($"Solving Part 2 for input file: {inputFile}");
    int[] input1 = readInput(inputFile);

    Dictionary<int, int> count1 = countOccurrences(input1);
    List<int> sortedOccurrences1 = getSortedOccurrences(count1, true);

    //Console.WriteLine($"Sorted occurrences: [{string.Join(", ", sortedOccurrences1)}]");

    int mul = sortedOccurrences1[0] * sortedOccurrences1[1] * sortedOccurrences1[2];

    Console.WriteLine($"The product of the three least common numbers is: {mul}");
}


solvePart1("2026/01/input1.txt");

solvePart1("2026/01/input2.txt");


solvePart2("2026/01/input1.txt");

solvePart2("2026/01/input2.txt");




