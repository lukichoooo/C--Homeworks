
using System.Runtime.CompilerServices;

class Teacher
{
    public string name { get; set; }
    public string status { get; set; }

    public void evaluateStudent(Student student)
    {
        string subject = student.getRandomSubject();
        switch (subject)
        {
            case "Math":
                Console.WriteLine(Random.Shared.Next(1, 50) + Random.Shared.Next(1, 50));
                break;
            case "Chemistry":
                string[] formulas = { "H20 + H3D", "3Ds + PS5" };
                Console.WriteLine(formulas[Random.Shared.Next(0, formulas.Length)]);
                break;
            case "English":
                string[] phrases = {
                    "They asked me how well I understood theoretical physics, I said I have a theoretical degree in physics, they said welcome aboard",
                    "Everything that lives is designed to end, we are propetually trapped, in a never ending spiral of life and death"
                     };
                Console.WriteLine(phrases[Random.Shared.Next(0, phrases.Length)]);
                break;
            default:
                Console.WriteLine($"The Student is Not Competent in {subject}");
                break;
        }
    }
}

class Student
{
    public string name { get; set; }
    public int age { get; set; }
    public int enrollementYear { get; set; }

    public string getRandomSubject()
    {
        string[] subjects = { "Math", "Physics", "Chemistry", "Biology", "English" };
        return subjects[Random.Shared.Next(subjects.Length)];
    }

    public int getExpectedGraduation()
    {
        return enrollementYear + 4;
    }
}


class MainClass2
{

    public static void Main(string[] args)
    {
        Student s1 = new Student { name = "Alice", age = 20, enrollementYear = 2022 };
        Student s2 = new Student { name = "Bob", age = 22, enrollementYear = 2021 };

        Console.WriteLine("Student Tests:");
        Console.WriteLine($"{s1.name} random subject: {s1.getRandomSubject()}");
        Console.WriteLine($"{s1.name} expected graduation: {s1.getExpectedGraduation()}");
        Console.WriteLine($"{s2.name} expected graduation: {s2.getExpectedGraduation()}");
        Console.WriteLine();

        Teacher t1 = new Teacher { name = "Mr. Smith", status = "Professor" };
        Teacher t2 = new Teacher { name = "Dr. Johnson", status = "Lecturer" };

        Console.WriteLine("Teacher Tests:");
        Console.WriteLine($"{t1.name} evaluates {s1.name}:");
        t1.evaluateStudent(s1);
        Console.WriteLine($"{t2.name} evaluates {s2.name}:");
        t2.evaluateStudent(s2);

        Console.WriteLine("\nMultiple random evaluations:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"{s1.name} evaluation #{i + 1}: ");
            t1.evaluateStudent(s1);
        }
    }


}