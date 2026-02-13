using System;

namespace IO.Swagger.Models
{
    public class TokenResponse
    {
        public string Token { get; set; }
        public DateTime ExpirationTime { get; set; }

        public TokenResponse(string token, DateTime expirationTime)
        {
            Token = token;
            ExpirationTime = expirationTime;
        }
    }
}
