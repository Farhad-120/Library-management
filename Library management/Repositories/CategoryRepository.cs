
using Library_management.Interfaces;
using Library_management.Models;
using YourProjectName.Data;

namespace Library_management.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context) { }
    }
}