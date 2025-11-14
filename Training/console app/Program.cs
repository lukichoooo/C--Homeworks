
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
            new Department(4, "Marketing"),
            new Department(100, "Meth Lab")
        };
        //
        // var res = departments.Join(employees,
        //         dep => dep.Id,
        //         emp => emp.DepartmentId,
        //         (dep, emp) => new
        //         {
        //             Name = emp.Name,
        //             Department = dep.Name
        //         });
        //
        // var res_2 = from dep in departments
        //             join emp in employees
        //             on dep.Id equals emp.DepartmentId
        //             select new
        //             {
        //                 Name = emp.Name,
        //                 Department = dep.Name
        //             };


        var res = departments.GroupJoin(employees,
                dep => dep.Id,
                emp => emp.DepartmentId,
                (dep, employeesGroup) => new
                {
                    employeesGroup = employeesGroup,
                    Department = dep.Name
                });


        var res_2 = from dep in departments
                    join emp in employees
                    on dep.Id equals emp.DepartmentId
                    into employeesGroup
                    select new
                    {
                        employeesGroup = employeesGroup,
                        Department = dep.Name
                    };

        var list1 = res.ToList();
        var list2 = res_2.ToList();

        bool equal =
            list1.Count == list2.Count &&
            list1.Zip(list2).All(pair =>
                pair.First.Department == pair.Second.Department &&
                pair.First.employeesGroup.Select(e => e.Id).OrderBy(x => x)
                    .SequenceEqual(pair.Second.employeesGroup.Select(e => e.Id).OrderBy(x => x))
            );

        Console.WriteLine(equal);

    }
}
