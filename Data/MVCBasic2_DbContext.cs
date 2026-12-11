using Microsoft.EntityFrameworkCore;
using MVC_Basic_2.Models;

namespace MVC_Basic_2.Data
{
    public class MVCBasic2_DbContext:DbContext
    {
        // Constructor passes its data base configuration options to parent"DbContext".
        // Parent "DbContext" will do everything it needs. 
        public MVCBasic2_DbContext(DbContextOptions<MVCBasic2_DbContext> option)
                :base(option){}
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> customers { get; set; }
    }
}
