using StudentsMgmt.Core.Entities;
namespace StudentsMgmt.Core.Interfaces;

public interface IStudentRepository
{
    IEnumerable<Student> GetAll();

    Student? GetById(Guid uuid);
    void Add(Student student);
    void Delete(Guid uuid);
    public void Save();
    public void Load();
}