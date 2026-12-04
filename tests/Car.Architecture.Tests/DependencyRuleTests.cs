using System.Reflection;
using Car.Domain.Common;

namespace Car.Architecture.Tests;

/// <summary>
/// Clean Architecture rule: dependencies point inward.
/// Domain  ->  nothing.   Application  ->  Domain.   Infrastructure  ->  Application.   Web  ->  all.
/// </summary>
public class DependencyRuleTests
{
    private static readonly Assembly Domain = typeof(Result).Assembly;
    private static readonly Assembly Application = typeof(Car.Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(Car.Infrastructure.DependencyInjection).Assembly;

    private static IReadOnlyList<string> References(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

    [Fact]
    public void Domain_references_no_other_project_and_no_framework_beyond_the_base_library()
    {
        var offenders = References(Domain)
            .Where(n => n.StartsWith("Car.", StringComparison.Ordinal)
                || n.StartsWith("Microsoft.", StringComparison.Ordinal))
            .ToList();

        Assert.True(offenders.Count == 0, "Domain must be pure: " + string.Join(", ", offenders));
    }

    [Fact]
    public void Application_references_only_Domain_and_never_the_web_stack()
    {
        var refs = References(Application);

        Assert.DoesNotContain("Car.Infrastructure", refs);
        Assert.DoesNotContain("Car.Web", refs);
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore.Sqlite", refs);
    }

    [Fact]
    public void Infrastructure_never_references_Web()
    {
        Assert.DoesNotContain("Car.Web", References(Infrastructure));
    }

    [Fact]
    public void Web_composes_Application_and_Infrastructure()
    {
        var refs = References(typeof(Program).Assembly);

        Assert.Contains("Car.Application", refs);
        Assert.Contains("Car.Infrastructure", refs);
    }
}
