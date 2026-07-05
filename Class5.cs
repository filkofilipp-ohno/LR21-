abstract class Worker
{
    private int id;
    private string name;
    public int Id { get { return id; } set { id = value; } }
    public string Name { get { return name; } set { name = value; } }
    public bool Exist { get { return this != null; } }
    public Worker() { id = 0; name = "Неизвестный"; }
    public Worker(int id, string name) { this.id = id; this.name = name; }
    public abstract double AverageSalary();
    public override string ToString()
    {
        return $"ID: {id}, Имя: {name}, Среднемесячная зарплата: {AverageSalary():F2}";
    }
}

class HourlyWorker : Worker
{
    private double hourlyRate;
    public double HourlyRate { get { return hourlyRate; } set { hourlyRate = value; } }
    public HourlyWorker() : base() { hourlyRate = 0; }
    public HourlyWorker(int id, string name, double hourlyRate) : base(id, name) { this.hourlyRate = hourlyRate; }
    public override double AverageSalary()
    {
        return 20.8 * 8 * hourlyRate;
    }
}

class FixedWorker : Worker
{
    private double fixedSalary;
    public double FixedSalary { get { return fixedSalary; } set { fixedSalary = value; } }
    public FixedWorker() : base() { fixedSalary = 0; }
    public FixedWorker(int id, string name, double fixedSalary) : base(id, name) { this.fixedSalary = fixedSalary; }
    public override double AverageSalary()
    {
        return fixedSalary;
    }
}