using Library_management.Models;

namespace Library_management.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        // ক্যাটাগরি ভিত্তিক কোনো স্পেশাল কুয়েরি লাগলে এখানে যোগ করবেন।
    }
}