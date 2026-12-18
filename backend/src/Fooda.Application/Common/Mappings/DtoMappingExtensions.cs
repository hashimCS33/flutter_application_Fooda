using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Models;
using Fooda.Domain.Entities;

namespace Fooda.Application.Common.Mappings;

/// <summary>Manual entity -&gt; DTO projections shared by every feature. No AutoMapper dependency.</summary>
public static class DtoMappingExtensions
{
    public static UserDto ToDto(this User user, IFileStorageService fileStorage) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Phone = user.Phone,
        Image = user.Image,
        Address = user.Address,
        Visa = user.Visa,
        ImageUrl = fileStorage.BuildPublicUrl(user.Image),
        CreatedAt = user.CreatedAtUtc,
        UpdatedAt = user.UpdatedAtUtc,
    };

    public static AdminUserDto ToAdminDto(this User user, IFileStorageService fileStorage) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Phone = user.Phone,
        Image = user.Image,
        ImageUrl = fileStorage.BuildPublicUrl(user.Image),
        Address = user.Address,
        Role = user.Role,
        CreatedAt = user.CreatedAtUtc,
        UpdatedAt = user.UpdatedAtUtc,
    };

    public static CategoryDto ToDto(this Category category, IFileStorageService fileStorage) => new()
    {
        Id = category.Id,
        Name = category.Name,
        ImageUrl = fileStorage.BuildPublicUrl(category.Image),
    };

    public static ProductDto ToDto(this Product product, IFileStorageService fileStorage) => new()
    {
        Id = product.Id,
        CategoryId = product.CategoryId,
        Name = product.Name,
        Description = product.Description,
        Price = DecimalFormat.Money(product.Price),
        Rating = DecimalFormat.Rating(product.Rating),
        ImageUrl = fileStorage.BuildPublicUrl(product.Image),
        Category = product.Category?.ToDto(fileStorage),
    };

    public static ToppingDto ToDto(this Topping topping, IFileStorageService fileStorage) => new()
    {
        Id = topping.Id,
        Name = topping.Name,
        Price = DecimalFormat.Money(topping.Price),
        ImageUrl = fileStorage.BuildPublicUrl(topping.Image),
    };

    public static SideOptionDto ToDto(this SideOption sideOption, IFileStorageService fileStorage) => new()
    {
        Id = sideOption.Id,
        Name = sideOption.Name,
        Price = DecimalFormat.Money(sideOption.Price),
        ImageUrl = fileStorage.BuildPublicUrl(sideOption.Image),
    };

    public static OrderDetailDto ToDetailDto(this Order order, IFileStorageService fileStorage) => new(
        Id: order.Id,
        UserId: order.UserId,
        Total: DecimalFormat.Money(order.Total),
        Status: order.Status.ToString().ToLowerInvariant(),
        CreatedAt: order.CreatedAtUtc,
        UpdatedAt: order.UpdatedAtUtc,
        Items: order.Items.Select(i => i.ToDetailDto(fileStorage)).ToList());

    public static OrderItemDetailDto ToDetailDto(this OrderItem item, IFileStorageService fileStorage) => new(
        Id: item.Id,
        OrderId: item.OrderId,
        ProductId: item.ProductId,
        Quantity: item.Quantity,
        Spicy: item.Spicy,
        Price: DecimalFormat.Money(item.Price),
        CreatedAt: item.CreatedAtUtc,
        UpdatedAt: item.UpdatedAtUtc,
        Product: item.Product?.ToDto(fileStorage),
        Toppings: item.Toppings.Select(t => t.ToDto(fileStorage)).ToList(),
        SideOptions: item.SideOptions.Select(s => s.ToDto(fileStorage)).ToList());
}
