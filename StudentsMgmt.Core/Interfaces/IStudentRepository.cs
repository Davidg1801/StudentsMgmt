using StudentsMgmt.Core.Entities;
namespace StudentsMgmt.Core.Interfaces;

public interface IStudentRepository
{
    IEnumerable<Student> GetAll();

    Student? GetById(int id);
    void Add(Student student);
    void Delete(int id);
    public void Save();
    public void Load();
}