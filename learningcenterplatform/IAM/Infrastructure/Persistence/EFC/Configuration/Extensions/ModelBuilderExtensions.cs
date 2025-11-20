using Microsoft.EntityFrameworkCore;
using learningcenterplatform.IAM.Domain.Model.Aggregates;
namespace learningcenterplatform.IAM.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyIanConfiguration(this ModelBuilder Builder)
    {
        Builder.Entity<User>().HasKey(u=>u.Id);
        Builder.Entity<User>().Property(u => u.Id).ValueGeneratedOnAdd().IsRequired();
        Builder.Entity<User>().Property(u => u.Username).IsRequired();
        Builder.Entity<User>().Property(u => u.PasswordHash).IsRequired();
    }
}