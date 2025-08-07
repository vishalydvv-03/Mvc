using LoginMvc.Models.Entities;

namespace LoginMvc.Services.JwtToken
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
