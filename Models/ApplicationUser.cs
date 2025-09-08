using Microsoft.AspNetCore.Identity;

namespace ExpensesProjectReimplementation.Models
{
    public class ApplicationUser : IdentityUser
    {
        // restul de proprietati sunt mostenite din IdentityUser, cum ar fi UserName, Email, PasswordHash, etc.
        // dar pentru aplicatia noastra mai avem nevoie de cateva proprietati suplimentare:
        
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
