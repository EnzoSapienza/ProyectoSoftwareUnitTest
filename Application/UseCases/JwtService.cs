using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public class JwtService: IJwtService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public Guid GetUserIdFromToken()
        {

            var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext no disponible");

            var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new UnauthorizedAccessException("Token inválido o sin userId");
            return Guid.Parse(userId);
        }

        public int GetRoleIdFromToken()
        {
            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("HttpContext no disponible");

            var role = httpContext.User.FindFirst(ClaimTypes.Role)?.Value
                ?? throw new UnauthorizedAccessException("Token inválido o sin rol");

            if (!int.TryParse(role, out var roleId))
                throw new UnauthorizedAccessException("Formato de rol inválido");

            return roleId;
        }
    }
}
