using ChromaDB.Client;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.ComponentModel;
using Microsoft.KernelMemory.DataFormats.Office;
using Microsoft.KernelMemory.DataFormats.Pdf;


var ollamaUri = new Uri("http://localhost:11434");
IChatClient  chatClient = new OllamaApiClient(ollamaUri, "phi3");
IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = new OllamaApiClient(ollamaUri, "nomic-embed-text");

var chromaConfig = new ChromaConfigurationOptions(uri: "http://localhost:8000/api/v2/");
using var httpClient = new HttpClient();
var chromaClient = new ChromaClient(chromaConfig, httpClient);

var collection = await chromaClient.GetOrCreateCollectionAsync("my_bot_doc");
var collectionClient = new ChromaCollectionClient(collection, chromaConfig, httpClient);

var knowledge = new List<(string Id, string Text)>
{
    ("doc-1", "The project deadline is November 15."),
    ("doc-2", "Team standup meetings happen every morning at 10:00 AM."),
    ("doc-3", "The staging server URL is https://internal.local.")
};

Console.WriteLine("Saving Knowledge into ChromaDB........");
foreach (var item in knowledge)
{
    var vector = await embeddingGenerator.GenerateVectorAsync(item.Text);
    await collectionClient.UpsertAsync([item.Id], embeddings: [vector], documents: [item.Text]);
}



var history = new List<ChatMessage>
 {
     new(ChatRole.System,"You are a helpful assistant. Answer strictly based on the provided Context. If the answer isn't there, say you don't know.")
 };
Console.WriteLine("\nChatbot is ready! Type 'exit' to stop.\n");

while(true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("You");
    Console.ResetColor();
    var userInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userInput) || userInput.Equals("exit", StringComparison.OrdinalIgnoreCase)) 
    break;


    var queryVector=await embeddingGenerator.GenerateVectorAsync(userInput);
    var searchResult = await collectionClient.QueryAsync(
        queryEmbeddings: [queryVector],
        nResults : 2,
        include:ChromaQueryInclude.Documents

        );

    var doc = searchResult.FirstOrDefault()?.Select(r => r.Document) ?? [];
    var context = string.Join("\n-", doc);

    var prompt = $"""
            Context:
            -{context}
            Question:{userInput}
            """;

    history.Add(new ChatMessage(ChatRole.User, prompt));

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Phi-3");
    Console.ResetColor();

    var fullReply = "";
    await foreach (var part in chatClient.GetStreamingResponseAsync(history))
    {
        Console.Write(part.Text);
        fullReply += part.Text;

    }
    history.Add(new ChatMessage(ChatRole.Assistant, fullReply));
    Console.WriteLine("\n");



}

