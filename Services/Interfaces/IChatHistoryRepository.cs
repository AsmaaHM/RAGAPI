using Microsoft.Extensions.AI;

namespace RAGAPI.Services.Interfaces;

public interface IChatHistoryRepository
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task CreateConversationAsync(string conversationId, CancellationToken cancellationToken = default);
    Task<List<ChatMessage>?> GetMessagesAsync(string conversationId, CancellationToken cancellationToken = default);
    Task AddMessagesAsync(string conversationId, IReadOnlyCollection<ChatMessage> messages, CancellationToken cancellationToken = default);
}
