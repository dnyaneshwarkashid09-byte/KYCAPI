namespace KYCAPI.Model
{
    public class KYC
    {

        public int id { get; set; } 
        
        public int CustomerID { get; set; } 

        public string DocumentType { get; set; }    

        public string DocumentNumber { get; set; }     

        public string VerificationName { get; set; }        

        public string Status { get; set; }  

        public DateTime VerifiedDate { get; set; } 

        public string Remarks { get; set; } 

        public Customer Customer { get; set; }  // Navigation property to Customer class


    }
}
