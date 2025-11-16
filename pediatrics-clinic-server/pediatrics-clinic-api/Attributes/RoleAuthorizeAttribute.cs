namespace pediatrics_clinic_api.Attributes
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using pediatrics_clinic_contracts.Models.Response;

    public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public RoleAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Items.TryGetValue("User", out var userObj) || userObj is not UserResponse user)
            {
                context.Result = new UnauthorizedObjectResult(new BaseReponse { Message = "Unauthorized access." });
                return;
            }

            if (!_roles.Contains(user.Role, StringComparer.OrdinalIgnoreCase))
            {
                context.Result = new ObjectResult(new BaseReponse { Message = "Access Denied" }) { StatusCode = 403 };
                return;
            }
        }
    }
}