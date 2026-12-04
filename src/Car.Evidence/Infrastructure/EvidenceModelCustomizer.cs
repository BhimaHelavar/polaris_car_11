using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Car.Evidence.Infrastructure;

/// <summary>
/// Lets this module add its own table mappings to the shared CarDbContext. The context applies the
/// mappings found in its own assembly; this applies the ones found here, so the shared file is untouched.
/// </summary>
public sealed class EvidenceModelCustomizer(ModelCustomizerDependencies dependencies)
    : RelationalModelCustomizer(dependencies)
{
    public override void Customize(ModelBuilder modelBuilder, DbContext context)
    {
        base.Customize(modelBuilder, context);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EvidenceModelCustomizer).Assembly);
    }
}
