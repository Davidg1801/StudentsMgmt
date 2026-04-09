using StudentsMgmt.Core.Entities;
using StudentsMgmt.Core.Interfaces;
namespace StudentsMgmt.Infrastructure.Data;

public class InMemoryRepository : IStudentRepository
{
    private readonly List<Student> _students = new List<Student>();

    void IStudentRepository.Add(Student student) => _students.Add(student);

    void IStudentRepository.Delete(int id) => _students.RemoveAll(s => s.Id == id);

    IEnumerable<Student> IStudentRepository.GetAll() => _students;
    Student? IStudentRepository.GetById(int id) => _students.FirstOrDefault(s => s.Id == id);

    void IStudentRepository.Load()
    {

    }

    void IStudentRepository.Save()
    {

    }
}
