using System.ComponentModel.DataAnnotations;
using System.Text;

var downLink = "|F7".ToList();
var upLink = "|LJ".ToList();
var leftLink = "-J7".ToList();
var rightLink = "-LF".ToList();

var needsUp = downLink;
var needsDown = upLink;
var needsLeft = rightLink;
var needsRight = leftLink;

var excludesUp = "#-LJ".ToList();
var excludesDown = "#-F7".ToList();
var excludesLeft = "#|J7".ToList();
var excludesRight = "#|LF".ToList();

const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-09\\input1.txt";
//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-09\\input.txt";

var input = File.ReadLines(inputFile).ToArray();
var inputGrid = input.Select(line => line.ToCharArray()).ToArray();

var damaged = inputGrid.Sum(line => line.Count(c => c == '.'));
FillUpGrid(inputGrid, out var guessList);
var damagedAft = inputGrid.Sum(line => line.Count(c => c == '.'));
//outer: while (true)
//{
//    for (int i = 0; i < input.Length; i++)
//    {
//        for (int j = 0; j < input[i].Length; j++)
//        {
//            if (input[i][j] == '.')
//                if (GetGuess(inputGrid, i,j, out var guesses) && guesses != null)
//                    guessList.Add(guesses);
//        }
//    }
//    var count = inputGrid.Sum(line => line.Count(c => c == '.'));
//    if (damaged == count) break outer;
//    damaged = count;
//}

inputGrid.ToList().ForEach(line => Console.WriteLine(new string(line)));

Dictionary<char, int> printTimes = new Dictionary<char, int>()
{
    { '|', 2},
    { '-', 3},
    { 'F', 5},
    { '7', 7},
    { 'L', 11},
    { 'J', 13}
};

Console.WriteLine($"Cost: {CalculateCost(inputGrid)}");

foreach (var item in guessList)
{
    if (Experiment(inputGrid, item.Key.i, item.Key.j, item.Value))
    {
        Console.WriteLine($"Cost: {CalculateCost(inputGrid)}");
    }
}


Int64 CalculateCost(char[][] grid)
{
    Int64 cost = 0;

    for (int i = 0; i < grid.Length; i++)
    {
        for (int j = 0; j < grid[i].Length; j++)
        {
            if (printTimes.ContainsKey(grid[i][j]))
            {
                cost += (1 + i + j * 1000) * printTimes[grid[i][j]];
            }
        }
    }

    return cost;
}

bool TestBoard(char[][] grid)
{
    int[][] linkBoard = grid.Select(l => l.Select(p => p == '#' ? 1 : 0).ToArray()).ToArray();
    linkBoard[0][0] = 1;

    var insiders = linkBoard.Sum(l => l.Sum());
    while (true)
    {
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (linkBoard[i][j] == 1)
                {
                    switch (grid[i][j])
                    {
                        case '|':
                            linkBoard[i - 1][j] = 1;
                            linkBoard[i + 1][j] = 1;
                            break;
                        case '-':
                            linkBoard[i][j - 1] = 1;
                            linkBoard[i][j + 1] = 1;
                            break;
                        case 'F':
                            linkBoard[i][j + 1] = 1;
                            linkBoard[i + 1][j] = 1;
                            break;
                        case '7':
                            linkBoard[i][j - 1] = 1;
                            linkBoard[i + 1][j] = 1;
                            break;
                        case 'L':
                            linkBoard[i - 1][j] = 1;
                            linkBoard[i][j + 1] = 1;
                            break;
                        case 'J':
                            linkBoard[i - 1][j] = 1;
                            linkBoard[i][j - 1] = 1;
                            break;
                    }
                }
            }
        }
        var count = linkBoard.Sum(l => l.Sum());
        if (count == insiders) break;
        insiders = count;
    }
    return insiders == linkBoard.Length * linkBoard[0].Length;
}

