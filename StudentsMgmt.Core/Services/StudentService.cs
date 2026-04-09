using System.Linq;
using StudentsMgmt.Core.Interfaces;
using StudentsMgmt.Core.Entities;

namespace StudentsMgmt.Core.Services;

public class StudentService
{
    private readonly IStudentRepository _repository;
    //private readonly List<Student> _students = new List<Student>();

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }
    public void AddStudent(Guid uuid, string name)
    {
        var newStudent = Student.CreateStudent(uuid, name);
        _repository.Add(newStudent);
    }

    public IEnumerable<Student> GetAllStudents()
    {
        //return _students.AsReadOnly();
        return _repository.GetAll();
    }

    public void DeleteStudent(Guid uuid)
    {
        //var student = _students.FirstOrDefault(s => s.Id == id);
        var student = _repository.GetById(uuid);
        if (student != null)
        {
            _repository.Delete(uuid);
        }
    }

    public Student? GetStudent(Guid uuid)
    {
        return _repository.GetById(uuid);
    }
}