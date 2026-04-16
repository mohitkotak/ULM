using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;

namespace LM.Infrastructure.Secrets
{
    public class AwsSecretsManager
    {
        private readonly IAmazonSecretsManager _client;
        public AwsSecretsManager(IAmazonSecretsManager client) { _client = client; }

        public async Task<string?> GetSecretAsync(string secretName)
        {
            var req = new GetSecretValueRequest { SecretId = secretName };
            var res = await _client.GetSecretValueAsync(req);
            return res.SecretString;
        }

        public async Task<T?> GetSecretObjectAsync<T>(string secretName)
        {
            var s = await GetSecretAsync(secretName);
            if (s == null) return default;
            return JsonSerializer.Deserialize<T>(s);
        }
    }
}