using KaasLamaBackend.Data;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using KaasLamaBackend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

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
        #region Delete user Logic for system testing purposes\
        public async Task<bool> DeleteUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return false;
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
        #endregion
        #region Login Logic

        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
        {
            var user = await _userManager.FindByNameAsync(request.Email);
            if (user == null)
                return null;

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
                return null;

            var token = _authenticationServices.GenerateJwtToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email?? string.Empty,
                Token = token
            };
        }
        #endregion
        #region Register Logic
        public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request)
        {
            var EmailInUse= await _userManager.FindByEmailAsync(request.Email);
            if  (EmailInUse != null)
                return null;

            var user = new UserInfo
            {
                UserName = request.Email,
                Email = request.Email,
                Age = request.ChildAge,
                ChildName = request.ChildName,
                TreatmentDate = request.StartDate,
                AvatarHead = request.AvatarHead,
                AvatarBody = request.AvatarBody,
                CareProvider_ID = request.CareProviderId,
                ChildTreatmentId = request.ChildTreatmentId
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                Console.WriteLine("User creation failed. Identity errors:");

                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Code: {error.Code} | Description: {error.Description}");
                }

                return null;
            }
            await _context.SaveChangesAsync();

            var token = _authenticationServices.GenerateJwtToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Token = token
            };
        }
        #endregion
    }
}