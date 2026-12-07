using Microsoft.EntityFrameworkCore;
using Web.Entites;

namespace Web.Data
{
    public class MyDbContext : DbContext
    {

        public MyDbContext() { }
        public MyDbContext(DbContextOptions<MyDbContext> o): base(o) { }

        public DbSet<Chat> Chats { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<User> Users { get; set; }



    }
}
