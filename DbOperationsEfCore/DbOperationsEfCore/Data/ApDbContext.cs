using Microsoft.EntityFrameworkCore;

namespace DbOperationsEfCore.Data
{
    public class ApDbContext:DbContext
    {
        public ApDbContext(DbContextOptions<ApDbContext> options): base(options) 
        {

        }
    }
}
