using System.Text.RegularExpressions;

namespace ClassTasks4.Task3;

public class Student
{
    private string _fullname = string.Empty;
    private string _groupNo = string.Empty;

    public string Fullname
    {
        get => _fullname;
        set
        {
            if (!Regex.IsMatch(value, @"^\p{L}+ \p{L}+\z"))
            {
                throw new ArgumentException("Fullname ad + boşluq + soyad formatında olmalıdır.");
            }

            _fullname = value;
        }
    }

    public string GroupNo
    {
        get => _groupNo;
        set
        {
            if (!Regex.IsMatch(value, @"^\p{Lu}[1-9][0-9]{2}\z"))
            {
                throw new ArgumentException("GroupNo bir böyük hərf və 3 rəqəmli natural ədəddən ibarət olmalıdır.");
            }

            _groupNo = value;
        }
    }

    public int Age { get; set; }

    public Student(string fullname, string groupNo, int age)
    {
        Fullname = fullname;
        GroupNo = groupNo;
        Age = age;
    }

    public override string ToString()
    {
        return $"Ad Soyad: {Fullname}\nQrup: {GroupNo}\nYaş: {Age}";
    }
}
