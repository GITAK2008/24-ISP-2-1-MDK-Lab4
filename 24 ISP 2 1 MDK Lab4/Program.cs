using System.Collections;

Console.Write("Введите количество студентов:");
int n = int.Parse(Console.ReadLine()!);
Student<int>[] trains = new Student<int>[n];
for (int i = 0; i < trains.Length; i++)
{
    Console.Write("Введите номер группы:");
    int group_number = int.Parse(Console.ReadLine()!);
    Console.Write("Введите фамилию и инициалы:");
    string name_fio = Console.ReadLine()!;
    int[] grades = new int [5];
    for ( int j = 0; j < grades.Length; j++)
    {
        Console.Write("Введите оценку:");
        grades[i] = int.Parse(Console.ReadLine()!);
    }
    trains[i] = new Student<int>(group_number, name_fio, grades);
}
Array.Sort(trains);
foreach (var item in trains) Console.WriteLine(item);
Console.WriteLine();
Array.Sort(trains, new TrainCompareByTimeInt());
foreach (var item in trains) Console.WriteLine(item);
Console.WriteLine();
College<int> col = new College<int>(student);

var enumerator = trains.GetEnumerator();
while (enumerator.MoveNext())
{
    Console.WriteLine(enumerator.Current);
}

class College<T> : IEnumerable<Student<T>>
{
    private Student<T>[] student;
    public College(Student<T>[] _student)
    {
        student = _student;
    }

    public IEnumerator<Student<T>> GetEnumerator()
    {
        for (int i = 0; i < student.Length; i++)
        {
            yield return student[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    public void StudentByGrades(int [] grades)
    {
        for (int i = 0; i < student.Length; i++)
        {
            if (student[i].Grades > grades) Console.WriteLine(student[i]);
        }
    }
}

class Student<T> : ICloneable, IComparable
{
    public T Group_Number { get; }
    public string? Name_FIO { get; set; }
    public int[] Grades { get; set; }
    public Student(T group_number, string? name_fio, int [] grades)
    {
        Group_Number = group_number;
        Name_FIO = name_fio;
        Grades = grades;
    }
    public object Clone()
    {
        return new Student<T>(Group_Number, Name_FIO, Grades);
    }
    public int CompareTo(object? obj)
    {
        if (obj is Student<T> student) return Name_FIO!.CompareTo(student.Name_FIO);
        else throw new ArgumentException("Некорректное значение");
    }
    public override string? ToString()
    {
        return $"Номер группы:{Group_Number}, Фамилия и инициалы:{Name_FIO}, оценки:{Grades}";
    }
}
class TrainCompareByTimeInt : IComparer<Student<int>>
{
    public int Compare(Student<int>? x, Student<int>? y)
    {
        if (x is null || y is null)
            throw new ArgumentException("Некорректные значения");
        return x.Grades!.CompareTo(y.Grades);
    }
}

class RailwayStationEnumerator<T> : IEnumerator<Student<T>>
{
    private Student<T>[] student;
    private int position = -1;
    private Student<T> current;
    public RailwayStationEnumerator(Student<T>[] _student)
    {
        this.student = _student;
        current = default(Student<T>)!;
    }

    public Student<T> Current
    {
        get
        {
            if (position < 0 || position > student.Length)
                throw new InvalidOperationException();
            return current;
        }
    }

    object IEnumerator.Current => Current;

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public bool MoveNext()
    {
        position++;
        if (position <= student.Length)
        {
            current = student[position];
            return true;
        }
        current = default(Student<T>);
        return false;
    }

    public void Reset()
    {
        position = -1;
        current = default(Student<T>);
    }
}