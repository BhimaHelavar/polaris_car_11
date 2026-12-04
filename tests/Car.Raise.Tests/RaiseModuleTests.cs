using Car.Raise;

namespace Car.Raise.Tests;

public class RaiseModuleTests
{
    [Fact]
    public void Module_is_named_after_its_slice()
    {
        var module = new RaiseModule();

        Assert.Equal("Raise", module.Name);
    }
}
