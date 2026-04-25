using lesson_14.Domain.Model;
using lesson_14.Infrastructure;
using lesson_14.Infrastructure.Services;
var studentService = new StudentService();
System.Console.WriteLine(@"1 - Create a student
2 - Get list of students
3 - Update student
4 - Delete student");
int option = Convert.ToInt32(Console.ReadLine());
switch (option)
{
    case 1:
        System.Console.WriteLine("Enter student name:");
        var name = Console.ReadLine();
        System.Console.WriteLine("Enter student age:");
        var age = Convert.ToInt32(Console.ReadLine());
        System.Console.WriteLine("Enter student id:");
        var id = Convert.ToInt32(Console.ReadLine());
        var student = new Student(id, name, age);
        studentService.CreateStudent(student);
        break;
    case 2:
        System.Console.WriteLine(GetStudents());
        break;
    case 3:
        System.Console.WriteLine("Enter student id to remove:");
        var removeId = Convert.ToInt32(Console.ReadLine());
        studentService.DeleteStudent(removeId);
        break;
    case 4:
        System.Console.WriteLine("Enter ID: ");
        var Id = Convert.ToInt32(Console.ReadLine());
        System.Console.WriteLine("Enter new student name:");
        var newName = Console.ReadLine();
        System.Console.WriteLine("Enter new student age:");
        var newAge = Convert.ToInt32(Console.ReadLine());
        studentService.UpdateStudent(newName, newAge, Id);
        break;
    case 5:
        return;
    default:
        System.Console.WriteLine("Invalid option. Please try again.");
        break;

}