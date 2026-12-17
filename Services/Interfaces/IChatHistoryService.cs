using RAGAPI.Models;
using Microsoft.Extensions.AI;

namespace RAGAPI.Services.Interfaces
{
    public interface IChatHistoryService
    {
        Task<ChatHistory?> GetChatHistoryAsync(string conversationId, CancellationToken cancellationToken);
        Task AddNewChatHistoryAsync(string conversationId, CancellationToken cancellationToken);
        Task AddMessagesAsync(string conversationId, IReadOnlyCollection<ChatMessage> messages, CancellationToken cancellationToken);
    }
}
