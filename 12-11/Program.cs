//const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-11\\input1.txt";
const string inputFile = "c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-11\\input.txt";

var input = File.ReadLines(inputFile).ToArray();

Console.WriteLine($"x: {input.Aggregate(2026L, ProcessInput)}");

//var x = new List<long> { 2026L };
//foreach(var (line, i) in input.Reverse().Select((line, i) => (line, i)))
//{
//    Console.Write($"{i}: {line}");
//    x = x.SelectMany(i => BackProcessInput(i, line)).Distinct().Order().ToList();
//    Console.WriteLine($" => {x.Count}");
//}

//Console.WriteLine(x.Select(l => l.ToString()).Aggregate((a, b) => a + "," + b));
input = input.Reverse().ToArray();
var levels = input.Select((l, i) => i).ToDictionary(i => i, i => (values: new List<long>(), starts: new List<long>()));
//Console.WriteLine(BackProcessInput(2026L, 0, "").Count);
Console.WriteLine(input.Aggregate(new List<long>(){ 2026L}, (acc, instr) => BackProcessInput2(acc, instr), acc => acc.Count));

long ProcessInput(long acc, string line)
{
    var parts = line.Split(' ');
    var exec = parts.Length > 5 ? parts[7] == ">" ? acc > long.Parse(parts[8]) : acc < long.Parse(parts[8]) : true;
    if (exec)
    {
        return parts[2] == "acc" ? acc + long.Parse(parts[4]) : long.Parse(parts[2]) - acc;
    }
    return acc;
}

List<long> BackProcessInput(long acc, int level = 0, string progress = "")
{
    //Console.WriteLine($"({acc}, {lines.Length})");
    if (level == input.Length)
    {
        //Console.WriteLine();
        return [acc];
    }
    if (levels[level].values.Contains(acc)) return levels[level].starts;

    Console.Write($"\r{progress, -172}");
    var line = input[level];
    var parts = line.Split(' ');
    var result = parts[2] == "acc" ? acc - long.Parse(parts[4]) : long.Parse(parts[2]) - acc;

    levels[level].values.Add(acc);
    if (parts.Length == 5) 
    {
        var strt = BackProcessInput(result, level + 1, progress);
        levels[level].starts.AddRange(strt.Except(levels[level].starts));
        return levels[level].starts; 
    }

    var results = new List<long>();

    if (!Doexec(acc)) 
    {
        var strt = BackProcessInput(acc, level + 1, progress + "-");
        levels[level].starts.AddRange(strt.Except(levels[level].starts));
    }
    if (Doexec(result))
    {
        var strt = BackProcessInput(result, level + 1, progress + "+");
        levels[level].starts.AddRange(strt.Except(levels[level].starts));
    }

    return levels[level].starts;

    bool Doexec(long i) => parts[7] == ">" ? i > long.Parse(parts[8]) : i < long.Parse(parts[8]);
}

List<long> BackProcessInput2(List<long> acc, string instr)
{
    var parts = instr.Split(' ');
    Func<long,long> fnc = parts[2] == "acc" ? BackPlus : BackMinus;

    if (parts.Length == 5)
        return acc.Select(l => fnc(l)).Distinct().ToList();

    var result = new List<long>();
    foreach(var value in acc)
    {
        var strt = fnc(value);
        if (!Doexec(value)) result.Add(value);
        if (Doexec(strt)) result.Add(strt);
    }

    return result.Distinct().ToList();

    long BackPlus(long acc) => acc - long.Parse(parts[4]);
    long BackMinus(long acc) => long.Parse(parts[2]) - acc;
    bool Doexec(long i) => parts[7] == ">" ? i > long.Parse(parts[8]) : i < long.Parse(parts[8]);
}