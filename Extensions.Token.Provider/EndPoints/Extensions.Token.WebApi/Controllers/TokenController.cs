using Extensions.Token.Abstractions;
using Extensions.Token.Abstractions.Models;
using Extensions.Token.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Extensions.Token.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TokenController : ControllerBase
{
    private readonly ITokenProvider _tokenProvider;

    public TokenController(ITokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    /// <summary>
    /// Generates a signed JWT token.
    /// </summary>
    [HttpPost("jwt/generate")]
    [ProducesResponseType(typeof(TokenProviderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateJwtToken(
        [FromBody] TokenProviderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _tokenProvider.GenerateJwtTokenAsync(
            request,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Generates an encrypted JWE token.
    /// </summary>
    [HttpPost("jwe/generate")]
    [ProducesResponseType(typeof(TokenProviderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateJweToken(
        [FromBody] TokenProviderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _tokenProvider.GenerateJweTokenAsync(
            request,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Validates a signed JWT token.
    /// </summary>
    [HttpPost("jwt/validate")]
    [ProducesResponseType(typeof(TokenValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ValidateJwtToken(
        [FromBody] TokenValidationRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _tokenProvider.ValidateJwtTokenAsync(
            request,
            cancellationToken);

        if (!response.IsValid)
            return Unauthorized(response);

        return Ok(response);
    }

    /// <summary>
    /// Validates and decrypts a JWE token.
    /// </summary>
    [HttpPost("jwe/validate")]
    [ProducesResponseType(typeof(TokenValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ValidateJweToken(
        [FromBody] TokenValidationRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _tokenProvider.ValidateJweTokenAsync(
            request,
            cancellationToken);

        if (!response.IsValid)
            return Unauthorized(response);

        return Ok(response);
    }

    /// <summary>
    /// Revokes an issued JWT or JWE token.
    /// </summary>
    [HttpPost("revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevokeToken(
        [FromBody] RevokeTokenApiRequest request,
        CancellationToken cancellationToken)
    {
        // Validate the token before trusting its jti and expiration.
        var validationRequest = new TokenValidationRequest
        {
            Token = request.Token,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            CheckRevocation = false
        };

        var validation = request.IsJwe
            ? await _tokenProvider.ValidateJweTokenAsync(
                validationRequest,
                cancellationToken)
            : await _tokenProvider.ValidateJwtTokenAsync(
                validationRequest,
                cancellationToken);

        if (!validation.IsValid)
            return Unauthorized(validation);

        if (string.IsNullOrWhiteSpace(validation.TokenId) ||
            validation.ExpiresAt is null)
        {
            return BadRequest(new
            {
                Message = "Token ID or expiration is missing."
            });
        }

        await _tokenProvider.RevokeTokenAsync(
            new TokenRevocationRequest
            {
                TokenId = validation.TokenId,
                ExpiresAt = validation.ExpiresAt.Value,
                Reason = request.Reason
            },
            cancellationToken);

        return NoContent();
    }
}
