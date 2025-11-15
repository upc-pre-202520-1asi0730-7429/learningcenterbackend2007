namespace learningcenterplatform.Publishing.Domain.Model.ValueObjects;

public interface IPublishable
{
    void SentToEdit();
    void SendToApproval();
    void ApproveAndLock();
    void Reject();
    void ReturnToEdit();
}