const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-07\\input1.txt";
//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-07\\input.txt";

var input = File.ReadLines(inputFile).ToList();

var instructions = input.Select(line => MakeInstruction(line)).OrderBy(i => i.Type).ToList();

var instructionsX = instructions.Where(i => i.AdditionalPoints().Contains("X")).ToList();

List<string> AllPoints(List<Instruction> insts) => insts.SelectMany(i => i.AdditionalPoints()).Distinct().ToList();
var next = new List<Instruction>();
var p = instructionsX.Count();
while (true)
{
    next = instructions.Where(i => i.AdditionalPoints().Any(p => AllPoints(instructionsX).Contains(p))).ToList();
    instructionsX = instructionsX.Union(next).ToList();
    if (instructionsX.Count() == p) break;
    p = instructionsX.Count();
}

var points = instructions.SelectMany(i => i.AllPoints()).Distinct().ToDictionary(p=>p, p => (Coord)default);

var PVKRKB = instructions.Where(i => i.Name == "PVKRKB").ToList();
p = 0;
while (true)
{
    foreach (var i in instructions)
    {
        i.Apply(points);
    }
    if (p == points.Count(p => p.Value is not null)) break;
    p = points.Count(p => p.Value is not null);
}

var goal = instructions.Where(i => i.Name == "SHOVEL").First().GetPosition(instructions, points);

Console.WriteLine($"Part 1: {points["X"]}");

Instruction MakeInstruction(string from)
{
    var parts = from.Split(' ');
    return parts.Length switch
    {
        4 => new Position(parts[0], new Coord(int.Parse(parts[3].Split(',')[0]), int.Parse(parts[3].Split(',')[1]))),
        5 => new Movement(parts[0], new Coord(int.Parse(parts[2].Split(',')[0]), int.Parse(parts[2].Split(',')[1])), parts[4]),
        6 => new Between(parts[0], parts[3], parts[5]),
    };
}

enum InstructionType
{
    Position,
    Movement,
    Between
}

record Coord(int x, int y);

record Point(string Name, Coord? Coord);

abstract class Instruction
{
    public string Name { get; set; }
    public InstructionType Type { get; set; }
    public Coord? Coord { get; set; }

    abstract public List<string> AdditionalPoints();
    abstract public void Apply(Dictionary<string, Coord> points);

    public List<string> AllPoints() => new List<string>() { Name }.Union(AdditionalPoints()).ToList();
    public Coord GetPosition(List<Instruction> instructions, Dictionary<string, Coord> points)
    {
        if (points[Name] is not null) return points[Name];
        var nextinstr = instructions.Except([this]).ToList();  
        foreach (var p in AllPoints())
        {
           if (points[p] is null)
            {
                var nxi = nextinstr.Where(ni => ni.AllPoints().Contains(p)).ToList();
                nxi.ForEach(ni => ni.GetPosition(nextinstr, points));
            }
        }
        Apply(points);
        Console.WriteLine($"{Name} = {points[Name]}");
        return points[Name];
    }

    public Instruction(string name, InstructionType type)
    {
        Name = name;
        Type = type;
        Coord = null;
    }
}   

class Position : Instruction
{
    public Coord FixPosition { get; set; }
    public Position(string name, Coord position) : base(name, InstructionType.Position)
    {
        FixPosition = position;
    }

    public override List<string> AdditionalPoints()
    {
        return new List<string>();
    }

    public override void Apply(Dictionary<string, Coord> points)
    {
        if (points[Name] is not null) return;
        points[Name] = FixPosition;
    }

}

class Movement : Instruction
{
    public string From { get; set; }
    public Coord Delta { get; set; }
    public Movement(string name, Coord delta, string from) : base(name, InstructionType.Movement)
    {
        From = from;
        Delta = delta;
    }

    public override List<string> AdditionalPoints()
    {
        return new List<string>() { From };
    }

    public override void Apply(Dictionary<string, Coord> points)
    {
        if (points[Name] is not null && points[From] is not null) return;
        if (points[Name] is not null) points[From] = new Coord(points[Name].x - Delta.x, points[Name].y - Delta.y);
        else
        if (points[From] is not null) points[Name] = new Coord(points[From].x + Delta.x, points[From].y + Delta.y);
    }
}

class Between : Instruction
{
    public string A { get; set; }
    public string B { get; set; }
    public Between(string name, string a, string b) : base(name, InstructionType.Between)
    {
        A = a;
        B = b;
    }
    
    public override List<string> AdditionalPoints()
    {
        return new List<string>() { A, B };
    }

    public override void Apply(Dictionary<string, Coord> points)
    {
        if (points[Name] is not null && points[A] is not null && points[B] is not null) return;
        if (points[A] is not null && points[B] is not null)
            points[Name] = new Coord((points[A].x + points[B].x) / 2, (points[A].y + points[B].y) / 2);
        else
        if (points[Name] is not null && points[A] is not null)
            points[B] = new Coord(2 * points[Name].x - points[A].x, 2 * points[Name].y - points[A].y);
        else 
        if (points[Name] is not null && points[B] is not null)
            points[A] = new Coord(2 * points[Name].x - points[B].x, 2 * points[Name].y - points[B].y);
    }
}