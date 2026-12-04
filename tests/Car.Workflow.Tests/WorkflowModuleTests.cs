using Car.Workflow;

namespace Car.Workflow.Tests;

public class WorkflowModuleTests
{
    [Fact]
    public void Module_is_named_after_its_slice()
    {
        var module = new WorkflowModule();

        Assert.Equal("Workflow", module.Name);
    }
}
