using learningcenterplatform.Publishing.Domain.Model.ValueObjects;
namespace learningcenterplatform.Publishing.Domain.Model.Entities;

public class VideoAsset : Asset
{
    public Uri? VideoUri { get; private set; }
    public override bool Readable => false;
    public virtual bool Viewable => false;
    
    public VideoAsset() : base(EAssetType.Video)
    {
        VideoUri = null;
    }

    public VideoAsset(string videoUri) : base(EAssetType.Video)
    {
        VideoUri = new Uri(videoUri);
    }
    
    

}