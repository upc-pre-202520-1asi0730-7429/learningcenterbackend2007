using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace learningcenterplatform.Publishing.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    
    public static void ApplyPublishingConfigurations(this ModelBuilder Builder)
    {
        
        Builder.Entity<Category>().HasKey(c => c.Id);
        Builder.Entity<Category>().Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
        Builder.Entity<Category>().Property(c => c.Name).IsRequired().HasMaxLength(30);
        
        Builder.Entity<Tutorial>().HasKey(t => t.Id);
        Builder.Entity<Tutorial>().Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();
        Builder.Entity<Tutorial>().Property(t => t.Title).IsRequired().HasMaxLength(50);
        Builder.Entity<Tutorial>().Property(t => t.Summary).IsRequired().HasMaxLength(240);

        Builder.Entity<Asset>().HasDiscriminator(a => a.Type);
        Builder.Entity<Asset>().HasKey(a=> a.Id);
        Builder.Entity<Asset>().HasDiscriminator<string>("asset_type")
            .HasValue<Asset>("asset_base")
            .HasValue<ImageAsset>("asset_image")
            .HasValue<VideoAsset>("asset_video")
            .HasValue<ReadableContentAsset>("asset_readable_content");
        
        Builder.Entity<Asset>().OwnsOne(i => i.AssetIdentifier, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(p => p.Identifier).HasColumnName("AssetIdentifier");
        });
            
        Builder.Entity<ImageAsset>().Property(p=> p.ImageUri).IsRequired();
        Builder.Entity<VideoAsset>().Property(p => p.VideoUri).IsRequired();
        
        Builder.Entity<Tutorial>().HasMany(t => t.Assets);
    }
    
}