class Square
{
    private string name;
    private double sq;
    public double Sq { get { return sq; } set { sq = value; } }
    public string Name { get { return name; } set { name = value; } }
    public bool Exist { get { return this != null; } }
    public Square() { }
    public Square(double squa) { sq = squa; }
    public override string ToString()
    {
        return $"Название: {name} Площадь: {sq}";
    }
}

class Parallelepiped : Square
{
    private double a, b, c;
    public double A { get { return a; } set { a = value; } }
    public double B { get { return b; } set { b = value; } }
    public double C { get { return c; } set { c = value; } }
    public Parallelepiped()
    {
        Name = "Параллелепипед";
        a = b = c = 1;
    }
    public Parallelepiped(double a, double b, double c)
    {
        Name = "Параллелепипед";
        this.a = a;
        this.b = b;
        this.c = c;
    }
    public void CalculateArea()
    {
        Sq = 2 * (a * b + a * c + b * c);
    }
}
class Tetrahedron : Square
{
    private double edge;
    public Tetrahedron()
    {
        Name = "Тетраэдр";
        edge = 1;
    }
    public Tetrahedron(double edge)
    {
        Name = "Тетраэдр";
        this.edge = edge;
    }
    public void CalculateArea()
    {
        Sq = Math.Sqrt(3) * edge * edge;
    }
}
class Sphere : Square
{
    private double radius;
    public Sphere()
    {
        Name = "Шар";
        radius = 1;
    }
    public Sphere(double radius)
    {
        Name = "Шар";
        this.radius = radius;
    }
    public void CalculateArea()
    {
        Sq = 4 * Math.PI * radius * radius;
    }
}
