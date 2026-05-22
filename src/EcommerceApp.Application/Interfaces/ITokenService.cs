using EcommerceApp.Domain.Entities;

namespace EcommerceApp.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
