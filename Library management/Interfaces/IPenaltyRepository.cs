using Library_management.Models;

namespace Library_management.Interfaces
{
    public interface IPenaltyRepository : IGenericRepository<Penalty>
    {
        // উদাহরণ: Task<IEnumerable<Penalty>> GetUnpaidPenaltiesAsync();
    }
}