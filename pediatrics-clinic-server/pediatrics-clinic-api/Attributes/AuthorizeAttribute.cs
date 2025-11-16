namespace pediatrics_clinic_api.Attributes
{
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.IdentityModel.Tokens;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_persistence.Entities;
    using pediatrics_clinic_services.Interfaces;

    public class AuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            ILogger<AuthorizeAttribute> logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<AuthorizeAttribute>>();
            IAuthSettings authSettings = context.HttpContext.RequestServices.GetRequiredService<IAuthSettings>();
            IUserService userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();

            logger.LogInformation("Authentication filter called");

            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                logger.LogWarning("No or invalid Authorization header.");
                context.Result = new UnauthorizedObjectResult(new { error = "Please authenticate." });
                return;
            }

            var token = authHeader.Replace("Bearer ", "");
            logger.LogInformation("Token extracted");

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(authSettings.SecretKey);

                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                var userId = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                logger.LogInformation("Token decoded. User ID: {UserId}", userId);

                Result<UserResponse> userResult = await userService.GetUserByIdAndTokenAsync(userId!, token);
                if (userResult.IsFailure)
                {
                    logger.LogWarning("User not found or token invalid.");
                    context.Result = new UnauthorizedObjectResult(new { error = "Please authenticate." });
                    return;
                }

                context.HttpContext.Items["User"] = userResult.Data;
                context.HttpContext.Items["Token"] = token;

                logger.LogInformation("Authentication successful for user: {Email}", userResult.Data.Email);
            }
            catch (Exception ex)
            {
                logger.LogError("Authentication failed: {Message}", ex.Message);
                context.Result = new UnauthorizedObjectResult(new { error = "Please authenticate." });
            }
        }
    }
}