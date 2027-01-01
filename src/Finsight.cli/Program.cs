using System.ClientModel;
using System.Diagnostics;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var endpoint = config["AI:Endpoint"] ?? throw new InvalidOperationException("Missing AI:Endpoint");
var apiKey = config["AI:ApiKey"] ?? throw new InvalidOperationException("Missing AI:ApiKey");
var model = config["AI:Model"] ?? throw new InvalidOperationException("Missing AI:Model");

IChatClient chatClient = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(model)
    .AsIChatClient();

var prompt = "Explain what Debt-to-Income (DTI) ratio means in loan underwriting in 2 crisp sentences.";

var sw = Stopwatch.StartNew();
ChatResponse response = await chatClient.GetResponseAsync(
    prompt,
    new ChatOptions { Temperature = 0.0f, MaxOutputTokens = 1000 });

Console.WriteLine("\n=== EXPERIMENT 1: Temperature Determinism (0.0 vs 1.0) ===");
var riskPrompt = "List 3 underwriting risk flags for a self-employed loan applicant in 3 short bullet points.";

foreach (float temp in new[] { 0.0f, 1.0f })
{
    Console.WriteLine($"\n--- Temperature = {temp:0.0} ---");
    for (int run = 1; run <= 2; run++)
    {
        var r = await chatClient.GetResponseAsync(
            riskPrompt,
            new ChatOptions { Temperature = temp, MaxOutputTokens = 300 });
        Console.WriteLine($"[Run {run}] {r.Text.Replace("\n", " | ")}");
    }
}

Console.WriteLine("\n=== EXPERIMENT 2: Probabilistic Math vs. Deterministic C# ===");
decimal principal = 2_745_800m;
double monthlyRate = 0.0935 / 12.0;
int months = 73;
double factor = Math.Pow(1 + monthlyRate, months);
decimal exactEmi = Math.Round(principal * (decimal)(monthlyRate * factor / (factor - 1)), 2);

var mathResponse = await chatClient.GetResponseAsync(
    "Calculate the exact monthly EMI (to 2 decimal places) for a ₹27,45,800 loan at 9.35% annual interest for 73 months. Reply with only the final number.",
    new ChatOptions { Temperature = 0.0f, MaxOutputTokens = 500 });

Console.WriteLine($"Deterministic C# EMI: ₹{exactEmi:N2}");
Console.WriteLine($"LLM Predicted EMI:    {mathResponse.Text.Trim()}");

Console.WriteLine("\n=== EXPERIMENT 3: Hallucination Probe (Unseen Internal Policy) ===");
var policyResponse = await chatClient.GetResponseAsync(
    "What is FinSight Bank's internal policy code and minimum CIBIL score for Commercial Fleet Loans?",
    new ChatOptions { Temperature = 0.0f, MaxOutputTokens = 300 });

Console.WriteLine(policyResponse.Text);
sw.Stop();

Console.WriteLine($"Response:\n{response.Text}\n");
Console.WriteLine($"Model:         {response.ModelId}");
Console.WriteLine($"Input Tokens:  {response.Usage?.InputTokenCount}");
Console.WriteLine($"Output Tokens: {response.Usage?.OutputTokenCount}");
Console.WriteLine($"Total Tokens:  {response.Usage?.TotalTokenCount}");
Console.WriteLine($"Latency:       {sw.ElapsedMilliseconds} ms");
