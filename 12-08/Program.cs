//string seed = "abcde";
//int start = 60;
//int length = 8;
//string seed = "wsgmctdp";
//int start = 1568;
//int length = 16;


//var s = seed;
//int i = 1;
//while (s.Length < start + length)
//{
//    s += new string(s[(i-1)..(i+i-1)].Reverse().ToArray());
//    Console.WriteLine($"{s.Length}, {i * (i + 1) / 2 + seed.Length}");
//    i++;
//}

//Console.WriteLine(s[(start-1)..(start + length - 1)]);


//string seed = "abcde";
//Int64 start = 60;
//Int64 length = 8;
Int64 delta = 100000000000000;
string seed = "wsgmctdp";
Int64 start = 1568;
Int64 length = 16;


var i = 1;
var s = seed.ToDictionary(c => c, c => new List<Int64>() { i++});

var result = "";
for (var pos = delta + start; pos < delta + start + length; pos++)
{
    var prev = GetFirst(pos);
    result += $"{seed[Convert.ToInt16(prev)-1]}";
}
Console.WriteLine(result);  

Int64 GetPrev(Int64 pos)
{
    var step = Convert.ToInt64(Math.Ceiling((Math.Sqrt(8 * (pos - seed.Length) + 1) - 1) / 2));
    var instep = pos - step * (step - 1) / 2 - seed.Length;
    return 2 * step - instep;
}

Int64 GetFirst(Int64 pos)
{
    while (pos > seed.Length)
    {
        pos = GetPrev(pos);
    }
    return pos;
}

