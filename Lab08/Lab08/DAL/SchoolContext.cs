using System.Data.Entity;
using SchoolApp.Models;

namespace SchoolApp.DAL
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base("name=SchoolDB") { }

        public DbSet<Student> Students { get; set; }
    }
}
