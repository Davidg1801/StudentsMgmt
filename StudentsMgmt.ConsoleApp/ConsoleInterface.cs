using System.Numerics;
using System.Text;
using StudentsMgmt.Core.Services;
namespace StudentsMgmt.ConsoleApp;

public class ConsoleInterface
{
    private readonly StudentService _studentService;

    public ConsoleInterface(StudentService studentService)
    {
        _studentService = studentService;
    }

    public void Run()
    {
        ConsoleKeyInfo keyChoice;

        do
        {
            Console.Clear();
            Console.WriteLine("--- System do zarzadzania studentami ---");
            Console.WriteLine("--- Nacisnij: ");
            Console.WriteLine("1: Dodaj nowego studenta. ");
            Console.WriteLine("2: Przegladaj studentow. ");
            Console.WriteLine("3: Usun studenta. ");
            Console.WriteLine("0: Zakoncz program. ");

            keyChoice = Console.ReadKey(true);

            switch (keyChoice.KeyChar)
            {
                case '1':
                    CreateNewStudent();
                    break;
                case '2':
                    ShowStudents();
                    break;
                case '3':
                    DeleteStudents();
                    break;
            }
        }
        while (keyChoice.KeyChar != '0');
    }

    public void CreateNewStudent()
    {
        StringBuilder name = new StringBuilder();
        ConsoleKeyInfo keyInfo;
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("-----------------------");
            Console.WriteLine($"Aktualne imie: {name}");
            Console.WriteLine("-----------------------");

            keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                exit = true;
            }
            else if (keyInfo.Key == ConsoleKey.Enter)
            {
                if (name.Length > 0)
                {
                    AcceptOrCancelComponent(
                        onAccept: () =>
                        {
                            _studentService.AddStudent(name.ToString());
                            Console.WriteLine("\nStudent dodany pomyślnie! Nacisnij dowolny klawisz...");
                            Console.ReadKey();
                            exit = true;
                        },
                        onCancel: () =>
                        { }
                        );
                }
                else
                {
                    Console.WriteLine("\nBłąd: Imię nie może być puste!");
                    Thread.Sleep(1000);
                }
            }
            else if (keyInfo.Key == ConsoleKey.Backspace && name.Length > 0)
            {
                name.Remove(name.Length - 1, 1);
            }
            else if (char.IsLetter(keyInfo.KeyChar) || keyInfo.Key == ConsoleKey.Spacebar)
            {
                name.Append(keyInfo.KeyChar);
            }
        }
    }

    public void ShowStudents()
    {
        Console.Clear();
        ListStudentsComponent();
        PressAnyButtonComponent();
    }

    public void DeleteStudents()
    {
        StringBuilder studentId = new StringBuilder("");
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            ListStudentsComponent(studentId.ToString(), out string toDelStudentId);
            Console.WriteLine("Podaj UUID studenta którego chcesz usunąć?");
            Console.WriteLine($"UUID: {studentId}");
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            if (keyInfo.Key == ConsoleKey.Enter && studentId.ToString().Length > 0)
            {
                if (Guid.TryParse(toDelStudentId.ToString(), out Guid parsedGuid))
                {
                    var student = _studentService.GetStudent(parsedGuid);
                    if (student != null)
                    {
                        Console.WriteLine($"Czy na pewno chcesz usunac studenta (UUID: {student.Uuid} : Name: {student.Name})?");
                        AcceptOrCancelComponent(
                            onAccept: () =>
                            {
                                _studentService.DeleteStudent(parsedGuid);
                                Console.WriteLine("\nStudent został usunięty");
                                Thread.Sleep(1000);
                                studentId.Clear();

                            }
                            , onCancel: () =>
                            {
                                Console.WriteLine("\nAnulowano usuwanie");
                                Thread.Sleep(1000);
                                studentId.Clear();
                            }
                        );
                    }
                    else
                    {
                        Console.WriteLine($"\nNie znaleziono studenta o Uuid: {studentId}");
                        Thread.Sleep(1000);
                        studentId.Clear();
                    }
                }
                else
                {
                    Console.WriteLine("\nWpisany tekst nie jest poprawnym formatem UUID!");
                    Thread.Sleep(1500);
                    studentId.Clear();
                }
            }
            else if (keyInfo.Key == ConsoleKey.Escape)
            {
                exit = true;
            }
            else if (keyInfo.Key == ConsoleKey.Backspace && studentId.Length > 0)
            {
                studentId.Remove(studentId.Length - 1, 1);
            }
            else
            {
                if (Char.IsLetterOrDigit(keyInfo.KeyChar) || keyInfo.KeyChar == '-')
                {
                    studentId.Append(keyInfo.KeyChar);
                }
            }
        }
    }

    public void AcceptOrCancelComponent(Action onAccept, Action onCancel)
    {
        Console.WriteLine("\n[POTWIERDZENIE]: (Enter = Zatwierdz, Esc = Anuluj/Cofnij)");
        ConsoleKeyInfo confirmKey = Console.ReadKey(true);
        if (confirmKey.Key == ConsoleKey.Escape)
        {
            onCancel?.Invoke();
        }
        else if (confirmKey.Key == ConsoleKey.Enter)
        {
            onAccept?.Invoke();
        }
    }

    public void ListStudentsComponent()
    {

        Console.WriteLine("--- LISTA STUDENTÓW ---");
        Console.WriteLine("-----------------------");
        var students = _studentService.GetAllStudents();
        foreach (var student in students)
        {
            Console.WriteLine($"\t UUID: {student.Uuid} \t: Name: {student.Name}");
        }
        if (!students.Any())
        {
            Console.WriteLine("Brak studentow");
        }
    }

    public void ListStudentsComponent(string uuid, out string firstUuid)
    {

        Console.WriteLine("--- LISTA STUDENTÓW ---");
        Console.WriteLine("-----------------------");
        var students = _studentService.GetAllStudents();
        var filteredStudents = students.Where(s => string.IsNullOrEmpty(uuid) || s.Uuid.ToString().Contains(uuid, StringComparison.Ordinal)).ToList();
        foreach (var student in filteredStudents)
        {
            Console.WriteLine($"\t UUID: {student.Uuid} \t: Name: {student.Name}");
        }
        if (filteredStudents.Count() == 1)
            firstUuid = filteredStudents.First().Uuid.ToString();
        else
            firstUuid = "";
        if (!filteredStudents.Any() && students.Any())
        {
            Console.WriteLine("Brak studentow o podanym UUID");
        }
        if (!students.Any())
        {
            Console.WriteLine("Brak studentow");
        }
    }
    public void PressAnyButtonComponent()
    {
        Console.WriteLine("-----------------------");
        Console.WriteLine("\nNacisnij dowolny klawisz, aby wrocic...");
        Console.ReadKey(true);
    }
}