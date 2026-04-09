using StudentsMgmt.Core.Entities;
using StudentsMgmt.Core.Interfaces;

namespace StudentsMgmt.Infrastructure.Data;

public class ProgresRepository : IStudentRepository
{
    void IStudentRepository.Add(Student student)
    {
        throw new NotImplementedException();
    }

    void IStudentRepository.Delete(int id)
    {
        throw new NotImplementedException();
    }

    IEnumerable<Student> IStudentRepository.GetAll()
    {
        throw new NotImplementedException();
    }

    Student? IStudentRepository.GetById(int id)
    {
        throw new NotImplementedException();
    }

    void IStudentRepository.Load()
    {
        throw new NotImplementedException();
    }

    void IStudentRepository.Save()
    {
        throw new NotImplementedException();
    }
}