namespace RAGAPI.Models;

public sealed class ChatMessageEntity
{
    public long Id { get; set; }

    public string ConversationId { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public string MessageJson { get; set; } = null!;

    public ConversationEntity Conversation { get; set; } = null!;
}
