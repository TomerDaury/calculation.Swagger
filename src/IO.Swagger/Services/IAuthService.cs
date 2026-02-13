using IO.Swagger.Models;

namespace IO.Swagger.Services
{
    public interface IAuthService
    {
        TokenResponse GenerateToken();
    }
}
