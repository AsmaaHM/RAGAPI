using Microsoft.Extensions.AI;
using RAGAPI.Models;
using RAGAPI.Services.Interfaces;
using RAGAPI.Tools;

namespace RAGAPI.Services.Implementations
{
    public class ChatService : IChatService
    {

        private readonly IChatClient _chatClient;
        private readonly IChatHistoryService _chatHistoryService;
        private readonly DocumentSearchTool _documentSearchTool;

        public ChatService(
            IChatClient chatClient,
            IChatHistoryService chatHistoryService,
            DocumentSearchTool documentSearchTool)
        {
            _chatClient = chatClient;
            _chatHistoryService = chatHistoryService;
            _documentSearchTool = documentSearchTool;
        }

        public async Task<string> StartConversationAsync(CancellationToken cancellationToken)
        {
            var conversationId = Guid.NewGuid().ToString();
            await _chatHistoryService.AddNewChatHistoryAsync(conversationId, cancellationToken);
            return conversationId;
        }

        public async Task<string> SendMessageAsync(string conversationId, string message, CancellationToken cancellationToken)
        {
            var chatHistory = await _chatHistoryService.GetChatHistoryAsync(conversationId, cancellationToken);
            if (chatHistory is null)
            {
                throw new KeyNotFoundException($"No chat history found for conversation ID: {conversationId}");
            }

            var userMessage = new ChatMessage(ChatRole.User, message);
            chatHistory.Messages.Add(userMessage);
            await _chatHistoryService.AddMessagesAsync(conversationId, [userMessage], cancellationToken);

            var chatOptions = new ChatOptions
            {
                Tools = [AIFunctionFactory.Create(_documentSearchTool.SearchDocumentsAsync)]
            };

            var response = await _chatClient.GetResponseAsync(
                chatHistory.Messages,
                chatOptions,
                cancellationToken);

            chatHistory.Messages.AddMessages(response);
            await _chatHistoryService.AddMessagesAsync(conversationId, response.Messages.ToList(), cancellationToken);
            return response.Messages.LastOrDefault(message => message.Role == ChatRole.Assistant)?.Text ?? "";
        }


    }
}
