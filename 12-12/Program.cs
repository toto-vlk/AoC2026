const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-12\\input1.txt";
//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-12\\input.txt";

var input = File.ReadAllText(inputFile)
    .ReplaceLineEndings("|")
    .Split("|||", StringSplitOptions.RemoveEmptyEntries)
    .Select(r => MakeRoom(r));

foreach (var line in input)
{

}

Room MakeRoom(string s)
{
    var parts = s.Split("||", StringSplitOptions.RemoveEmptyEntries);
    var mundane = parts[2].Split('|').Select(r => r.ToCharArray()).ToArray();

    return new Room { 
        Name = parts[0].Split()[1][1],
        Recursive = parts[1].Split('|').Select(r => r.ToCharArray()).ToArray(),
        Mundane = parts[2].Split('|').Select(r => r.ToCharArray()).ToArray()
    };
}

enum Directions { Up, Down, Left, Right }
class Room
{
    public char Name { get; set; }
    public char[][] Mundane { get; set; }
    public char[][] Recursive { get; set; }
    public Dictionary<(Directions, Directions), int> MundaneCrossings { get; } = new Dictionary<(Directions, Directions), int>();

    record Dist(int up, int down, int left, int right);
    public void CalculateMundaneCrossings()
    {
        var map = Mundane.Select(r => r.Select(c => new Dist(int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue) ).ToArray()).ToArray();

        var 
        while ()
        {
            var newMap = map.Select(r => r.Select(d => new Dist(d.up, d.down, d.left, d.right)).ToArray()).ToArray();
            for (int r = 0; r < Mundane.Length; r++)
            {
                for (int c = 0; c < Mundane[r].Length; c++)
                {
                    var neighbours = new List<Dist>();
                    if (r - 1 >= 0 && Mundane[r - 1][c] == '.') neighbours.Add(map[r - 1][c]);
                    if (r + 1 < Mundane.Length && Mundane[r + 1][c] == '.') neighbours.Add(map[r + 1][c]);
                    if (c - 1 >= 0 && Mundane[r][c - 1] == '.') neighbours.Add(map[r][c - 1]);
                    if (c + 1 < Mundane[r].Length && Mundane[r][c + 1] == '.') neighbours.Add(map[r][c + 1]);

                    var minDist = new Dist(
                        neighbours.Where(d => d.up >= 0).Select(d => d.up).DefaultIfEmpty(int.MaxValue).Min(),
                        neighbours.Where(d => d.down >= 0).Select(d => d.down).DefaultIfEmpty(int.MaxValue).Min(),
                        neighbours.Where(d => d.left >= 0).Select(d => d.left).DefaultIfEmpty(int.MaxValue).Min(),
                        neighbours.Where(d => d.right >= 0).Select(d => d.right).DefaultIfEmpty(int.MaxValue).Min()
                    );

                    if (map[r][c].up == -1 || map[r][c].down == -1 || map[r][c].left == -1 || map[r][c].right == -1)
                    {
                        var minDist = map[r][c];
                        if (r-1 >= 0 && Mundane[r - 1][c] == '.') 
                            minDist = MinDist(minDist, map[r - 1][c]);
                        if (r + 1 < Mundane.Length && Mundane[r + 1][c] == '.')
                            minDist = MinDist(minDist, map[r + 1][c]);
                        if (c - 1 >= 0 && Mundane[r][c - 1] == '.')
                            minDist = MinDist(minDist, map[r][c - 1]);
                        if (c + 1 < Mundane[r].Length && Mundane[r][c + 1] == '.')
                            minDist = MinDist(minDist, map[r][c + 1]);
                        newMap[r][c] = minDist;
                    }
                }
            }
            map = newMap;
        }
    }

    Dist MinDist(Dist d1, Dist d2)
    {
        return new Dist(
            d1.up >=0 ? d1.up : Math.Min(d1.up, d2.up) : d1.up,
            d1.down >=0 ? Math.Min(d1.down, d2.down) : d1.down,
            d1.left >=0 ? Math.Min(d1.left, d2.left) : d1.left,
            d1.right >=0 ? Math.Min(d1.right, d2.right) : d1.right
        );
    }
};