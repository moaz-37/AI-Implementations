using AIIntegeration.Models;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace AIIntegeration.Services
{
    public class ChatService
    {
        private readonly ChatClient _chat;

        public ChatService(OpenAIClient openAIClient, IOptions<AISettings> settings)
        {
            _chat = openAIClient.GetChatClient(settings.Value.Model);
        }
        public async Task<string> SendAsync(ChatRequest chatRequest)
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(chatRequest.SystemPrompt??"اتعامل كأنك صاحبي الانتيم، قاعدين مع بعض على القهوة بندردش في أي حاجة. خلي طريقتك شعبية، تلقائية، وكلامك فيه خفة دم مصرية، واستخدم مصطلحات القهوة والشارع العادية. فكك من الرسميات واللغة العربية الفصحى خالص، ورد عليا باللهجة المصرية 'العامية' كأننا بنرمي إيفيهات وبنحكي لبعض بجد.")
            };
            foreach(var msg in chatRequest.History)
            {
                messages.Add(msg.Role switch
                {
                    "user" => new UserChatMessage(msg.Content),
                    "assistant" => new AssistantChatMessage(msg.Content),
                    _ => new SystemChatMessage(msg.Content)
                });
            }
            messages.Add(new UserChatMessage(chatRequest.Message));

            var option = new ChatCompletionOptions
            {
                Temperature = chatRequest.Temperature
            };

            var completion = await _chat.CompleteChatAsync(messages, option);

            return completion.Value.Content[0].Text;
        }
    }
}
