namespace KYCAPI.Model
{
    public class Customer
    {
         public int id { get; set;   }

        public string Name { get; set; }    

        public DateTime DateOfBirth { get; set; }   
        public string Mobile { get; set; }   
        
        public string Email { get; set; }   = string.Empty; 

    }
}
