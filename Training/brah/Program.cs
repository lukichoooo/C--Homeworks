
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
using EpicClasses;


namespace EpicClasses
{
    [DescriptionAttribute("Calculate Mathematic Equations of 2 operands")]
    public class MathClass
    {
        [DescriptionAttribute("Add 2 numbers")]
        public int Sum(int a, int b) => a + b;

        [DescriptionAttribute("Subtract 2 numbers")]
        public int Sub(int a, int b) => a - b;

        [DescriptionAttribute("Multiply 2 numbers")]
        public int Mult(int a, int b) => a * b;
    }


    [DescriptionAttribute("Evaluate String")]
    public class StringClass
    {
        [DescriptionAttribute("Check if all chars are UpperCase in String")]
        public bool IsAllUpperCase(string s) => s == s.ToUpper();

        [DescriptionAttribute("Check if all chars are LowerCase in String")]
        public bool IsAllLower(string s) => s == s.ToLower();

        [DescriptionAttribute("Check if chars are LowerCase and Some are Upper in String")]
        public bool IsMixed(string s) => (s != s.ToUpper()) && (s != s.ToLower());
    }

}


[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class DescriptionAttribute : Attribute
{
    public string Description { get; } = "NaN";

    public DescriptionAttribute(string description)
    {
        Description = description;
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("-------- Classes:");

            Type type = typeof(MathClass);
            Assembly assembly = type.Assembly;
            IEnumerable<Type> fields = assembly.GetExportedTypes().Where(f => f.GetCustomAttribute<DescriptionAttribute>() is not null);

            Console.WriteLine("----------- Write the name of a class you want to use");
            foreach (var field in fields)
                Console.WriteLine($"{field.Name} -- {field.GetCustomAttribute<DescriptionAttribute>()!.Description}");

            string typeName = Console.ReadLine();

            Type? classType = fields.FirstOrDefault(f => f.Name == typeName);
            if (classType is null)
            {
                Console.WriteLine($"{typeName} is not a valid Type");
                break;
            }

            dynamic obj = Activator.CreateInstance(classType)!;

            Console.WriteLine("----------- Methods:");
            IEnumerable<MethodInfo> methods = classType.GetMethods().Where(m => m.GetCustomAttribute<DescriptionAttribute>() is not null);
            foreach (var m in methods)
                Console.WriteLine($"{m.Name} ----- {m.GetCustomAttribute<DescriptionAttribute>().Description}");

            Console.WriteLine("Write the name of a Method you want to use");
            string methodName = Console.ReadLine();

            MethodInfo? methodType = classType.GetMethod(methodName);
            if (methodType is null)
            {
                Console.WriteLine($"{methodType} is not a valid Method");
                break;
            }
            ParameterInfo[] methodParamInfos = methodType.GetParameters();
            ArrayList argsList = new ArrayList();
            foreach (var pm in methodParamInfos)
            {
                Type paramType = pm.ParameterType;
                if (paramType.IsByRef)
                    paramType = paramType.GetElementType(); // unwrap Int32&
                Console.WriteLine($"pleas input a value of type {paramType.Name}");
                string valRead = Console.ReadLine();
                object val = Convert.ChangeType(valRead, paramType);
                argsList.Add(val);
            }
            dynamic res = methodType.Invoke(obj, argsList.ToArray());

            Console.WriteLine(res);

            Console.ReadLine();
        }
    }
}
