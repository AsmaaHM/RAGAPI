namespace RAGAPI.Services.Interfaces
{
    public interface IChatService
    {
        Task<string> StartConversationAsync(CancellationToken cancellationToken);
        Task<string> SendMessageAsync(string conversationId, string message, CancellationToken cancellationToken);
    }
}
