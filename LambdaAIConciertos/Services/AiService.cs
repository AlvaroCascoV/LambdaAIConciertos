using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using LambdaAIConciertos.Models;

namespace LambdaAIConciertos.Services;

public class AiService
{
    private readonly SecretsService _secrets;

    public AiService(SecretsService secrets)
    {
        _secrets = secrets;
    }

    public async Task<string> AskAsync(string question)
    {
        var secret = await _secrets.GetSecret();

        ChatClient client = new(
            credential: new ApiKeyCredential(secret.OpenAiKey),
            model: secret.Deployment,
            options: new OpenAIClientOptions
            {
                Endpoint = new Uri(secret.OpenAiUrl)
            });

        ChatCompletion completion = client.CompleteChat(
        [
            new SystemChatMessage(
                "Eres un asistente experto en conciertos. Responde corto y claro."
            ),
            new UserChatMessage(question)
        ]);

        return completion.Content[0].Text;
    }
}