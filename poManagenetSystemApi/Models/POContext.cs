using Microsoft.EntityFrameworkCore;

namespace poManagenetSystemApi.Models
{
    public class POContext:DbContext
    {
        public POContext(DbContextOptions<POContext> options) : base(options)
        {
        }

        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    }
}
