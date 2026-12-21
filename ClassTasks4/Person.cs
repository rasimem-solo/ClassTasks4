namespace ClassTasks4;

public class Person
{
    private string _name = string.Empty;
    private string? _surname;

    public string Name
    {
        get => _name;
        set
        {
            CheckText(value, 3, 30, nameof(Name));
            _name = value;
        }
    }

    public string? Surname
    {
        get => _surname;
        set
        {
            CheckText(value, 3, 35, nameof(Surname));
            _surname = value;
        }
    }

    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public Person(string name, string surname, int age) : this(name, age)
    {
        Surname = surname;
    }

    private static void CheckText(string? value, int min, int max, string field)
    {
        if (value == null || value.Length < min || value.Length > max)
        {
            throw new ArgumentException($"{field} minimum {min}, maksimum {max} hərfdən ibarət olmalıdır.");
        }

        if (!value.All(char.IsLetter))
        {
            throw new ArgumentException($"{field} yalnız hərflərdən ibarət olmalıdır.");
        }

        if (!char.IsUpper(value[0]))
        {
            throw new ArgumentException($"{field} böyük hərf ilə başlamalıdır.");
        }
    }

    public override string ToString()
    {
        return $"Ad: {Name}\nSoyad: {Surname ?? "-"}\nYaş: {Age}";
    }
}
