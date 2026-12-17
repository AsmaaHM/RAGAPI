using RAGAPI.Models;
using RAGAPI.Services.Interfaces;
using Microsoft.Extensions.AI;

namespace RAGAPI.Services.Implementations
{
    public sealed class ChatHistoryService : IChatHistoryService
    {
        private readonly IChatHistoryRepository _repository;

        public ChatHistoryService(IChatHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<ChatHistory?> GetChatHistoryAsync(
            string conversationId,
            CancellationToken cancellationToken)
        {
            var messages = await _repository.GetMessagesAsync(conversationId, cancellationToken);
            return messages is null ? null : new ChatHistory
            {
                ConversationId = conversationId,
                Messages = messages
            };
        }

        public Task AddNewChatHistoryAsync(string conversationId, CancellationToken cancellationToken)
            => _repository.CreateConversationAsync(conversationId, cancellationToken);

        public Task AddMessagesAsync(
            string conversationId,
            IReadOnlyCollection<ChatMessage> messages,
            CancellationToken cancellationToken)
            => _repository.AddMessagesAsync(conversationId, messages, cancellationToken);
    }
}
