interface IAnimal
{
    void Voice();
    string ToString();
}
class Animal : IAnimal, IComparable
{
    private string name;
    private int age;
    public bool Exist { get { return this != null; } }
    public string Name { get { return name; } set { name = value; } }
    public int Age { get { return age; } set { age = value; } }
    public Animal() { name = "Неизвестное животное"; age = 0; }
    public Animal(string name, int age) { this.name = name; this.age = age; }
    public virtual void Voice() { Console.WriteLine($"{name} издает звук."); }
    public override string ToString()
    {
        return $"Имя: {name}, Возраст: {age}";
    }
    public int CompareTo(object obj)
    {
        if (obj is Animal other)
            return this.Age.CompareTo(other.Age);
        throw new ArgumentException("Объект не является Animal");
    }
}
interface IWildAnimal
{
    void Hunt();
    string ToString();
}
class WildAnimal : Animal, IWildAnimal
{
    private string habitat;
    public string Habitat { get { return habitat; } set { habitat = value; } }
    public WildAnimal() : base("Дикое животное", 0) { habitat = "Неизвестно"; }
    public WildAnimal(string name, int age, string habitat) : base(name, age) { this.habitat = habitat; }
    public void Hunt() { Console.WriteLine($"{Name} охотится в {habitat}."); }
    public override string ToString()
    {
        return base.ToString() + $", Среда обитания: {habitat}";
    }
}
interface IDomesticAnimal
{
    void Play();
    string ToString();
}
class DomesticAnimal : Animal, IDomesticAnimal
{
    private string owner;
    public string Owner { get { return owner; } set { owner = value; } }
    public DomesticAnimal() : base("Домашнее животное", 0) { owner = "Неизвестный хозяин"; }
    public DomesticAnimal(string name, int age, string owner) : base(name, age) { this.owner = owner; }
    public void Play() { Console.WriteLine($"{Name} играет с хозяином {owner}."); }
    public override string ToString()
    {
        return base.ToString() + $", Хозяин: {owner}";
    }
}
interface IBear
{
    void Voice();
    void Hibernate();
    string ToString();
}
class Bear : WildAnimal, IBear
{
    private double weight;
    public double Weight { get { return weight; } set { weight = value; } }
    public Bear() : base("Медведь", 10, "Лес") { weight = 200; }
    public Bear(int age, double weight) : base("Медведь", age, "Лес") { this.weight = weight; }
    public override void Voice() { Console.WriteLine("Медведь рычит."); }
    public void Hibernate() { Console.WriteLine("Медведь впадает в спячку."); }
    public override string ToString()
    {
        return base.ToString() + $", Вес: {weight} кг";
    }
}
interface ILion
{
    void Voice();
    void LeadPride();
    string ToString();
}
class Lion : WildAnimal, ILion
{
    private int prideSize;
    public int PrideSize { get { return prideSize; } set { prideSize = value; } }
    public Lion() : base("Лев", 8, "Саванна") { prideSize = 5; }
    public Lion(int age, int prideSize) : base("Лев", age, "Саванна") { this.prideSize = prideSize; }
    public override void Voice() { Console.WriteLine("Лев рычит."); }
    public void LeadPride() { Console.WriteLine($"Лев руководит прайдом из {prideSize} львов."); }
    public override string ToString()
    {
        return base.ToString() + $", Размер прайда: {prideSize}";
    }
}
interface ILynx
{
    void Voice();
    void Sneak();
    string ToString();
}
class Lynx : WildAnimal, ILynx
{
    private bool hasTufts;
    public bool HasTufts { get { return hasTufts; } set { hasTufts = value; } }
    public Lynx() : base("Рысь", 6, "Тайга") { hasTufts = true; }
    public Lynx(int age, bool hasTufts) : base("Рысь", age, "Тайга") { this.hasTufts = hasTufts; }
    public override void Voice() { Console.WriteLine("Рысь мурлычет."); }
    public void Sneak() { Console.WriteLine("Рысь крадется бесшумно."); }
    public override string ToString()
    {
        return base.ToString() + $", Кисточки на ушах: {hasTufts}";
    }
}
interface ICat
{
    void Voice();
    void Scratch();
    string ToString();
}
class Cat : DomesticAnimal, ICat
{
    private string color;
    public string Color { get { return color; } set { color = value; } }
    public Cat() : base("Кошка", 3, "Хозяин неизвестен") { color = "Серая"; }
    public Cat(int age, string owner, string color) : base("Кошка", age, owner) { this.color = color; }
    public override void Voice() { Console.WriteLine("Кошка мяукает."); }
    public void Scratch() { Console.WriteLine("Кошка точит когти."); }
    public override string ToString()
    {
        return base.ToString() + $", Цвет: {color}";
    }
}
interface IDog
{
    void Voice();
    void Guard();
    string ToString();
}
class Dog : DomesticAnimal, IDog
{
    private string breed;
    public string Breed { get { return breed; } set { breed = value; } }
    public Dog() : base("Собака", 4, "Хозяин неизвестен") { breed = "Дворняга"; }
    public Dog(int age, string owner, string breed) : base("Собака", age, owner) { this.breed = breed; }
    public override void Voice() { Console.WriteLine("Собака лает."); }
    public void Guard() { Console.WriteLine("Собака охраняет дом."); }
    public override string ToString()
    {
        return base.ToString() + $", Порода: {breed}";
    }
}
