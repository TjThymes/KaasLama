using KaasLamaBackend.Data;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using KaasLamaBackend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace KaasLamaBackend.Repos
    {
        public class AuthRepository : IAuthRepo
        {
            private readonly UserManager<UserInfo> _userManager;
            private readonly AuthenticationServices _authenticationServices;
            private readonly ApplicationDbContext _context;

            public AuthRepository(
                UserManager<UserInfo> userManager,
                AuthenticationServices authenticationServices,
                ApplicationDbContext context)
            {
                _userManager = userManager;
                _authenticationServices = authenticationServices;
                _context = context;
            }

            public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
            {
                var user = await _userManager.FindByNameAsync(request.Username);
                if (user == null)
                    return null;

                var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
                if (!passwordValid)
                    return null;

                var token = _authenticationServices.GenerateJwtToken(user);

                return new AuthResponseDto
                {
                    UserId = user.Id,
                    Username = user.UserName ?? string.Empty,
                    Token = token
                };
            }

            public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request)
            {
                var usernameExists = await _userManager.Users.AnyAsync(u => u.UserName == request.Username);
                if (usernameExists)
                    return null;

                var user = new UserInfo
                {
                    UserName = request.Username,
                    Age = request.ChildAge,
                    TreatmentDate = request.StartDate,
                    AvatarHead = request.AvatarHead,
                    AvatarBody = request.AvatarBody,
                    CareProvider_ID = request.CareProviderId
                };
            

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                    return null;
                    //var treatment = await _context.ChildTreatments

            var token = _authenticationServices.GenerateJwtToken(user);

                return new AuthResponseDto
                {
                    UserId = user.Id,
                    Username = user.UserName ?? string.Empty,
                    Token = token
                };
            }
        }
    }

