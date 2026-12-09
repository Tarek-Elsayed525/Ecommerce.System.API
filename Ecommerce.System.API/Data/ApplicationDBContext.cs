
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Ecommerce.System.API.Data
{
    public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
      : base(options)
        {
        }



        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<ProductColor> ProductColors { get; set; }
        public DbSet<ProductSubImg> ProductSubImgs { get; set; }
        public DbSet<ApplicationUserOTP> ApplicationUserOTPs { get; set; }


        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Data Source=DESKTOP-8F377B2;initial catalog=MvcTest;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        //}
    }
}
