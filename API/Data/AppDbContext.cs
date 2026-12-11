using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Member> Members { get; set; }
    public DbSet<Photo> Photos { get; set; }
    public DbSet<MemberLike> Likes { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Connection> Connections { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "member-id", ConcurrencyStamp = "a", Name = "Member", NormalizedName = "MEMBER" },
            new IdentityRole { Id = "moderator-id", ConcurrencyStamp = "b", Name = "Moderator", NormalizedName = "MODERATOR" },
            new IdentityRole { Id = "admin-id", ConcurrencyStamp = "c", Name = "Admin", NormalizedName = "ADMIN" }
        );

        modelBuilder.Entity<MemberLike>().HasKey(x => new { x.SourceMemberId, x.TargetMemberId });

        modelBuilder.Entity<MemberLike>().HasOne(s => s.SourceMember).WithMany(t => t.LikedMembers)
                .HasForeignKey(k => k.SourceMemberId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MemberLike>().HasOne(s => s.TargetMember).WithMany(t => t.LikedByMembers)
                .HasForeignKey(k => k.TargetMemberId).OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Message>().HasOne(s => s.Sender).WithMany(t => t.MessagesSent).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>().HasOne(s => s.Recipient).WithMany(t => t.MessagesReceived).OnDelete(DeleteBehavior.Restrict);

        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(x => x.ToUniversalTime(),
                 x => DateTime.SpecifyKind(x, DateTimeKind.Utc));

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(x => x.HasValue ? x.Value.ToUniversalTime() : null,
                 x => x.HasValue ? DateTime.SpecifyKind(x.Value, DateTimeKind.Utc) : null);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(dateTimeConverter);
                }
                else if (property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(nullableDateTimeConverter);
                }
            }
        }
    }
}
