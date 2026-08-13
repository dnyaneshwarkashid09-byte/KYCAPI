using KYCAPI.Data;
using KYCAPI.DTO;
using KYCAPI.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.VisualBasic;

namespace KYCAPI.Services
{
    public class kycservices : IKycServices
    {

        private readonly InsuranceDbContext db;

        public kycservices(InsuranceDbContext  _db)
        {
            db=_db;
        }

        public async Task<KYCResponse> VerifyKycAsync(KYCVerificationRequest request)
        {

            var customer= await db.Customers.FirstOrDefaultAsync(e=>e.id==request.customerID);
            
            if (customer == null)
            {
                throw new Exception("customer Not Found");
            }

            var Existingkyc = await db.KYCs.FirstOrDefaultAsync(e =>

            e.CustomerID == request.customerID &&
            e.DocumentNumber == request.Documentnumber);

            if (Existingkyc == null)
            {
                return new KYCResponse
                {
                    KycID = Existingkyc.id,
                    customerID = Existingkyc.CustomerID,
                    status = Existingkyc.Status,
                    Message = "Kyc Already Done",
                    Verifieddate = Existingkyc.VerifiedDate

                };
            }

            ///new sucessful verification
            var kyc = new KYC
            {
               CustomerID= customer.id,
               DocumentType= request.Documenttype,
               DocumentNumber= request.Documentnumber,
               VerificationName= customer.Name,
               Remarks="KYC Verifcation Sucessfull",
               Status="verifed",
               VerifiedDate= DateTime.UtcNow

            };

            db.KYCs.Add(kyc);

         await   db.SaveChangesAsync();


            return new KYCResponse
            {
               KycID= kyc.id,   
               customerID= kyc.CustomerID,
               status= kyc.Status,  
                Message="KYC Verifiation Scussfull",
                Verifieddate=kyc.VerifiedDate   

            };



            throw new NotImplementedException();
        }
    }
}
