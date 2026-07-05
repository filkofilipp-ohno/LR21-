abstract class Function : IComparable<Function>
{
    private double a;
    public double A { get { return a; } set { a = value; } }
    public bool Exist { get { return this != null; } }

    public Function() { a = 0; }
    public Function(double a) { this.a = a; }

    public abstract double Calculate(double x);
    public abstract void Info();

    public int CompareTo(Function? other)
    {
        return this.a.CompareTo(other.a);
    }

    public override string ToString()
    {
        return $"Коэффициент a = {a}";
    }
}

class Line : Function
{
    private double b;
    public double B { get { return b; } set { b = value; } }

    public Line() : base() { b = 0; }
    public Line(double a, double b) : base(a) { this.b = b; }

    public override double Calculate(double x)
    {
        return A * x + b;
    }

    public override void Info()
    {
        Console.WriteLine($"Линейная функция: y = {A}x + {b}");
    }

    public override string ToString()
    {
        return $"Line: y = {A}x + {b}";
    }
}

class Kub : Function
{
    private double b;
    private double c;
    public double B { get { return b; } set { b = value; } }
    public double C { get { return c; } set { c = value; } }

    public Kub() : base() { b = 0; c = 0; }
    public Kub(double a, double b, double c) : base(a) { this.b = b; this.c = c; }

    public override double Calculate(double x)
    {
        return A * x * x * x + b * x + c;
    }

    public override void Info()
    {
        Console.WriteLine($"Кубическая функция: y = {A}x^3 + {b}x + {c}");
    }

    public override string ToString()
    {
        return $"Kub: y = {A}x^3 + {B}x + {C}";
    }
}

class Hyperbola : Function
{
    public Hyperbola() : base() { }
    public Hyperbola(double a) : base(a) { }

    public override double Calculate(double x)
    {
        return A / x;
    }

    public override void Info()
    {
        Console.WriteLine($"Гипербола: y = {A}/x");
    }

    public override string ToString()
    {
        return $"Hyperbola: y = {A}/x";
    }
}