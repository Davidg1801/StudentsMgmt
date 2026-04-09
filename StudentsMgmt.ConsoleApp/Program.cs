using StudentsMgmt.Core.Services;
using StudentsMgmt.Infrastructure.Data;
using StudentsMgmt.Core.Interfaces;
namespace StudentsMgmt.ConsoleApp;

public class Program
{
    static void Main(string[] args)
    {
        IStudentRepository repo = new InMemoryRepository();
        StudentService service = new StudentService(repo);
        ConsoleInterface ui = new ConsoleInterface(service);

        ui.Run();
    }
}
