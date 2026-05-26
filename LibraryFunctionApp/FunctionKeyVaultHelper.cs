using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace LibraryFunctionApp
{
	public static class FunctionKeyVaultHelper
	{
		public static string GetSecret(string name)
		{
			string? url = Environment.GetEnvironmentVariable("KeyVaultUrl");

			if (!string.IsNullOrWhiteSpace(url))
			{
				var client = new SecretClient(new Uri(url), new DefaultAzureCredential());
				return client.GetSecret(name).Value.Value;
			}

			return Environment.GetEnvironmentVariable(name)
				?? throw new Exception($"Secret '{name}' not found");
		}
	}
}