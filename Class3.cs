using System.Drawing;

class Point
{
    private Color color;
    private bool visible;
    private double x;
    private double y;
    public bool Exist { get { return this != null; } }
    public Color Color { get { return color; } set { color = value; } }
    public bool Visible { get { return visible; } set { visible = value; } }
    public double X { get { return x; } set { x = value; } }
    public double Y { get { return y; } set { y = value; } }
    public void MoveY(double y) { this.y += y; }
    public void MoveX(double x) { this.x += x; }
    public Point() { color = Color.Black; visible = true; }
    public Point(double x, double y) { color = Color.Black; visible = true; this.x = x; this.y = y; }
    public Point(Color color, bool visible, double x, double y)
    {
        this.color = color;
        this.visible = visible;
        this.x = x;
        this.y = y;
    }
    public virtual void Print()
    {
        Console.WriteLine($"Цвет: {color}, Виден: {visible}, x: {x}, y: {y}");
    }
    public bool isVisible()
    {
        return visible;
    }
    public override string ToString()
    {
        return $"Цвет: {color}, Виден: {visible}, x: {x}, y: {y}";
    }
}

class Circle : Point
{
    private double r;
    public double R { get { return r; } set { r = value; } }
    public double Square()
    {
        return Math.PI * r * r;
    }
    public override void Print()
    {
        Console.Write($"r: {r}, ");
        base.Print();
    }
    public override string ToString()
    {
        return $"r: {r}, " + base.ToString();
    }
}
class Rectangle : Point
{
    private double a;
    private double b;
    public double A { get { return a; } set { a = value; } }
    public double B { get { return b; } set { b = value; } }
    public double Square()
    {
        return a * b;
    }
    public override void Print()
    {
        Console.Write($"a: {a}, b: {b}, ");
        base.Print();
    }
    public override string ToString()
    {
        return $"a: {a}, b: {b}, " + base.ToString();
    }
}