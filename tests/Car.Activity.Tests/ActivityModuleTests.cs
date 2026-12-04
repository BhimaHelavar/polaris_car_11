using Car.Activity;

namespace Car.Activity.Tests;

public class ActivityModuleTests
{
    [Fact]
    public void Module_is_named_after_its_slice()
    {
        var module = new ActivityModule();

        Assert.Equal("Activity", module.Name);
    }
}
