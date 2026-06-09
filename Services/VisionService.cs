using AIIntegeration.Models;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;


namespace AIIntegeration.Services
{
    public class VisionService
    {
        private readonly ChatClient _chat;

        public VisionService(OpenAIClient openAIClient, IOptions<AISettings> settings)
        {
            _chat = openAIClient.GetChatClient(settings.Value.Model);
        }

        public async Task<string> AnalyzeAsync(byte[] imageBytes, string mediaType, string question)
        {
            var message = new List<ChatMessage>
            {
                new UserChatMessage(ChatMessageContentPart.CreateTextPart(question),
                ChatMessageContentPart.CreateImagePart(BinaryData.FromBytes(imageBytes), mediaType))
            };

            var completion = await _chat.CompleteChatAsync(message);
            return completion.Value.Content[0].Text;
        }
    }
}
