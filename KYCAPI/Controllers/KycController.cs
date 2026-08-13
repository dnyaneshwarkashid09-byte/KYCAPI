using KYCAPI.Data;
using KYCAPI.DTO;
using KYCAPI.Model;
using KYCAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KYCAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KycController : ControllerBase
    {

        private readonly IKycServices _kycServices;
        private readonly InsuranceDbContext db;
        public KycController(IKycServices kycServices, InsuranceDbContext _db)
        {
            _kycServices = kycServices; 
            db= _db;    
        }

        [HttpPost("verify")]

        public async Task<IActionResult>  VerifyKYC(
            KYCVerificationRequest request)
        {
            var response = 
                await _kycServices.VerifyKycAsync(request);

            return Ok(response);    
        }

        [HttpPost("new")]

        public async Task<IActionResult> Adduser( Customer cst)
        {
            var customer = await db.Customers.AddAsync(cst);
            return Ok(customer);    
        }
    }
}
