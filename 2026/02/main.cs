// Returns an array of waypoints (path).
char[] readInput(string fileName)
{

    String filePath = Path.Combine(Environment.CurrentDirectory, fileName);

    System.Console.WriteLine($"Reading input from: {filePath}");

    if (!File.Exists(filePath))
    {
        throw new FileNotFoundException($"The file at {fileName} was not found.");
    }

    return File.ReadAllText(filePath).Trim().ToCharArray();
}


// Finds the travel distance from the current waypoint to the next waypoint in the path.
int findTravelDistance(char currentWaypoint, char nextWaypoint, char[] path)
{

    char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

    // Find the index of the next waypoint in the waypoints array
    int nextWaypointIndex = Array.IndexOf(waypoints, nextWaypoint);
    int currentWaypointIndex = Array.IndexOf(waypoints, currentWaypoint);


    // Get the distance to the next waypoint in the waypoints array
    // Handle full-circle travel when both waypoints are the same
    int distance = (nextWaypointIndex - currentWaypointIndex + waypoints.Length) % waypoints.Length;
    if (distance == 0)
    {
        distance = waypoints.Length;
    }


    return distance;
}
// Travels the path from the starting postition, calculating the distance.
int travel(int startPosition, char[] path)
{
    int distance = 0;
    int currentPosition = startPosition;
    char currentWaypoint = 'r';

    while (currentPosition < path.Length)
    {

        char nextWaypoint = path[currentPosition];

        Console.WriteLine($"Current Waypoint: {currentWaypoint}, Next Waypoint: {nextWaypoint}");

        int travelDistance = findTravelDistance(currentWaypoint, nextWaypoint, path);
        distance += travelDistance;

        Console.WriteLine($"Traveling from {currentWaypoint} to {nextWaypoint}, Distance: {travelDistance}, Total Distance: {distance}");

        currentWaypoint = path[currentPosition];
        currentPosition++;
    }

    return distance;
}

// Travel greedily: at each step, use the best waypoint current Waypoint.
int travelMaxGreedy(char[] program, char startWaypoint)
{
    List<char> remaining = program.ToList();
    int distance = 0;
    char currentWaypoint = startWaypoint;

    while (remaining.Count > 0)
    {
        char best = remaining.MaxBy(wp => findTravelDistance(currentWaypoint, wp, program));

        distance += findTravelDistance(currentWaypoint, best, program);

        remaining.Remove(best);

        currentWaypoint = best;
    }

    return distance;
}

void solvePart1(String inputFile)
{
    Console.WriteLine($"Solving Part 1 for input file: {inputFile}");
    char[] program = readInput(inputFile);

    program.ToList().ForEach(i => Console.Write(i.ToString()));

    Console.WriteLine();

    int distance = travel(0, program);

    Console.WriteLine($"Total distance traveled: {distance}");
    Console.WriteLine("");


}

void solvePart2(String inputFile)
{
    Console.WriteLine($"Solving Part 2 for input file: {inputFile}");
    char[] program = readInput(inputFile);

    program.ToList().ForEach(i => Console.Write(i.ToString()));

    Console.WriteLine();

    int distance = travelMaxGreedy(program, 'r');

    Console.WriteLine($"Max distance: {distance}");
    Console.WriteLine("");


}



solvePart1("2026/02/input1.txt");
solvePart1("2026/02/input2.txt");

solvePart2("2026/02/input1.txt");
solvePart2("2026/02/input2.txt");







