using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using RAGAPI.Data;
using RAGAPI.Models;
using RAGAPI.Services.Interfaces;

namespace RAGAPI.Services.Implementations;

public sealed class EfChatHistoryRepository(ChatHistoryDbContext dbContext) : IChatHistoryRepository
{
    public Task InitializeAsync(CancellationToken cancellationToken = default)
        => dbContext.Database.EnsureCreatedAsync(cancellationToken);

    public async Task CreateConversationAsync(
        string conversationId,
        CancellationToken cancellationToken = default)
    {
        dbContext.Conversations.Add(new ConversationEntity { ConversationId = conversationId });
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ChatMessage>?> GetMessagesAsync(
        string conversationId,
        CancellationToken cancellationToken = default)
    {
        var conversationExists = await dbContext.Conversations
            .AnyAsync(conversation => conversation.ConversationId == conversationId, cancellationToken);

        if (!conversationExists)
        {
            return null;
        }

        var messageJson = await dbContext.ChatMessages
            .AsNoTracking()
            .Where(message => message.ConversationId == conversationId)
            .OrderBy(message => message.CreatedAtUtc)
            .ThenBy(message => message.Id)
            .Select(message => message.MessageJson)
            .ToListAsync(cancellationToken);

        return messageJson
            .Select(json => JsonSerializer.Deserialize<ChatMessage>(json, AIJsonUtilities.DefaultOptions)
                ?? throw new JsonException("A stored chat message deserialized to null."))
            .ToList();
    }

    public async Task AddMessagesAsync(
        string conversationId,
        IReadOnlyCollection<ChatMessage> messages,
        CancellationToken cancellationToken = default)
    {
        if (messages.Count == 0)
        {
            return;
        }

        dbContext.ChatMessages.AddRange(messages.Select(message => new ChatMessageEntity
        {
            ConversationId = conversationId,
            MessageJson = JsonSerializer.Serialize(message, AIJsonUtilities.DefaultOptions)
        }));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
