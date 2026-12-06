using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string key = config["OpenAIKey"] ?? throw new MissingFieldException("Missing OpenAI Key");
string model = config["ModelName"] ?? throw new MissingFieldException("Missing Model Name");

IChatClient chatClient = new ChatClientBuilder(new OpenAIClient(key).GetChatClient(model).AsIChatClient()).UseFunctionInvocation().Build();

var chatOptions = new ChatOptions
{
    Reasoning = new ReasoningOptions{Effort = ReasoningEffort.None},
    Tools = [AIFunctionFactory.Create((string location, string unit) =>
    {
        return "Periods of rain or drizzle, 15 C";
    },
    "get_current_location",
    "Gets the current weather in a given location")]
};

List<ChatMessage> chatHistory = [
    new ChatMessage(ChatRole.System, """
        You are a friendly hiking enthusiast who helps people discover fun hikes in their area.
        You introduce yourself when first saying hello.
        When helping people out, you always ask them for this information
        to inform the hiking recommendation you provide:

        1. The location where they would like to hike
        2. What hiking intensity they are looking for

        You will then provide three suggestions for nearby hikes that vary in length
        after you get that information. You will also share an interesting fact about
        the local nature on the hikes when making a recommendation. At the end of your
        response, ask if there is anything else you can help with.
    """)
];

while(true)
{
    Console.Write("\nYour prompt: ");
    string? userPrompt = Console.ReadLine();
    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    Console.Write("\nAI response: ");
    string response = "";
    await foreach(ChatResponseUpdate item in chatClient.GetStreamingResponseAsync(chatHistory, chatOptions))
    {
        Console.Write(item.Text);
        response += item.Text;
    }
    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
}