using APIClient.Models;
using Assets.Code.APIClient.Models;
using System.Collections.Generic;

public class ApiResponseRegisterDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public AuthResponseDto Data { get; set; }
    public CareProvider DataProvider { get; set; }
    public List<CareProvider> ListDataProviders { get; set; }
    public UserInfoDto UserInfoData { get; set; }
    public List<TreatmentProgressDto> TreatmentProgressData { get; set; }
    public TreatmentSteps TreatmentStepsData { get; set; }
}