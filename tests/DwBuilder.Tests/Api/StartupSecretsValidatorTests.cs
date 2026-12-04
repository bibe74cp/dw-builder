using DwBuilder.Api;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace DwBuilder.Tests.Api;

/// <summary>
/// Unit tests for StartupSecretsValidator.
/// </summary>
public class StartupSecretsValidatorTests
{
    private static IConfiguration Config(string? jwtKey, string? encryptionKey) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = jwtKey,
                ["Encryption:Key"] = encryptionKey
            })
            .Build();

    private static readonly string ValidJwtKey = new('k', 48);
    private static readonly string ValidEncryptionKey = Convert.ToBase64String(Enumerable.Range(1, 32).Select(i => (byte)i).ToArray());

    [Fact]
    public void Validate_WithStrongKeys_ReturnsNoProblems()
    {
        StartupSecretsValidator.Validate(Config(ValidJwtKey, ValidEncryptionKey)).Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("tooshort")]
    [InlineData("REPLACE_WITH_32_CHAR_SECRET_KEY_12345678901234567890")]
    [InlineData("__JWT_SECRET_KEY__ placeholder that is long enough to pass")]
    public void Validate_WithBadJwtKey_ReturnsProblem(string? jwtKey)
    {
        StartupSecretsValidator.Validate(Config(jwtKey, ValidEncryptionKey)).Should().ContainSingle(p => p.StartsWith("Jwt:Key"));
    }

    [Fact]
    public void Validate_WithAllZeroEncryptionKey_ReturnsProblem()
    {
        var zeroKey = Convert.ToBase64String(new byte[32]);

        StartupSecretsValidator.Validate(Config(ValidJwtKey, zeroKey)).Should().ContainSingle(p => p.StartsWith("Encryption:Key"));
    }
}
