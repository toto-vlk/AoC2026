//const string goal = "7";
//Coord[] anchors = new Coord[] { new Coord(11, 20), new Coord(10, 22), new Coord(12, 20) };
//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-06\\input1.txt";


const string goal = "2026";
Coord[] anchors = new Coord[] { new Coord(47, 30), new Coord(29, 59), new Coord(56, 35) };
const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-06\\input.txt";


var input = File.ReadLines(inputFile).ToList();

var links = input
    .Select(s => (s.Split('-')[0], s.Split('-')[1].Split(',')))
    .SelectMany(pair => pair.Item2.Select(value => (Start:pair.Item1, End:value))).ToList();

links.AddRange(links.Select(l => (Start:l.End, End:l.Start)).ToList());

// Part 1
var lights1 = links.AggregateBy(l => l.Start, s => (Links: 0, Depth: 0), (acc, l1) => ((acc.Links + 1, 0)))
    .Select(agg => (new Light(No: agg.Key, Links: agg.Value.Links, Depth: agg.Value.Depth)))
    .ToList();

var lights2 = lights1.Select(l => new Light(l.No, l.Links, -1)).ToList();

var origins = lights1.Where(l => l.Links==2).OrderBy(l => l.No).ToArray();
var delta = new List<Coord>();
foreach (var origin in origins)
{
    lights2 = lights1.Select(l => new Light(l.No, l.Links, -1)).ToList();
    origin.Coord = new Coord(0, 0);
    origin.Depth = 0;
    var first = links.Where(l => l.Start == origin.No).Select(l => l.End).ToArray();
    lights2.Where(l => l.No == first[0]).ToList().ForEach(l => { l.Depth = 1; l.Coord = new Coord(1, 0); });
    lights2.Where(l => l.No == first[1]).ToList().ForEach(l => { l.Depth = 1; l.Coord = new Coord(0, 1); });
    var i = 1;
    while (true)
    {
        var lev = lights2.Where(light => light.Depth == i).ToList();
        var nextLev = links.Where(link => lev.Any(l => l.No == link.Start)).GroupBy(l => l.End).ToList();
        nextLev.ForEach(g =>
        {
            var _light = lights2.Where(l => l.No == g.Key).First();
            if (_light.Depth != -1) return;
            _light.Depth = i + 1;
            if (g.Count() == 1)
            {
                var predCoord = lights2.Where(l => l.No == g.First().Start).First().Coord;
                _light.Coord = new Coord(predCoord.x == 0 ? 0 : predCoord.x + 1, predCoord.y == 0 ? 0 : predCoord.y + 1);
            }
            else
            {
                var predCoord = lights2.Where(l => g.Any(link => link.Start == l.No)).ToList();
                _light.Coord = new Coord(predCoord.Select(c => c.Coord.x + 1).Min(), predCoord.Select(c => c.Coord.y + 1).Min());
            }
        });
        i++;
        if (lights2.Count(l => l.Depth == i) == 0) break;
    }
    var x = lights2.OrderBy(l => int.Parse(l.No)).Take(3);
    delta = x.Zip(anchors).Select(z => new Coord(z.First.Coord.x - z.Second.x, z.First.Coord.y - z.Second.y)).ToList();
    if (delta.Distinct().Count() == 1) break;
}

var testPoint = lights2.Where(l => l.No == "1").First().Coord;
Console.WriteLine($"Test: {testPoint.x - delta[0].x},{testPoint.y - delta[0].y}");

var goalPoint = lights2.Where(l => l.No == goal).First().Coord;

Console.WriteLine($"Goal: {goalPoint.x - delta[0].x},{goalPoint.y - delta[0].y}");

public class Light(string No, int Links, int Depth) 
{
    public string No { get; set; } = No;
    public int Links { get; set; } = Links;     
    public int Depth { get; set; } = Depth;
    internal Coord Coord { get; set; } = new Coord(-1, -1);
}

record Coord(int x, int y);

record AnchorShadow(Coord coord, Coord xMin, Coord xPlus, Coord yMin, Coord yPlus);