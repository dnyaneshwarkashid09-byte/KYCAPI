using KYCAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace KYCAPI.Data
{
    public class InsuranceDbContext : DbContext
    {

        public InsuranceDbContext(DbContextOptions<InsuranceDbContext> options) : base(options)
        {
        }
        public DbSet<KYC> KYCs { get; set; }    
        public DbSet<Customer> Customers { get; set; }   
    }
}
