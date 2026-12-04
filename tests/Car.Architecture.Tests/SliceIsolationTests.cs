using System.Reflection;
using Car.Domain.Common;

namespace Car.Architecture.Tests;

/// <summary>
/// Layers hold every slice, so isolation is by namespace: code in <c>Car.Application.Raise</c>
/// must not use types from <c>Car.Application.Workflow</c>, and so on. This keeps five owners independent.
/// Shared types belong in <c>Common</c>, <c>Abstractions</c> or <c>Messaging</c>.
/// </summary>
public class SliceIsolationTests
{
    private static readonly string[] Slices = ["Access", "Raise", "Workflow", "Evidence", "Activity"];

    private static readonly Assembly[] Layers =
    [
        typeof(Result).Assembly,
        typeof(Car.Application.DependencyInjection).Assembly,
        typeof(Car.Infrastructure.DependencyInjection).Assembly,
        typeof(Program).Assembly,
    ];

    private const BindingFlags Declared =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    [Fact]
    public void A_slice_never_uses_types_from_another_slice()
    {
        var violations = new List<string>();

        foreach (var type in Layers.SelectMany(a => a.GetTypes()))
        {
            var own = SliceOf(type);
            if (own is null)
            {
                continue;
            }

            foreach (var used in UsedTypes(type))
            {
                var other = SliceOf(used);
                if (other is not null && other != own)
                {
                    violations.Add($"{type.FullName} ({own}) uses {used.FullName} ({other})");
                }
            }
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    private static string? SliceOf(Type type)
    {
        var ns = type.Namespace;
        if (ns is null)
        {
            return null;
        }

        var segments = ns.Split('.');
        return Slices.FirstOrDefault(s => segments.Contains(s) && segments.Length >= 3 && segments[0] == "Car");
    }

    private static IEnumerable<Type> UsedTypes(Type type)
    {
        var found = new List<Type>();

        foreach (var field in type.GetFields(Declared))
        {
            Flatten(field.FieldType, found);
        }

        foreach (var property in type.GetProperties(Declared))
        {
            Flatten(property.PropertyType, found);
        }

        foreach (var constructor in type.GetConstructors(Declared))
        {
            foreach (var parameter in constructor.GetParameters())
            {
                Flatten(parameter.ParameterType, found);
            }
        }

        foreach (var method in type.GetMethods(Declared))
        {
            Flatten(method.ReturnType, found);
            foreach (var parameter in method.GetParameters())
            {
                Flatten(parameter.ParameterType, found);
            }
        }

        return found;
    }

    private static void Flatten(Type type, List<Type> into)
    {
        if (type.HasElementType)
        {
            Flatten(type.GetElementType()!, into);
            return;
        }

        into.Add(type);
        if (type.IsGenericType)
        {
            foreach (var argument in type.GetGenericArguments())
            {
                Flatten(argument, into);
            }
        }
    }
}
