namespace ClassTasks4;

public class Student : Person
{
    private int _point;

    public int Point
    {
        get => _point;
        set
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentException("Point minimum 0, maksimum 100 olmalıdır.");
            }

            _point = value;
        }
    }

    public Student(string name, int age, int point) : base(name, age)
    {
        Point = point;
    }

    public Student(string name, string surname, int age, int point) : base(name, surname, age)
    {
        Point = point;
    }

    public override string ToString()
    {
        return $"{base.ToString()}\nBal: {Point}";
    }
}
