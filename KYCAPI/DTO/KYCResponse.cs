namespace KYCAPI.DTO
{
    public class KYCResponse
    {

        public int KycID { get; set; }  

        public int customerID { get; set; }   

        public string status { get; set; }

        public string Message { get; set; } 

        public DateTime  Verifieddate { get; set; }   
    }
}
