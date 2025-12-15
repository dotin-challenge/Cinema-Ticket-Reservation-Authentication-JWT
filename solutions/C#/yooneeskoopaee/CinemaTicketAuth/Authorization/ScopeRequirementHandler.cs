using Microsoft.AspNetCore.Authorization;

namespace CinemaTicketAuth.Authorization
{
    public class ScopeRequirementHandler : AuthorizationHandler<ScopeRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ScopeRequirement requirement)
        {
            var scopeClaim = context.User.FindFirst("scope");

            if (scopeClaim == null)
            {
                return Task.CompletedTask;
            }

            var scopes = scopeClaim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (scopes.Contains(requirement.Scope))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
