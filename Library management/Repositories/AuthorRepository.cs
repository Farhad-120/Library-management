
using Library_management.Interfaces;
using Library_management.Models;
using YourProjectName.Data;

namespace Library_management.Repositories
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(ApplicationDbContext context) : base(context) { }
    }
}