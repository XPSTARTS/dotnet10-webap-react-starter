using Microsoft.AspNetCore.Identity;
using Domain.Common;

namespace Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;
    
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
