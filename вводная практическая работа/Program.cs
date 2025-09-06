using System.Xml.Linq;
using вводная_практическая_работа;

List<StudentsList> students = new List<StudentsList>();

Console.WriteLine("1 - ввод студентов");
string otvet = Console.ReadLine();

if (otvet == "1")
{
    Console.WriteLine("Введите имена студентов (или 'стоп' для завершения): ");

    while (true)
    {
        Console.WriteLine("Имя: ");
        string name = Console.ReadLine();

        if (name.ToLower() == "стоп")
        {
            break;
        }

        Console.WriteLine("Возраст: ");
        int age = Convert.ToInt32(Console.ReadLine());

        students.Add(new StudentsList(name, age));
    }

    Console.WriteLine("Список студентов:");
    foreach (var student in students)
    {
        Console.WriteLine(student.ToString());
    }
}
else
{
    Console.WriteLine("Ошибка");
    Console.ReadKey();
}
