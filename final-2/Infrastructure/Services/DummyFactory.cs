using System;
using System.Linq;
using System.Reflection;

namespace Infrastructure.Services
{
    public static class DummyFactory
    {
        public static T CreateDummy<T>()
        {
            var type = typeof(T);
            var ctor = type.GetConstructors().FirstOrDefault();
            if (ctor == null)
                throw new InvalidOperationException($"No public constructor found for {type.Name}");

            var parameters = ctor.GetParameters()
                .Select(p => GetDefaultValue(p.ParameterType))
                .ToArray();

            return (T)ctor.Invoke(parameters);
        }

        private static object? GetDefaultValue(Type t)
        {
            if (t == typeof(string)) return "dummy";
            if (t == typeof(int)) return 0;
            if (t == typeof(decimal)) return 0m;
            if (t == typeof(bool)) return false;
            if (t == typeof(DateTime)) return DateTime.MinValue;
            if (t.IsEnum) return Enum.GetValues(t).GetValue(0);
            if (t.IsValueType) return Activator.CreateInstance(t);
            return null;
        }
    }
}

