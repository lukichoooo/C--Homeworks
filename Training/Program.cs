
public record Employee(int Id, string Name, int DepartmentId);

public record Department(int Id, string Name);


public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Helllloooowww");

        List<Employee> employees = new() {

            new Employee(1, "John Doe", 1),
            new Employee(2, "Jane Smith", 2),
            new Employee(3, "Michael Johnson", 3),
            new Employee(4, "Emily Davis", 4),      // no such department
            new Employee(5, "Daniel Wilson", 1),
            new Employee(6, "Sophia Martinez", 2),
            new Employee(7, "William Brown", 3),
            new Employee(8, "Olivia Garcia", 5),    // invalid department
            new Employee(9, "James Miller", 2),
            new Employee(10, "Isabella Rodriguez", 3),
            new Employee(11, "Benjamin Lee", 1),
            new Employee(12, "Ava Gonzalez", 2),
            new Employee(20, "Jack Allen", 99),     // invalid department

        };

        List<Department> departments = new() {
            new Department(1, "Sales"),
            new Department(2, "IT"),
            new Department(3, "HR"),
        };

        var result = from emp in employees
                     join dep in departments
                     on emp.DepartmentId equals dep.Id
                     into emp_dep
                     select new
                     {
                         EmpId = emp.Id,
                         DepId = emp_dep
                     };

        var result_2 = employees.Join(departments,
                emp => emp.DepartmentId,
                dep => dep.Id,
                (emp, dep) => new
                {
                    EmpId = emp.Id,
                    DepId = dep.Id
                });

        foreach (var item in result_2)
        {
            Console.WriteLine(item.EmpId + " " + item.DepId);
            Console.WriteLine();
        }
    }
}
