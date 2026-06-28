using Am.Features.Setup;

namespace Am.Orchestration;

public class CreateConfigWorkflow : ICreateConfigWorkflow
{
    private readonly IAmConfigCreator _creator;

    public CreateConfigWorkflow(IAmConfigCreator creator)
    {
        _creator = creator;
    }

    public void Execute()
    {
        _creator.Create();
    }
}