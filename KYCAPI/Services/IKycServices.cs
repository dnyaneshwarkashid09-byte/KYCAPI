using KYCAPI.DTO;

namespace KYCAPI.Services
{
    public interface IKycServices
    {

        Task<KYCResponse> VerifyKycAsync(KYCVerificationRequest request);
    }
}
