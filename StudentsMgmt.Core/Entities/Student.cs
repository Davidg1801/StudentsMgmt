namespace StudentsMgmt.Core.Entities;

public class Student
{
    private static int _lastId = 0;
    public int Id { get; set; }
    public string Name { get; set; }
    private Student(int id, string name)
    {
        this.Id = id;
        this.Name = name;
    }

    public static Student CreateStudent(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Imie nie moze byc puste");
        return new Student(++_lastId, name);
    }

}