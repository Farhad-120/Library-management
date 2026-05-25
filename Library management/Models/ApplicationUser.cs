using Microsoft.AspNetCore.Identity;

namespace Library_management.Models
{
    public class ApplicationUser: IdentityUser
    {

        public string FullName { get; set; }
        public DateTime MemberSince { get; set; }

        public ICollection<BookBorrow> BorrowedBooks { get; set; }
    }
}
