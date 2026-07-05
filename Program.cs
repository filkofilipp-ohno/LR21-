switch (int.Parse(Console.ReadLine()))
{
    case 2:
        IAnimal animal = new Animal();
        animal.Voice();
        Animal[] animals =
        {
            new Bear(12, 300),
            new Lion(7, 10),
            new Lynx(5, true),
            new Cat(2, "Анна", "Белая"),
            new Dog(4, "Иван", "Овчарка"),
            new Animal("Неизвестное", 1)
        };
        Console.WriteLine("До сортировки:");
        foreach (var a in animals)
            Console.WriteLine(a);
        Array.Sort(animals);
        Console.WriteLine("\nПосле сортировки:");
        foreach (var a in animals)
            Console.WriteLine(a);
        break;
    case 3:
        double x = 2;
        Function[] funcs =
        {
            new Line(2, 3),
            new Kub(1, -2, 5),
            new Hyperbola(4),
            new Line(-1, 0),
            new Kub(3, 1, -1)
        };
        Console.WriteLine("До сортировки:");
        foreach (var f in funcs)
        {
            f.Print();
            Console.WriteLine($"y({x}) = {f.Y(x)}");
        }
        Array.Sort(funcs);
        Console.WriteLine("После сортировки:");
        foreach (var f in funcs)
        {
            f.Print();
        }
        break;
}