using KaasLamaBackend.Data.Data_Transfer_Object;

namespace KaasLamaBackend.Interfaces
{
    public interface IAuthRepo
    {
        public Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        public Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        public Task<AuthResponseDto> DeleteUserAsync(string email);
    }
    
}
