using learningcenterplatform.Publishing.Domain.Model.ValueObjects;

namespace learningcenterplatform.Publishing.Domain.Model.Entities;

public partial class Asset(EAssetType type) : IPublishable
{
    public int Id { get;  }

    public AcmeAssetIdentifier AssetIdentifier { get; private set; } = new();
    
    public EAssetType Type { get; private set; } = type;

    public virtual bool Readable => false;
    
    public virtual bool Viewable => false;
    
    public EPublishingStatus Status { get; private set; }

    

    public void SendToApproval()
    {
        Status = EPublishingStatus.ReadyToApproval;
    }
    public void SentToEdit()
    {
        Status = EPublishingStatus.ReadyToEdit;
    }
    public void ApproveAndLock()
    {
        Status = EPublishingStatus.ApprovedAndLocked;
    }

    public void Reject()
    {
        Status = EPublishingStatus.Draft;
    }

    public void ReturnToEdit()
    {
        Status = EPublishingStatus.ReadyToEdit;        
    }
    
    public virtual object GetContent()
    {
        return string.Empty;
    }

    
}