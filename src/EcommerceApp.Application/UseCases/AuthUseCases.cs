using EcommerceApp.Application.DTOs;
using EcommerceApp.Application.Interfaces;
using EcommerceApp.Domain.Entities;

namespace EcommerceApp.Application.UseCases;

public class RegisterUseCase
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public RegisterUseCase(IUserRepository userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Execute(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _userRepo.ExistsByEmailAsync(request.Email, ct))
            throw new InvalidOperationException("Ya existe un usuario con ese email.");

        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = new User(request.Name, request.Email, hash);
        await _userRepo.AddAsync(user, ct);

        var token = _tokenService.GenerateToken(user);
        return new AuthResponse(token, user.Name, user.Email, user.Role);
    }
}

public class LoginUseCase
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public LoginUseCase(IUserRepository userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse?> Execute(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email, ct);
        if (user is null) return null;
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) return null;

        var token = _tokenService.GenerateToken(user);
        return new AuthResponse(token, user.Name, user.Email, user.Role);
    }
}
