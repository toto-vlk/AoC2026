var input = File.ReadAllLines("C:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-04\\Input1.txt").ToArray();

// Part 1
//Console.WriteLine(input.Aggregate(0, (acc,Barcode) => acc + Instructions(Barcode)));

var bc = string.Concat(input);
Console.WriteLine(Instructions(bc));

int Instructions(string barcode)
{

    outer: for (int i = 1; i < barcode.Length; i++)
    {
        char[] instructions = new string('?', i).ToArray();
        for (int j = 0; j < barcode.Length; j++)
        {
            if (instructions[j % i] == '?')
            {
                instructions[j % i] = barcode[j];

            }
            else if (barcode[j] != '?' && instructions[j % i] != barcode[j])
            {
                continue outer;
            }
        }
        return i;
    }
    return barcode.Length;
}