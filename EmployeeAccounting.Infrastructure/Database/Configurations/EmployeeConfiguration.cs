using EmployeeAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeAccounting.Infrastructure.Database.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("employees");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.Name).HasColumnName("name").IsRequired();
        builder.Property(x => x.Surname).HasColumnName("surname").IsRequired();
        builder.Property(x => x.MiddleName).HasColumnName("middle_name").IsRequired();
        builder.Property(x => x.BirthDate).HasColumnName("birth_date").HasColumnType("date").IsRequired();
        builder.Property(x => x.BirthPlaceId).HasColumnName("birth_place_id").IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").IsRequired().HasDefaultValue(string.Empty);
        builder.Property(x => x.Email).HasColumnName("email").IsRequired().HasDefaultValue(string.Empty);
        builder.Property(x => x.CurrentAddress).HasColumnName("current_address").IsRequired().HasDefaultValue(string.Empty);
        builder.Property(x => x.PostId).HasColumnName("post_id").IsRequired(false);
        builder.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired(false);
        builder.Property(x => x.Salary).HasColumnName("salary").HasColumnType("numeric").HasDefaultValue(0m).IsRequired();
        builder.Property(x => x.EtcInformation).HasColumnName("etc_information").IsRequired(false);
        builder.Property(x => x.Photo).HasColumnName("photo").HasColumnType("bytea").IsRequired(false);
        builder.Property(x => x.IsDismissed).HasColumnName("is_dismissed").HasDefaultValue(false).IsRequired();

        builder.HasOne(x => x.BirthPlace)
            .WithMany()
            .HasForeignKey(x => x.BirthPlaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Post)
            .WithMany()
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Department)
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
