using Microsoft.AspNetCore.Identity;

namespace StickerVault.Core.Entities;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
