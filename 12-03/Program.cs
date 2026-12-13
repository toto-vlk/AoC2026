var input = File.ReadAllLines("C:\\Users\\UGYOBO\\source\\repos\\Advnt2026\\12-03\\Input.txt").ToArray();

// part 1
/*
 * int squares = 0;
for (int x = 0; x < input.Length - 1; x++)
{
    for (int y = 0; y < input[x].Length - 1; y++)
    {
        for (int size = 1; size < Math.Min(input.Length - x, input[x].Length - y); size++)
        {
            if (isSquare(x, y, size))
            {
                squares++;
            }
        }
    }
}
*/

int squares = 0;
for (int x = 0; x < input.Length - 1; x++)
{
    for (int y = 0; y < input[x].Length - 1; y++)
    {
        if (input[x][y] == '#')
        {
            for (int size = 1; size < Math.Min(input.Length, input[x].Length); size++)
            {
                for (int by = 0; by < size; by++)
                {
                    if (isRotatedSquare(x, y, size, by))
                    {
                        squares++;
                    }
                }
            }
        }
    }
}

Console.WriteLine($"Number of squares: {squares}");

bool isSquare(int x, int y, int size) => 
    input[x][y] == '#'
    && input[x][y + size] == '#'
    && input[x + size][y] == '#' 
    && input[x + size][y + size] == '#';

bool isRotatedSquare(int x, int y, int size, int by) => 
    by <= y
    && x + size < input.Length
    && y + size - by < input[x+by].Length
    && input[x][y] == '#'
    && input[x + by][y + size - by] == '#'
    && input[x + size - by][y - by] == '#'
    && input[x + size][y + size - 2*by] == '#';