//var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
var input = "[/3] [1->9] [oct] [*5] [2] [0->9] [3] [bksp] [*9]";


var buttons = input.Split(' ')
    .Select(b => Button(b));

Console.WriteLine(string.Join(Environment.NewLine, buttons));

State[] start = { new State(0,"")};
List<State> current = start.ToList();

// part 1
/*
var i = 0; 
while (true)
{
    var next = PressAll(current);
    current.AddRange(next.Where(f => !current.Select(c => c.value).Contains(f.value)));
    i++;  
    if (i == 3) break;  
}
*/

while (true)
{
    var before = current.Count;
    var next = PressAll(current);
    current.AddRange(next.Where(f => !current.Select(c => c.value).Contains(f.value)));
    if (current.Count == before) break;
}

//current.ToList().ForEach(f => Console.WriteLine($"Value: {f.value}, Buttons: {f.buttons}"));
Console.WriteLine(current.Sum(s => s.value));

IEnumerable<State> PressAll(IEnumerable<State> start) => start
    .SelectMany(s => buttons.Select(b => Press(s, b)))
    .DistinctBy(s => s.value)
    .OrderBy(s => s.value);

State Press(State before, Button button) => button.type switch
{
    ButtonType.Digit => before with { value = Limit(before.value * 10 + button.value, before.value), buttons = before.buttons + button.button },
    ButtonType.Multiply => before with { value = Limit(before.value * button.value, before.value), buttons = before.buttons + button.button },
    ButtonType.Divide => before with { value = Limit(before.value / button.value, before.value), buttons = before.buttons + button.button },
    ButtonType.Replace => before with { value = Limit(int.Parse(before.value.ToString().Replace(button.value.ToString(), button.replaceWith.ToString())), before.value), buttons = before.buttons + button.button },
    ButtonType.Oct => before with { value = Limit(Convert.ToInt32(Convert.ToString(before.value, 8)), before.value), buttons = before.buttons + button.button },
    ButtonType.Bksp => before with { value = Limit(before.value / 10, before.value), buttons = before.buttons + button.button },
    _ => throw new NotImplementedException($"Button type {button.type} not implemented")
};

int Limit(int value, int before) => value >= 10000 ? before : value;
Button Button(string button)
{
    if (button.Length == 3) return new Button(ButtonType.Digit, int.Parse(button[1..2]), default, button);
    if (button == "[oct]") return new Button(ButtonType.Oct, default, default, button);
    if (button == "[bksp]") return new Button(ButtonType.Bksp, default, default, button);
    if (button[0..2] == "[*") return new Button(ButtonType.Multiply, int.Parse(button[2..3]), default, button);
    if (button[0..2] == "[/") return new Button(ButtonType.Divide, int.Parse(button[2..3]), default, button);
    if (button[2..4] == "->") return new Button(ButtonType.Replace, int.Parse(button[1..2]), int.Parse(button[4..5]), button);
    throw new NotImplementedException($"Button {button} not implemented");
}

record State (int value, string buttons);

enum ButtonType { Digit, Multiply, Divide, Replace, Oct, Bksp }
record Button(ButtonType type, int value, int replaceWith, string button);

