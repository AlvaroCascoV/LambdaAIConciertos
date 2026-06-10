using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;
using LambdaAIConciertos.Models;

namespace LambdaAIConciertos.Services;

public class SecretsService
{
    public async Task<OpenAiSecret> GetSecret()
    {
        var client = new AmazonSecretsManagerClient();

        var response = await client.GetSecretValueAsync(
            new GetSecretValueRequest
            {
                SecretId = "secretosexamenia"
            });

        return JsonSerializer.Deserialize<OpenAiSecret>(response.SecretString)!;
    }
}