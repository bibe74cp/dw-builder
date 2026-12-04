namespace DwBuilder.Api;

/// <summary>
/// Rejects placeholder or trivially weak secrets so that a deployment which forgot to
/// override them does not start with forgeable JWTs or a worthless encryption key.
/// In the Development environment problems are only logged as warnings.
/// </summary>
public static class StartupSecretsValidator
{
    private const int MinJwtKeyLength = 32;

    public static IReadOnlyList<string> Validate(IConfiguration configuration)
    {
        var problems = new List<string>();

        var jwtKey = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey)
            || jwtKey.Length < MinJwtKeyLength
            || jwtKey.StartsWith("REPLACE_", StringComparison.OrdinalIgnoreCase)
            || jwtKey.StartsWith("__", StringComparison.Ordinal))
        {
            problems.Add($"Jwt:Key is missing, a placeholder, or shorter than {MinJwtKeyLength} characters.");
        }

        var encryptionKey = configuration["Encryption:Key"];
        if (!string.IsNullOrWhiteSpace(encryptionKey))
        {
            try
            {
                var bytes = Convert.FromBase64String(encryptionKey);
                if (bytes.All(b => b == 0))
                {
                    problems.Add("Encryption:Key is an all-zero key.");
                }
            }
            catch (FormatException)
            {
                // Reported by EncryptionService with a more specific message.
            }
        }

        return problems;
    }
}
