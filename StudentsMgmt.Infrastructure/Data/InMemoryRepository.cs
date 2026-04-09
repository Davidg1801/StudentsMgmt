using StudentsMgmt.Core.Entities;
using StudentsMgmt.Core.Interfaces;
namespace StudentsMgmt.Infrastructure.Data;

public class InMemoryRepository : IStudentRepository
{
    private readonly List<Student> _students = new List<Student>();

    void IStudentRepository.Add(Student student) => _students.Add(student);

    void IStudentRepository.Delete(Guid uuid) => _students.RemoveAll(s => s.Uuid == uuid);

    IEnumerable<Student> IStudentRepository.GetAll() => _students;
    Student? IStudentRepository.GetById(Guid uuid) => _students.FirstOrDefault(s => s.Uuid == uuid);

    void IStudentRepository.Load()
    {

    }

    void IStudentRepository.Save()
    {

    }
}
