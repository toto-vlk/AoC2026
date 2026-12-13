using Microsoft.Extensions.Diagnostics.Metrics;
using System.Diagnostics;
using System.Xml.Linq;

//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-07\\input1.txt";
const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-07\\input.txt";

var input = File.ReadLines(inputFile).ToList();

var instructions = input.Select(line => MakeInstruction(line)).ToList();
var reverse = input.Select(line => MakeReverse(line)).ToList();

var points = instructions.GroupBy(i => i.Name).
    ToDictionary(g => g.Key, 
        g => (Instr: g.ToList().OrderBy(i => i switch
        {
            Position p => 0,
            Movement m => 1,
            Between b => 2,
            _ => 3
        }), Coord: (Coord) null));
//var pointCoords = points.Keys.ToDictionary(p => p, p => (Coord)null);

var pointCoords = new Dictionary<string, Coord?>();

var poss = pointCoords.Where(pc => pc.Value != null).Count();
outer: while (true)
{
    foreach (var i in instructions)
    {
        pointCoords.TryAdd(i.Name, null);
        //if (pointCoords[i.Name] is not null) continue;

        var newCoord= i switch
        {
            Position pos => pos.Coord,
            Movement mov => PointAndReverse(mov),
            Between b => GoBetween(b),
            _ => throw new Exception($"Invalid instruction type for {i.Name}")
        };
        if (pointCoords[i.Name] is null) pointCoords[i.Name] = newCoord;
        Coord? PointAndReverse(Movement m)
        {
            pointCoords.TryAdd(m.From, null);
            var coord = pointCoords[m.From];
            if (coord is not null)
                return new Coord(coord.x + m.Delta.x, coord.y + m.Delta.y);
            else
            {
                if (pointCoords[i.Name] is not null)
                {
                    pointCoords[m.From] = new Coord(pointCoords[i.Name].x - m.Delta.x, pointCoords[i.Name].y - m.Delta.y);
                }
            }
            return pointCoords[i.Name];
        }
        Coord? GoBetween(Between b)
        {
            pointCoords.TryAdd(b.A, null);
            pointCoords.TryAdd(b.B, null);
            var coordA = pointCoords[b.A];
            var coordB = pointCoords[b.B];
            if (coordA is not null && coordB is not null)
            {
                return new Coord((coordA.x + coordB.x) / 2, (coordA.y + coordB.y) / 2);
            }
            return pointCoords[i.Name];
        }
    }
    if (pointCoords.TryGetValue("X", out var coord))
    {
        if (coord is not null) break outer;
    }
    if (pointCoords.Where(pc => pc.Value != null).Count() == poss) break outer;
    poss = pointCoords.Where(pc => pc.Value != null).Count();
}


//var shovel = GetPosition("SHOVEL");
//Console.WriteLine($"SHOVEL: {shovel}");
var QFFTF = GetPosition("QFFTF");
var X = GetPosition("X");
Console.WriteLine($"X: {X.x},{X.y}");

Instruction? MakeReverse(string from)
{
    var parts = from.Split(' ');
    if (parts.Length == 5) 
        return new Movement(parts[0], new Coord(int.Parse(parts[2].Split(',')[0]), int.Parse(parts[2].Split(',')[1])), parts[4]);
    return null;
}

Instruction MakeInstruction(string from)
{
    var parts = from.Split(' ');
    return parts.Length switch
    {
        4 => new Position(parts[0], new Coord(int.Parse(parts[3].Split(',')[0]), int.Parse(parts[3].Split(',')[1]))),
        5 => new Movement(parts[0], new Coord(int.Parse(parts[2].Split(',')[0]), int.Parse(parts[2].Split(',')[1])), parts[4]),
        6 => new Between(parts[0], parts[3], parts[5]),
        _ => throw new Exception($"Invalid instruction: {from}")
    };
}

Coord? GetPosition(string name)
{
    var pc = pointCoords[name];
    if (pc is not null) return pc;
    var p = points[name];
    if (p.Coord != null) return p.Coord;

    var v = p.Instr.Where(i => i switch
        {
            Position p => true,
            Movement m => points.ContainsKey(m.From),
            Between b => points.ContainsKey(b.A) && points.ContainsKey(b.B),
            _ => false
        });
    
    foreach(var instr in p.Instr)
    {
        var c = instr switch
        {
            Position i => i.Coord,
            Movement m => GetPosition(m.From) with { x = GetPosition(m.From).x + m.Delta.x, y = GetPosition(m.From).y + m.Delta.y },
            Between b => GetBetweenPosition(b.A, b.B),
            _ => throw new Exception($"Invalid instruction type for {name}")
        };

        if (c is not null) return c;
    }

    return null;

    Coord? MoveIt(string from)
    {

    }

    Coord? GetBetweenPosition(string a, string b)
    {
        var posA = GetPosition(a);
        var posB = GetPosition(b);
        return (posA is null || posB is null) ? null : new Coord((posA.x + posB.x) / 2, (posA.y + posB.y) / 2);
    }
}


enum InstructionType
{
    Position,
    Movement,
    Between
}

record Coord(int x, int y);

record class Position(string Name, Coord Coord);
record class Movement(string Name, Coord Delta, string From);

record class Between(string Name, string A, string B);

union Instruction(Position, Movement, Between)
{ 
    public string Name => this switch
    {
        Position p => p.Name,
        Movement m => m.Name,
        Between b => b.Name,
        _ => throw new Exception("Invalid instruction type")
    };
};