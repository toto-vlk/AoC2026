const string path = "roygbv";
const string rearr = "rvbgyo";

var input = args.Count()>0 ? args[0] : File.ReadLines("c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\02-12\\input.txt").First();

var freqs = input.CountBy(c => c).ToDictionary();

var program = rearr.Aggregate("", (acc, ch) => acc + new string(ch, freqs.GetValueOrDefault(ch, 0)));

Console.WriteLine(program);
Console.WriteLine(program.Aggregate(
    (travelled:0, lastPosition:0), 
    (x, ch) => (x.travelled + Steps(x.lastPosition, ch), path.IndexOf(ch))
).travelled.ToString());

int Steps(int lastPosition, char ch) =>
    path.IndexOf(ch) > lastPosition ? path.IndexOf(ch) - lastPosition : path.IndexOf(ch) - lastPosition + path.Length;
