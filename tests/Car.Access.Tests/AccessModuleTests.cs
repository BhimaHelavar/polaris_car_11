using Car.Access;

namespace Car.Access.Tests;

public class AccessModuleTests
{
    [Fact]
    public void Module_is_named_after_its_slice()
    {
        var module = new AccessModule();

        Assert.Equal("Access", module.Name);
    }
}
