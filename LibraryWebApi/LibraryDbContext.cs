

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;




namespace LibraryWebApi
{
    public class LibraryDbContext : DbContext
    {
    
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) //recevieces
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Book>   Books   { get; set; }
        public DbSet<Loan>   Loans   { get; set; }
    }
}


