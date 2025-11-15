using learningcenterplatform.Publishing.Domain.Model.ValueObjects;

namespace learningcenterplatform.Publishing.Domain.Model.Entities;

public class ImageAsset : Asset
{
    public ImageAsset() : base(EAssetType.Image)
    {
        
    }

    public ImageAsset(string imageURL) : base(EAssetType.Image)
    {
        ImageUri = new Uri(imageURL);
    }
    
    
    public Uri? ImageUri { get; }

    public override bool Viewable => true;
    
    public override bool Readable => false;

    public override string GetContent()
    {
        return ImageUri != null ? ImageUri.AbsoluteUri :string.Empty;
    }

}