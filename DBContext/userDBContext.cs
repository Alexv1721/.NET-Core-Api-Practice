using backend.Models;
using Microsoft.EntityFrameworkCore;
namespace backend.Data
{
    public class UserDBContext : DbContext
    {
        public UserDBContext(DbContextOptions<UserDBContext> options) : base(options)
        {
        }
        public DbSet<UserModel> Users { get; set; }
         public DbSet<Todo> todos{set;get;}
    }
}