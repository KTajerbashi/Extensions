using Extensions.Token.WebApi.TokenProvider;
using Microsoft.AspNetCore.Mvc;

namespace Extensions.Token.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TokenController : ControllerBase
{
    private readonly ITokenService _tokenService;

    public TokenController(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("generate-jwt")]
    public async Task<IActionResult> GenerateJwt()
    {
        var request = new TokenRequest
        {
            Iss = "TajerSystem",
            Aud = "TajerSystem.Client",
            Minute = 30,

            Key = "oeLsnMuyYq8eBZX1P6n7swjEWK1xe1WxkwJdvQWg0y8="
        };

        var result = await _tokenService.GenerateTokenJWTAsync(request);

        return Ok(result);
    }

    [HttpPost("generate-jwe")]
    public async Task<IActionResult> GenerateJwe()
    {
        var request = new TokenRequest
        {
            Iss = "TajerSystem",
            Aud = "TajerSystem.Client",
            Minute = 30,

            Key = "oeLsnMuyYq8eBZX1P6n7swjEWK1xe1WxkwJdvQWg0y8="
        };

        var result = await _tokenService.GenerateTokenJWEAsync(request);

        return Ok(result);
    }

    [HttpPost("validate-jwt")]
    public IActionResult ValidateJwt(
        [FromBody] ValidateTokenRequest request)
    {
        var result = _tokenService.ValidateTokenJWT(request);

        return Ok(new { IsValid = result });
    }

    [HttpPost("validate-jwe")]
    public IActionResult ValidateJwe(
        [FromBody] ValidateTokenRequest request)
    {
        var result = _tokenService.ValidateTokenJWE(request);

        return Ok(new { IsValid = result });
    }
}