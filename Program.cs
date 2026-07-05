class Program {
    delegate double Function(double x);
    static void Main()
    {
        try
        {
            switch (int.Parse(Console.ReadLine()))
            {
                case 1:
                    void CountFunction(Function function, double a, double b, double c)
                    {
                        for (double i = a; i <= b; i = Math.Round(c + i, 4))
                        {
                            Console.WriteLine($"Y({i}) = {function(i)}");
                        }
                    }
                    CountFunction(Math.Atan, 1, 3, 0.1);
                    Console.WriteLine();
                    CountFunction(Math.Cos, 1, 3, 0.1);
                    break;
                case 2:
                    string[] Mas = new string[3] { "Филько", "Филипп", "Витальевич" };
                    WorkerMethod method1 = new Worker().Fio;
                    WorkerMethod method2 = new Worker().Fi;
                    Console.WriteLine(method1(Mas) + "\n" + method2(Mas));
                    break;
                case 3:
                    string[] M = new string[3] { "Филько", "Филипп", "Витальевич" };
                    WorkerMethod meth1, meth2;
                    meth1 = delegate (string[] M)
                    {
                        if (M.Length == 3 && M[0].Length > 0 && M[1].Length > 0 && M[2].Length > 0)
                        {
                            return $"{M[0]} {M[1][0]}.{M[2][0]}.";
                        }
                        else
                        {
                            throw new ArgumentException();
                        }
                    };
                    meth2 = (m) =>
                    {
                        if (M.Length == 3 && M[0].Length > 0 && M[1].Length > 0)
                        {
                            return $"{M[0]} {M[1]}";
                        }
                        else
                        {
                            throw new ArgumentException();
                        }
                    };
                    Console.WriteLine(meth1(M) + "\n" + meth2(M));
                    break;
            }
        }
        catch
        {
            Console.WriteLine("Ты ошибка, извинись");
        }
    }
}