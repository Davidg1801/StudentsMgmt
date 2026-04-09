namespace StudentsMgmt.Core.Entities;

public class Student
{
    public Guid Uuid { get; init; }
    public string Name { get; set; }

    public Student(Guid uuid, string name)
    {
        this.Uuid = uuid;
        this.Name = name;
    }

    public static Student CreateStudent(Guid uuid, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Imie nie moze byc puste");
        return new Student(uuid, name);
    }

}