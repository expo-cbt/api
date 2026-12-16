using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ExpoCbtApi.Data.Entities;

namespace ExpoCbtApi.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> u)
    {
        u.Property(x => x.Name).HasMaxLength(100).IsRequired();
        u.Property(x => x.Website).HasMaxLength(200);

        u.OwnsOne(x => x.Address, a =>
        {
            a.Property(p => p.Street).HasMaxLength(200);
            a.Property(p => p.City).HasMaxLength(100);
            a.Property(p => p.Zipcode).HasMaxLength(20);
            a.OwnsOne(p => p.Geo);
        });

        u.OwnsOne(x => x.Company, c =>
        {
            c.Property(p => p.Name).HasMaxLength(150);
        });
    }
}