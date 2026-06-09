namespace AIIntegeration.Models
{
    public class AISettings
    {
        public string Provider { set; get; } = "GitHubModels";
        public string Model { set; get; } = "openai/gpt-4o-mini";
        public string VisionModel { set; get; } = "openai/gpt-4o";
        public string ApiKey { set; get; } = string.Empty;
    }
}