bool FillUpGrid(char[][] grid, out Dictionary<(int i, int j), string> guessList)
{
    guessList = new Dictionary<(int i, int j), string>();

    var damaged = grid.Sum(line => line.Count(c => c == '.'));
outer: while (true)
    {
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == '.')
                    if (!GetGuess(grid, i, j, out var guess))
                    {
                        return false;
                    }
                    else
                    {
                        if (guess != null)
                        {
                            if (guessList.TryGetValue((i, j), out var existingGuess))
                            {
                                guessList[(i, j)] = new string(existingGuess.Intersect(guess).ToArray());
                            }
                            else
                            {
                                guessList[(i, j)] = guess;
                            }
                        }
                        else
                        {
                            guessList[(i, j)] = "";
                        }
                    }
            }
        }
        var count = grid.Sum(line => line.Count(c => c == '.'));
        if (damaged == count) break outer;
        damaged = count;
    }
    guessList = guessList.Where(kv => kv.Value != null && kv.Value.Length > 0).ToDictionary(kv => kv.Key, kv => kv.Value);
    return true;
}

bool Experiment(char[][] grid, int i, int j, string guess)
{
    foreach (var g in guess)
    {
        var experimentGrid = grid.Select(r => r.ToArray()).ToArray();
        experimentGrid[i][j] = g;
        var succ = FillUpGrid(experimentGrid, out var newGuesses);
        if (!succ) return false;
        if (newGuesses.Count == 0)
        {
            Console.WriteLine($"Experiment {i}, {j}, {g}");
            experimentGrid.ToList().ForEach(line => Console.WriteLine(new string(line)));
            if (TestBoard(experimentGrid))
            {
                Console.WriteLine($"Cost: {CalculateCost(experimentGrid)}");
                return true;
            }
        }
    }
    return false;
}

bool GetGuess(char[][] grid, int i, int j, out string? guess)
{
    guess = default;
    var current = grid[i][j];
    var left = j > 0 ? grid[i][j - 1] : '#';
    var right = j < grid[i].Length - 1 ? grid[i][j + 1] : '#';
    var up = i > 0 ? grid[i - 1][j] : '#';
    var down = i < grid.Length - 1 ? grid[i + 1][j] : '#';
    var possible = "|-F7LJ".ToList();

    if (excludesUp.Contains(up)) possible = possible.Except(upLink).ToList();
    if (needsUp.Contains(up)) possible = possible.Intersect(upLink).ToList();
    if (excludesDown.Contains(down)) possible = possible.Except(downLink).ToList();
    if (needsDown.Contains(down)) possible = possible.Intersect(downLink).ToList();
    if (excludesLeft.Contains(left)) possible = possible.Except(leftLink).ToList();
    if (needsLeft.Contains(left)) possible = possible.Intersect(leftLink).ToList();
    if (excludesRight.Contains(right)) possible = possible.Except(rightLink).ToList();
    if (needsRight.Contains(right)) possible = possible.Intersect(rightLink).ToList();

    if (possible.Count == 0) return false;
    if (possible.Count == 1)
    {
        grid[i][j] = possible.First();
        //Console.WriteLine($"[{i},{j}] {current} => {possible.First()}");
        return true;
    }
    guess = new string(possible.ToArray());
    return true;
}

//void Guess(int i, int j)
//{
//    var current = input[i][j];
//    var left = j > 0 ? input[i][j - 1] : '#';
//    var right = j < input[i].Length - 1 ? input[i][j + 1] : '#';
//    var up = i > 0 ? input[i - 1][j] : '#';
//    var down = i < input.Length - 1 ? input[i + 1][j] : '#';
//    var possible = "|-F7LJ".ToList();

//    if (excludesUp.Contains(up)) possible = possible.Except(upLink).ToList();
//    if (needsUp.Contains(up)) possible = possible.Intersect(upLink).ToList();
//    if (excludesDown.Contains(down)) possible = possible.Except(downLink).ToList();
//    if (needsDown.Contains(down)) possible = possible.Intersect(downLink).ToList();
//    if (excludesLeft.Contains(left)) possible = possible.Except(leftLink).ToList();
//    if (needsLeft.Contains(left)) possible = possible.Intersect(leftLink).ToList();
//    if (excludesRight.Contains(right)) possible = possible.Except(rightLink).ToList();
//    if (needsRight.Contains(right)) possible = possible.Intersect(rightLink).ToList();

//    if (possible.Count == 1)
//    {
//        var x = new StringBuilder(input[i]);
//        x[j] = possible.First();
//        input[i] = x.ToString();
//        Console.WriteLine($"[{i},{j}] {current} => {possible.First()}");
//    }
//}


enum LinkType
{ Block, Free, UpLink, DownLink, LeftLink, RightLink }
