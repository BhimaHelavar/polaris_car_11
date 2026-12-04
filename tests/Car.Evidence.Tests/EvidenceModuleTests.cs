using Car.Evidence;

namespace Car.Evidence.Tests;

public class EvidenceModuleTests
{
    [Fact]
    public void Module_is_named_after_its_slice()
    {
        var module = new EvidenceModule();

        Assert.Equal("Evidence", module.Name);
    }
}
