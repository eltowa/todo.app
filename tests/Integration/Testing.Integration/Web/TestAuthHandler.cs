
using System.Security.Claims;
using System.Text.Encodings.Web;

using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Testing.Integration.Auth;

/// <summary>
/// Authenticates requests as a test user without requiring real tokens.
/// 
/// Tests may override the user identity using <c>X-Test-User</c>
/// and optionally add a tenant claim using <c>X-Test-Tenant</c>.
/// </summary>
public sealed class TestAuthHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
{
    #region Constants

    /// <summary>
    /// Authentication scheme registered by the test API factory.
    /// </summary>
    public const string SchemeName = "Test";

    /// <summary>
    /// Header used to override the authenticated user identifier.
    /// </summary>
    public const string UserIdHeader = "X-Test-User";

    /// <summary>
    /// Header used to add a tenant identifier claim.
    /// </summary>
    public const string TenantIdHeader = "X-Test-Tenant";

    /// <summary>
    /// Default user identifier when no override is supplied.
    /// </summary>
    public const string DefaultUserId = "test-user";

    /// <summary>
    /// Claim type used for tenant identifiers.
    /// </summary>
    public const string TenantClaimType = "tenant_id";

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the test authentication handler.
    /// </summary>
    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    #endregion

    #region Authentication

    /// <inheritdoc />
    protected override Task<AuthenticateResult>
        HandleAuthenticateAsync()
    {
        string userId =
            ReadHeader(UserIdHeader) ?? DefaultUserId;

        List<Claim> claims =
        [
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, userId)
        ];

        string? tenantId = ReadHeader(TenantIdHeader);

        if (tenantId is not null)
        {
            claims.Add(
                new Claim(TenantClaimType, tenantId));
        }

        var identity = new ClaimsIdentity(
            claims,
            SchemeName);

        var principal = new ClaimsPrincipal(identity);

        var ticket = new AuthenticationTicket(
            principal,
            SchemeName);

        return Task.FromResult(
            AuthenticateResult.Success(ticket));
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Reads a non-empty request header.
    /// </summary>
    private string? ReadHeader(string name)
    {
        if (!Request.Headers.TryGetValue(name, out var value))
        {
            return null;
        }

        string? result = value.ToString();

        return string.IsNullOrWhiteSpace(result)
            ? null
            : result;
    }

    #endregion
}
