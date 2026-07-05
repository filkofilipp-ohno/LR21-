abstract class Edition
{
    private string name;
    private string author;
    public string Name { get { return name; } set { name = value; } }
    public string Author { get { return author; } set { author = value; } }
    public bool Exist { get { return this != null; } }
    public Edition()
    {
        name = "Неизвестное издание";
        author = "Неизвестный автор";
    }

    public Edition(string name, string author)
    {
        this.name = name;
        this.author = author;
    }
    public override string ToString()
    {
        return $"Name: {name}, author: {author}";
    }
    public bool isCorrect(string name, string author)
    {
        return name == this.name && author == this.author;
    }
    public void Print()
    {
        Console.WriteLine($"Name: {name}, author: {author}");
    }
}

class Book : Edition
{
    private int year;
    private string izdatel;
    public int Year { get { return year; } set { year = value; } }
    public string Izdatel { get { return izdatel; } set { izdatel = value; } }
    public Book()
    {
        year = 0;
        izdatel = "Неизвестное издательство";
    }

    public Book(string name, string author, int year, string izdatel) : base(name, author)
    {
        this.year = year;
        this.izdatel = izdatel;
    }
    public void Print()
    {
        Console.Write($"year: {year}, izdatel: {izdatel}, ");
        base.Print();
    }
    public override string ToString()
    {
        return $"year: {year}, izdatel: {izdatel}, " + base.ToString();
    }
}
class Article : Edition
{
    private string nazvanie;
    private int number;
    private int year;
    public string Nazvanie { get { return nazvanie; } set { nazvanie = value; } }
    public int Number { get { return number; } set { number = value; } }
    public int Year { get { return year; } set { year = value; } }
    public Article() : base()
    {
        nazvanie = "Неизвестная статья";
        number = 0;
        year = 0;
    }

    public Article(string name, string author, string nazvanie, int number, int year) : base(name, author)
    {
        this.nazvanie = nazvanie;
        this.number = number;
        this.year = year;
    }
    public void Print()
    {
        Console.Write($"nazvanie: {nazvanie}, number: {number}, year: {year}, ");
        base.Print();
    }
    public override string ToString()
    {
        return $"nazvanie: {nazvanie}, number: {number}, year: {year}, " + base.ToString();
    }
}

class Ebook : Edition
{
    private string link;
    private string annotation;
    public string Link { get { return link; } set { link = value; } }
    public string Annotation { get { return annotation; } set { annotation = value; } }
    public Ebook()
    {
        link = "Нет ссылки";
        annotation = "Нет аннотации";
    }

    public Ebook(string name, string author, string link, string annotation) : base(name, author)
    {
        this.link = link;
        this.annotation = annotation;
    }
    public void Print()
    {
        Console.Write($"link: {link}, annotation: {annotation}, ");
        base.Print();
    }
    public override string ToString()
    {
        return $"link: {link}, annotation: {annotation}, " + base.ToString();
    }
}