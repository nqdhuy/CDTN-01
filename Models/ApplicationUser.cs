using Microsoft.AspNetCore.Identity;

namespace KhoaCNTT.Models
{
    public class ApplicationUser : IdentityUser
    {
        // thêm các trường mở rộng nếu cần
        public string FullName { get; set; }

    }
}
