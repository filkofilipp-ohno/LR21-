using System;

interface IFunction
{
    double Y(double x);
}
interface IPrint
{
    void Print();
}
abstract class Function : IComparable<Function>, IFunction, IPrint
{
    double a;
    public double A {  get { return a; } set { a = value; } }
    public Function() { }
    public Function(double a) { A = a; }
    public virtual double Y(double x) { return x; }
    public virtual void Print() { Console.WriteLine($"A:{a}"); }
    public int CompareTo(Function? obj)
    {
        return a.CompareTo(obj.a);
    }
}
class Line : Function
{
    double b;
    public double B { get { return b; } set { b = value; } }
    public Line() { }
    public Line(double a, double b) { A = a; B = b; }
    public override double Y(double x) { return A * x + b; }
    public override void Print() { Console.WriteLine($"A: {A} B:{b}"); }
}
class Kub : Function
{
    double b;
    double c;
    public double B { get { return b; } set { b = value; } }
    public double C { get { return c; } set { c = value; } }
    public Kub() { }
    public Kub(double a, double b, double c) { A = a; B = b; C = c; }
    public override double Y(double x) { return A * Math.Pow(x, 3)+b*x+c; }
    public override void Print() { Console.WriteLine($"A: {A} B:{b} C:{c}"); }
}
class Hyperbola : Function
{
    public Hyperbola() { }
    public Hyperbola(double a) { A = a;}
    public override double Y(double x) { return A / x; }
}