using Am.Features.Setup;

namespace Am.Orchestration;

public class InitializeWorkflow : IInitializeWorkflow
{
    private readonly IInstallerCreator _installerCreator;
    private readonly IBareCreator _bareCreator;
    private readonly IVersionUpWorkflow _versionUpWorkflow;

    public InitializeWorkflow(
        IInstallerCreator installerCreator,
        IBareCreator bareCreator,
        IVersionUpWorkflow versionUpWorkflow)
    {
        _installerCreator = installerCreator;
        _bareCreator = bareCreator;
        _versionUpWorkflow = versionUpWorkflow;
    }

    public void Execute()
    {
        _installerCreator.CreateInstaller();
        _bareCreator.CreateBare();
        _versionUpWorkflow.Execute();
    }
}