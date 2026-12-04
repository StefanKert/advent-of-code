var inputFile = Path.Combine(AppContext.BaseDirectory, args.Length > 0 ? args[0] : "input.txt");
var input = File.ReadAllLines(inputFile).ToList();

// Part 1
Console.WriteLine($"Part 1: {SolvePart1(input)}");

// Part 2
Console.WriteLine($"Part 2: {SolvePart2(input)}");


static long SolvePart1(List<string> input)
{
    return 0;
}

static long SolvePart2(List<string> input)
{
    return 0;
}
