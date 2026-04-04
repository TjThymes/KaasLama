using KaasLamaBackend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaasLamaBackend.Data.Data_Transfer_Object
{
    public class ApiResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public AuthResponseDto Data { get; set; }
        public CareProvider DataProvider { get; set; }
        public List<CareProvider> ListDataProviders { get; set; }
        public UserInfoDto UserInfoData {  get; set; } 
        public List<TreatmentProgressDto> ListTreatmentProgressDtoData { get; set; }
        public TreatmentSteps TreatmentStepsData { get; set; }
        public IEnumerable<TreatmentSteps> ListTreatmentStepsData { get; set; } = new List<TreatmentSteps>();
        public ICollection<TreatmentProgress>  ListTreatmentProgressData { get; set; }
    }
}
