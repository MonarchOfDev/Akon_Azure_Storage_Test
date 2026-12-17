using System.Security.Claims;
using Akon_Azure_Storage_Test.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Akon_Azure_Storage_Test.Controllers;

[Authorize]
[Route("identity")]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class IdentityController : Controller
{
    private static readonly string[] RelevantClaimTypes =
    [
        "name",
        "preferred_username",
        "upn",
        "email",
        "oid",
        "tid",
        ClaimTypes.Name,
        ClaimTypes.Upn,
        ClaimTypes.Email,
        "http://schemas.microsoft.com/identity/claims/objectidentifier",
        "http://schemas.microsoft.com/identity/claims/tenantid"
    ];

    [HttpGet("")]
    public IActionResult Index()
    {
        var preferredUsername = FirstClaim(
            "preferred_username",
            "upn",
            ClaimTypes.Upn);

        var email = FirstClaim("email", ClaimTypes.Email);
        var sapNumberCandidate = GetNumericLocalPart(preferredUsername);
        var emailCandidate = FirstEmail(email, preferredUsername);

        var claims = User.Claims
            .Where(claim => RelevantClaimTypes.Contains(
                claim.Type,
                StringComparer.OrdinalIgnoreCase))
            .Select(claim => new IdentityClaimValue(claim.Type, claim.Value))
            .OrderBy(claim => claim.Type, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return View(new IdentityDiagnosticsViewModel
        {
            DisplayName = FirstClaim("name", ClaimTypes.Name),
            PreferredUsername = preferredUsername,
            Email = email,
            SapNumberCandidate = sapNumberCandidate,
            EmailCandidate = emailCandidate,
            EntraObjectId = FirstClaim(
                "oid",
                "http://schemas.microsoft.com/identity/claims/objectidentifier"),
            EntraTenantId = FirstClaim(
                "tid",
                "http://schemas.microsoft.com/identity/claims/tenantid"),
            Claims = claims
        });
    }

    [HttpPost("signout")]
    [ValidateAntiForgeryToken]
    public IActionResult SignOutCurrentUser()
    {
        // Azure App Service Authentication (Easy Auth) owns the hosted sign-in
        // session. Use its logout endpoint when its client-principal header is
        // present. Local development continues to use the OIDC handlers below.
        if (Request.Headers.ContainsKey("X-MS-CLIENT-PRINCIPAL"))
        {
            return Redirect("/.auth/logout?post_logout_redirect_uri=/");
        }

        return SignOut(
            new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(Index), "Storage") ?? "/"
            },
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    private string? FirstClaim(params string[] types)
    {
        foreach (var type in types)
        {
            var value = User.FindFirst(type)?.Value?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return null;
    }

    private static string? GetNumericLocalPart(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var localPart = username.Split('@', 2)[0].Trim();
        return localPart.Length > 0 && localPart.All(char.IsDigit)
            ? localPart
            : null;
    }

    private static string? FirstEmail(params string?[] candidates)
    {
        return candidates.FirstOrDefault(candidate =>
            !string.IsNullOrWhiteSpace(candidate) &&
            candidate.Contains('@'));
    }
}
