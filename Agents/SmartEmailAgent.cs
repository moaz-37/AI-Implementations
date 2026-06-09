using Microsoft.Extensions.AI;
using System.ComponentModel;
using System.Text.Json;

namespace AIIntegeration.Agents
{
    public class SmartEmailAgent
    {
        public record EmailMessage(
            int Id,
            string From,
            string Subject,
            string Body,
            DateTime ReceivedAt
        );

        public record EmailAnalysis(
            int EmailId,
            string Subject,
            string From,
            string Summary,
            string Priority,   
            string Category    
        );


        public static readonly List<EmailMessage> _inbox = new()
        {
            new EmailMessage(
                1,
                "boss@company.com",
                "Urgent: Server Down in Production",
                "Hey team, our main production server has been throwing 500 errors since 3 AM. " +
                "Customers are complaining and we're losing revenue. Need someone to look at this ASAP. " +
                "Call me if you can't resolve within the hour.",
                DateTime.Now.AddHours(-1)
            ),
            new EmailMessage(
                2,
                "newsletter@techdigest.io",
                "Your Weekly Tech Digest – Top 10 AI Tools This Week",
                "Welcome to this week's edition! In this issue: OpenAI launches new model, " +
                "GitHub Copilot gets a major update, and why Rust is still growing. " +
                "Plus our sponsor: Use code DIGEST20 for 20% off DevTools Pro.",
                DateTime.Now.AddHours(-3)
            ),
            new EmailMessage(
                3,
                "hr@company.com",
                "Q3 Performance Review Meeting – Please Confirm",
                "Hi, your Q3 performance review is scheduled for Friday at 2:00 PM with your manager. " +
                "Please confirm your attendance by replying to this email. " +
                "The meeting will be held in Conference Room B or via Zoom if you're remote.",
                DateTime.Now.AddHours(-5)
            ),
            new EmailMessage(
                4,
                "support@stripe.com",
                "Action Required: Unusual Activity on Your Account",
                "We detected an unusual login attempt on your Stripe account from a new device in Egypt. " +
                "If this was you, no action is needed. If not, please reset your password immediately " +
                "and review your recent transactions.",
                DateTime.Now.AddHours(-2)
            ),
            new EmailMessage(
                5,
                "invoice@aws.amazon.com",
                "Your AWS Invoice for June 2025 – $312.47",
                "Your monthly AWS bill is ready. Total charges: $312.47. " +
                "Breakdown: EC2 $198.00, S3 $54.20, RDS $60.27. " +
                "Payment will be charged to your card on file on July 3rd.",
                DateTime.Now.AddDays(-1)
            ),
            new EmailMessage(
                6,
                "YourCoolFriend@gmail.com",
                "Yo yo yo yo",
                "it's your boy. why you aren't hitting me up? it's urgent",
                DateTime.Now.AddDays(-2)
            ),
        };

        private readonly IChatClient _chat;

        public SmartEmailAgent(IChatClient chat) => _chat = chat;

        public async Task<string> RunAsync(string userMessage)
        {
            var systemPrompt = """
            You are a smart email assistant that helps users manage their inbox.
            You have tools to list emails and analyze them.

            When asked to summarize or categorize emails:
            1. Use ListEmails to get the inbox.
            2. Use AnalyzeEmail for each email (or the ones the user asked about).
            3. Present the results in a clean, readable format grouped by priority.

            When analyzing, return JSON with this exact structure:
            {
                "Summary": "2-sentence max summary of the email content.",
                "Priority": "High | Medium | Low",
                "Category": "Support | Meeting | Newsletter | Finance | Security | General"
            }

            Priority rules:
            - High: urgent issues, security alerts, production problems, action required
            - Medium: meetings, invoices, requests needing a response
            - Low: newsletters, digests, promotional content

            After analysis, always present a final organized inbox view to the user.
            """;

            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, systemPrompt),
                new ChatMessage(ChatRole.User, userMessage),
            };

            var options = new ChatOptions
            {
                Tools =
                [
                    AIFunctionFactory.Create(ListEmails),
                    AIFunctionFactory.Create(AnalyzeEmail),
                    AIFunctionFactory.Create(GetEmailById),
                    AIFunctionFactory.Create(FilterByPriority),
                ]
            };

            var response = await _chat.GetResponseAsync(messages, options);
            return response.Text ?? "No response from agent.";
        }


        [Description("List all emails currently in the inbox with their id, sender, subject, and received time.")]
        private static IEnumerable<object> ListEmails() =>
            _inbox.Select(e => new
            {
                e.Id,
                e.From,
                e.Subject,
                ReceivedAt = e.ReceivedAt.ToString("g")
            });

        [Description("Get the full content of a single email by its id so it can be analyzed.")]
        private static object? GetEmailById(
            [Description("The id of the email to retrieve")] int id)
        {
            var email = _inbox.FirstOrDefault(e => e.Id == id);
            if (email is null) return null;

            return new
            {
                email.Id,
                email.From,
                email.Subject,
                email.Body,
                ReceivedAt = email.ReceivedAt.ToString("g")
            };
        }
        /*------------------------------------------------------------------*/
        [Description(
            "Analyze a single email and return a JSON object with Summary (2 sentences max), " +
            "Priority (High/Medium/Low), and Category (Support/Meeting/Newsletter/Finance/Security/General). " +
            "Call GetEmailById first to get the body, then pass it here for analysis.")]
        private static EmailAnalysis AnalyzeEmail(
            [Description("The email id")] int emailId,
            [Description(
            "The AI-generated JSON string with fields: Summary, Priority, Category. " +
            "Example: {\"Summary\":\"...\",\"Priority\":\"High\",\"Category\":\"Support\"}"
        )] string analysisJson)
        {
            var email = _inbox.FirstOrDefault(e => e.Id == emailId)
                        ?? throw new ArgumentException($"Email {emailId} not found.");

            EmailAnalysisResult parsed;
            try
            {
                var clean = analysisJson.Trim().TrimStart('`').TrimEnd('`');
                if (clean.StartsWith("json", StringComparison.OrdinalIgnoreCase))
                    clean = clean[4..].TrimStart();

                parsed = JsonSerializer.Deserialize<EmailAnalysisResult>(clean,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? throw new JsonException("Null result");
            }
            catch
            {
                parsed = new EmailAnalysisResult("Could not parse summary.", "Medium", "General");
            }

            return new EmailAnalysis(
                emailId,
                email.Subject,
                email.From,
                parsed.Summary,
                parsed.Priority,
                parsed.Category
            );
        }

        [Description("Filter emails in the inbox by priority level (High, Medium, or Low). " +
                        "Returns email ids and subjects matching that priority.")]
        private static IEnumerable<object> FilterByPriority(
            [Description("Priority level to filter by: High, Medium, or Low")] string priority)
        {
            return _inbox
                .Select(e => new { e.Id, e.Subject, e.From })
                .ToList();
        }

        private record EmailAnalysisResult(string Summary, string Priority, string Category);
    }
}
