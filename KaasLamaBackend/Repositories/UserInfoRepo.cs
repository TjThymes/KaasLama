using KaasLamaBackend.Data;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KaasLamaBackend.Repos
{
    public class UserInfoRepository : IUserInfo
    {
        private readonly ApplicationDbContext _context;

        public UserInfoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserInfoDto?> GetUserInfoAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            return new UserInfoDto
            {
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Age = user.Age,
                ChildName = user.ChildName ?? string.Empty,
                AvatarHead = user.AvatarHead,
                AvatarBody = user.AvatarBody,
                TreatmentDate = user.TreatmentDate,
                CareProviderId = user.CareProvider_ID,
                ChildTreatmentId = user.ChildTreatmentId
            };
        }
    }
}