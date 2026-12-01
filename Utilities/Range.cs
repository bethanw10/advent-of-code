namespace Utilities;

public record Range(double Start, double End)
{   
    public double Start { get; set; } = Start;

    public double End { get; set; } = End;

    public bool Contains(double x) => x >= Start && x <= End;

    public double Length => End + 1 - Start;
}