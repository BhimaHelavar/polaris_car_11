using Car.Access;
using Car.Activity;
using Car.Evidence;
using Car.Raise;
using Car.SharedKernel.Modules;
using Car.Workflow;

namespace Car.Web;

/// <summary>
/// The only place that knows every slice. Adding a slice means adding one line here.
/// Slices themselves never reference each other.
/// </summary>
public static class ModuleCatalog
{
    public static IReadOnlyList<IModule> All { get; } =
    [
        new AccessModule(),
        new RaiseModule(),
        new WorkflowModule(),
        new EvidenceModule(),
        new ActivityModule(),
    ];
}
