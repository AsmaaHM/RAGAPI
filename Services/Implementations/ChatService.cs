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

        public string StartConversation()
        {
            var conversationId = Guid.NewGuid().ToString();
            _chatHistoryService.AddNewChatHistory(conversationId); 
            return conversationId; 
        }

        public async Task<string> SendMessageAsync(string conversationId, string message, CancellationToken cancellationToken)
        {
            var chatHistory = _chatHistoryService.GetChatHistory(conversationId);
            if(chatHistory == null)
                throw new KeyNotFoundException($"No chat history found for conversation ID: {conversationId}");

            chatHistory.Messages.Add(new ChatMessage(ChatRole.User, message));

            var chatOptions = new ChatOptions
            {
                Tools = [AIFunctionFactory.Create(_documentSearchTool.SearchDocumentsAsync)]
            };

            var response = await _chatClient.GetResponseAsync(
                chatHistory.Messages,
                chatOptions,
                cancellationToken);

            _chatHistoryService.UpdateChatHistory(conversationId, response);
            return response?.Messages.Where(m=> m.Role == ChatRole.Assistant)?.LastOrDefault().Text ?? "";
        }


    }
}
