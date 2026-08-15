using System;
using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using CommunityToolkit.VectorData.InMemory;

DotNetEnv.Env.Load();

//Get OpenAI base URL

var openAIBaseUrl = Environment.GetEnvironmentVariable("OPENAI_BASE_URL")
                    ?? throw new InvalidOperationException("OPENAI_BASE_URL");

// Get OpenRouter configuration from environment variables
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") 
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY");
    
// OpenRouter models require the provider prefix (e.g., meta-llama/llama-3.1-8b-instruct)
var modelName = Environment.GetEnvironmentVariable("OPENAI_MODEL") 
    ?? "meta-llama/llama-3.1-8b-instruct"; 

// 2. Point the standard OpenAI client to OpenRouter's URL
var clientOptions = new OpenAIClientOptions 
{ 
    Endpoint = new Uri(openAIBaseUrl) 
};

var openAIClient = new OpenAIClient(new ApiKeyCredential(apiKey), clientOptions);

// 3. Create the agent using the ChatClient extension
AIAgent agent = openAIClient
    .GetChatClient(modelName)
    .AsAIAgent(
        options: new ChatClientAgentOptions()
        {
            ChatOptions = new() { Instructions = "You are a helpful assistant." },
            ChatHistoryProvider = new Microsoft.Agents.AI.MEMO()
        }
    );

// 4. Run it
Console.WriteLine(await agent.RunAsync("What is the largest city in France?"));

await foreach (var update in agent.RunStreamingAsync("Tell me a one-sentence fun fact."))
{
    Console.Write(update);
}

Console.WriteLine(await agent.RunAsync("What is the weather like in Amsterdam?"));

var session = await agent.CreateSessionAsync();
Console.WriteLine(await agent.RunAsync("My name is Alice and I love hiking.", session));
Console.WriteLine(await agent.RunAsync("What do you know about me?", session));


// Create a vector store to store the chat messages in.
// Replace this with a vector store implementation of your choice if you want to persist the chat history to disk.
var vectorStore = new InMemoryVectorStore();

var agentMem = openAIClient
    .GetChatClient(modelName)
    .AsAIAgent(
        name: "MemoryAgent",
        options: new ChatClientAgentOptions() 
        { 
            ChatOptions = new() 
            { 
                Instructions = "You are a helpful assistant." 
            },
            // Explicitly setting the in-memory provider
            ChatHistoryProvider = new VectorChatHistoryProvider() 
        }
    );