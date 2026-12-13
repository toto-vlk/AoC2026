using LinqKit;

var input = File.ReadLines("c:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\01-12\\12-01\\input.txt");
var Freqs = new Dictionary<string,int>();
input.ForEach(s => Freqs[s] = Freqs.GetValueOrDefault(s) + 1);
// part 1: Console.WriteLine(Freqs.OrderByDescending(kv => kv.Value).Take(3).Aggregate(1, (a, b) => a * int.Parse(b.Key)));
Console.WriteLine(Freqs.OrderBy(kv => kv.Value).Take(3).Aggregate(1, (a, b) => a * int.Parse(b.Key)));