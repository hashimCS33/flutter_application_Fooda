using Fooda.Domain.Common;

namespace Fooda.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Image { get; set; }

    public string? Address { get; set; }

    public string? Visa { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>One of <see cref="UserRoles"/>. Profile updates never change it.</summary>
    public string Role { get; set; } = UserRoles.Customer;

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public void UpdateProfile(string? name, string? email, string? phone, string? address, string? visa)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            Name = name;
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            Email = email;
        }

        if (phone is not null)
        {
            Phone = phone;
        }

        if (address is not null)
        {
            Address = address;
        }

        if (visa is not null)
        {
            Visa = visa;
        }
    }
}
