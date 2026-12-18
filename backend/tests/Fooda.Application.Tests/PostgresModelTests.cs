using Fooda.Domain.Entities;
using Fooda.Infrastructure;
using Fooda.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fooda.Application.Tests;

/// <summary>Checks the registered provider and model. No database server is contacted.</summary>
public class PostgresModelTests
{
    private static FoodaDbContext CreateContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=unused",
            })
            .Build();

        return new ServiceCollection()
            .AddInfrastructure(configuration)
            .BuildServiceProvider()
            .CreateScope()
            .ServiceProvider.GetRequiredService<FoodaDbContext>();
    }

    [Fact]
    public void Uses_the_PostgreSQL_provider()
    {
        using var context = CreateContext();

        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", context.Database.ProviderName);
    }

    [Fact]
    public void Email_is_compared_without_regard_to_case()
    {
        using var context = CreateContext();
        var model = context.GetService<IDesignTimeModel>().Model;

        var email = model.FindEntityType(typeof(User))!.FindProperty(nameof(User.Email))!;

        Assert.Equal("case_insensitive", email.GetCollation());
        Assert.Equal(255, email.GetMaxLength());
    }
}
