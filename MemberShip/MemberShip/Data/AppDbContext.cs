using MemberShip.Models;
using Microsoft.EntityFrameworkCore;

namespace MemberShip.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Membership>(e =>
            {

                e.HasOne(ms => ms.Member)
                    .WithMany(m => m.Memberships)
                    .HasForeignKey(ms => ms.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(ms => ms.Plan)
                    .WithMany(p => p.Memberships)
                    .HasForeignKey(ms => ms.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
