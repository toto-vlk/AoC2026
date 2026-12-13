using System.ComponentModel.DataAnnotations;

//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-10\\input1.txt";
const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-10\\input.txt";

var input = File.ReadLines(inputFile).ToArray();
var inputGrid = input.Select(line => line.ToCharArray()).ToArray();

var groups = input.Aggregate(new List<List<string>> { new() }, (acc, line) =>
{
    if (line.Length == 0) acc.Add([]); else acc[^1].Add(line);
    return acc;
});

Console.WriteLine($"Part 1: {groups.Aggregate(1L, (acc, g) => acc * ShelterRobots(g.Select(line => line.ToCharArray()).ToArray()))}");

Int64 ShelterRobots(char[][] grid)
{
    var robots = grid.SelectMany((r, i) => r.Select((p, j) => (p, i, j)).Where(x => x.p == '@').Select(x => (x.i, x.j))).ToList();
    var shelters = grid.SelectMany((r, i) => r.Select((p, j) => (p, i, j)).Where(x => x.p == 'S').Select(x => (x.i, x.j))).ToArray();

    var map = grid.Select(r => r.Select(p => p == '#' ? (Length: -2, Path: "") : (Length: -1, Path: "")).ToArray()).ToArray();

    robots.ForEach(robot => map[robot.i][robot.j] = (0, ""));
    var i = 1;
    var newmap = map.Select(r => r.Select(p => p).ToArray()).ToArray();
    while (map.SelectMany(r => r).Any(x => x.Length == -1))
    {
        for (var r = 0; r < map.Length; r++)
        {
            for (var c = 0; c < map[r].Length; c++)
            {
                if (map[r][c].Length == -1)
                {
                    var neigbours = new List<(int Length, string Path)>() { 
                        (map[r - 1][c].Length, map[r - 1][c].Path + "D"),
                        (map[r + 1][c].Length, map[r + 1][c].Path + "U"),
                        (map[r][c - 1].Length, map[r][c - 1].Path + "R"),
                        (map[r][c + 1].Length, map[r][c + 1].Path + "L"),
                    };
                    var goodNeighbour = neigbours.Where(n => n.Length >= 0).OrderBy(n => n.Length).FirstOrDefault();
                    if (goodNeighbour.Path is not null)
                    {
                        newmap[r][c] = (goodNeighbour.Length + 1, goodNeighbour.Path);
                    }
                }
            }
        }
        map = newmap;
        i++;
    }
    return shelters.Sum(s => map[s.i][s.j].Length);
}