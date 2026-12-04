using System.Reflection;
using Car.Access;
using Car.Activity;
using Car.Evidence;
using Car.Raise;
using Car.SharedKernel.Modules;
using Car.Workflow;

namespace Car.Architecture.Tests;

/// <summary>
/// These tests protect independent ownership: if one slice references another, the build fails
/// and the owner finds out before the merge, not after.
/// </summary>
public class SliceIsolationTests
{
    private static readonly Assembly[] Slices =
    [
        typeof(AccessModule).Assembly,
        typeof(RaiseModule).Assembly,
        typeof(WorkflowModule).Assembly,
        typeof(EvidenceModule).Assembly,
        typeof(ActivityModule).Assembly,
    ];

    private static readonly string[] SliceNames = Slices.Select(a => a.GetName().Name!).ToArray();

    [Fact]
    public void Slices_never_reference_other_slices()
    {
        foreach (var slice in Slices)
        {
            var self = slice.GetName().Name;
            var forbidden = slice.GetReferencedAssemblies()
                .Select(a => a.Name!)
                .Where(name => SliceNames.Contains(name) && name != self)
                .ToList();

            Assert.True(forbidden.Count == 0, $"{self} references {string.Join(", ", forbidden)}");
        }
    }

    [Fact]
    public void Slices_never_reference_the_web_host()
    {
        foreach (var slice in Slices)
        {
            var referencesHost = slice.GetReferencedAssemblies().Any(a => a.Name == "Car.Web");
            Assert.False(referencesHost, $"{slice.GetName().Name} must not reference Car.Web");
        }
    }

    [Fact]
    public void Shared_kernel_references_no_slice()
    {
        var kernel = typeof(IModule).Assembly;

        var forbidden = kernel.GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(name => name.StartsWith("Car.", StringComparison.Ordinal))
            .ToList();

        Assert.Empty(forbidden);
    }

    [Fact]
    public void Every_slice_exposes_exactly_one_module()
    {
        foreach (var slice in Slices)
        {
            var modules = slice.GetTypes()
                .Where(t => typeof(IModule).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
                .ToList();

            Assert.True(modules.Count == 1, $"{slice.GetName().Name} has {modules.Count} modules");
        }
    }

    [Fact]
    public void Module_catalog_lists_every_slice()
    {
        var registered = Car.Web.ModuleCatalog.All.Select(m => m.GetType().Assembly.GetName().Name).ToHashSet();

        Assert.Equal(SliceNames.ToHashSet(), registered);
    }
}
