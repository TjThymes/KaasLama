using KaasLamaBackend.Data.Data_Transfer_Object;

namespace KaasLamaBackend.Interfaces
{
    public interface IUserInfo
    {
        Task<UserInfoDto?> GetUserInfoAsync(string userid);
    }
}
