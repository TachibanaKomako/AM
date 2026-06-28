using Am.Features.Publishing;
using Am.Features.Archiving;
using Am.Features.Uploading;
using Am.Features.FileManagement;
using Am.Features.Configuration;

namespace Am.Orchestration;

public class VersionUpWorkflow : IVersionUpWorkflow
{
    private readonly IPublisher _publisher;
    private readonly IZipper _zipper;
    private readonly IUploader _uploader;
    private readonly IFileDeleter _deleter;
    private readonly IIgnitionConfigUpdater _configUpdater;

    public VersionUpWorkflow(
        IPublisher publisher,
        IZipper zipper,
        IUploader uploader,
        IFileDeleter deleter,
        IIgnitionConfigUpdater configUpdater)
    {
        _publisher = publisher;
        _zipper = zipper;
        _uploader = uploader;
        _deleter = deleter;
        _configUpdater = configUpdater;
    }

    public void Execute()
    {
        _publisher.Publish();
        _zipper.Zip();
        _uploader.Upload();
        _deleter.Delete();
        _configUpdater.Update();
    }
}