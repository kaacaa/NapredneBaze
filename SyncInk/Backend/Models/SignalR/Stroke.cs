public class Stroke
{
    public Position[] Points { get; set; }
    public string Color { get; set; }
    public double Size { get; set; }
    public DateTime StrokeDate { get; set; }
}

public class Position
{
    public double X { get; set; }
    public double Y { get; set; }
}


