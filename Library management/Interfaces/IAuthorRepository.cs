using Library_management.Models;

namespace Library_management.Interfaces
{
    public interface IAuthorRepository : IGenericRepository<Author>
    {
        // ভবিষ্যতে লেখকের জন্য স্পেশাল কোনো কুয়েরি (যেমন: Author-এর বইয়ের সংখ্যা) লাগলে এখানে লিখবেন।
    }
}