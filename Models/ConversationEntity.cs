namespace RAGAPI.Models;

public sealed class ConversationEntity
{
    public string ConversationId { get; set; } = null!;

    public List<ChatMessageEntity> Messages { get; set; } = [];
}
