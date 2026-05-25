
using Library_management.Interfaces;
using Library_management.Models;
using YourProjectName.Data;

namespace Library_management.Repositories
{
    public class PenaltyRepository : GenericRepository<Penalty>, IPenaltyRepository
    {
        public PenaltyRepository(ApplicationDbContext context) : base(context) { }
    }
}