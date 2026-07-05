using System.Drawing;

switch (Convert.ToInt32(Console.ReadLine()))
{
    case 1:
        Parallelepiped p = new Parallelepiped(2, 3, 4);
        Tetrahedron t = new Tetrahedron(5);
        Sphere s = new Sphere(3);
        p.CalculateArea();
        Console.WriteLine(p);
        t.CalculateArea();
        Console.WriteLine(t);
        s.CalculateArea();
        Console.WriteLine(s);
        break;
    case 2:
        Bear bear = new Bear(20, 250);
        Console.WriteLine(bear);
        bear.Voice();
        bear.Hibernate();
        Lion lion = new Lion(20, 30);
        Console.WriteLine(lion);
        lion.Voice();
        lion.LeadPride();
        Lynx lynx = new Lynx();
        Console.WriteLine(lynx);
        lynx.Voice();
        lynx.Sneak();
        Cat cat = new Cat();
        Console.WriteLine(cat);
        cat.Voice();
        cat.Scratch();
        Dog dog = new Dog();
        Console.WriteLine(dog);
        dog.Voice();
        dog.Guard();
        break;
    case 3:
        Point poi = new Point(Color.Red, true, 1.0, 2.0);
        poi.Print();
        poi.MoveX(3);
        poi.MoveY(-1);
        Console.WriteLine("После перемещения:");
        poi.Print();

        Circle c = new Circle();
        c.R = 5;
        c.Color = Color.Blue;
        c.X = 0;
        c.Y = 0;
        c.Print();
        Console.WriteLine($"Площадь круга: {c.Square()}");

        Rectangle r = new Rectangle();
        r.A = 4;
        r.B = 6;
        r.Color = Color.Green;
        r.X = 2;
        r.Y = 3;
        r.Print();
        Console.WriteLine($"Площадь прямоугольника: {r.Square()}");
        break;
    case 4:
        Book book = new Book("Война и мир", "Толстой", 1869, "Русское издательство");
        book.Print();
        Console.WriteLine(book.ToString());

        Article article = new Article("Наука", "Иванов", "Физика элементарных частиц", 5, 2020);
        article.Print();
        Console.WriteLine(article.ToString());

        Ebook ebook = new Ebook("C# Programming", "Microsoft", "https://learn.microsoft.com", "Учебник по C#");
        ebook.Print();
        Console.WriteLine(ebook.ToString());
        Edition[] catalog = new Edition[]
        {
            new Book("Война и мир", "Толстой", 1869, "Русское издательство"),
            new Article("Наука", "Иванов", "Физика элементарных частиц", 5, 2020),
            new Ebook("C# Programming", "Microsoft", "https://learn.microsoft.com", "Учебник по C#"),
            new Book("Преступление и наказание", "Достоевский", 1866, "Русское издательство"),
            new Article("Техника", "Петров", "Робототехника", 2, 2021)
        };
        Console.WriteLine("Каталог изданий:");
        foreach (var edition in catalog)
        {
            Console.WriteLine(edition.ToString());
        }
        Console.WriteLine("\nВведите фамилию автора для поиска:");
        string searchAuthor = Console.ReadLine();
        Console.WriteLine($"\nРезультаты поиска по автору '{searchAuthor}':");
        bool found = false;
        foreach (var edition in catalog)
        {
            if (edition.Author == searchAuthor)
            {
                Console.WriteLine(edition.ToString());
                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("Издания с таким автором не найдены.");
        }
        break;
    case 5:
        Worker[] workers = new Worker[]
        {
            new HourlyWorker(1, "Алексей", 15),
            new FixedWorker(2, "Борис", 3000),
            new HourlyWorker(3, "Виктор", 20),
            new FixedWorker(4, "Григорий", 2500),
            new HourlyWorker(5, "Дмитрий", 25),
            new FixedWorker(6, "Елена", 4000),
            new HourlyWorker(7, "Жанна", 18),
            new FixedWorker(8, "Зоя", 3500)
        };
        workers = workers.OrderBy(x => x.AverageSalary()).Reverse().ToArray();
        Console.WriteLine("Полная информация о работниках:");
        foreach (var w in workers)
        {
            Console.WriteLine(w);
        }

        Console.WriteLine("\nПервые пять имен работников:");
        for (int i = 0; i < Math.Min(5, workers.Length); i++)
        {
            Console.WriteLine(workers[i].Name);
        }

        Console.WriteLine("\nПоследние три идентификатора работников:");
        for (int i = workers.Length - 3; i < workers.Length; i++)
        {
            Console.WriteLine(workers[i].Id);
        }
        break;
    case 6:
        double x = 2.0;
        Function[] functions = new Function[]
        {
            new Line(3, 5),
            new Kub(1, 2, 3),
            new Hyperbola(4),
            new Line(2, -1),
            new Kub(5, 1, 0)
        };
        Array.Sort(functions);
        Console.WriteLine($"Значения функций в точке x = {x}:\n");
        foreach (var f in functions)
        {
            f.Info();
            Console.WriteLine($"Значение: y = {f.Calculate(x):F2}");
            Console.WriteLine(f.ToString());
            Console.WriteLine();
        }
        break;
}