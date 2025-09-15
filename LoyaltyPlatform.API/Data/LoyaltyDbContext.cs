using Microsoft.EntityFrameworkCore;
using LoyaltyPlatform.API.Models.Entities;

namespace LoyaltyPlatform.API.Data
{
    public class LoyaltyDbContext : DbContext
    {
        public LoyaltyDbContext(DbContextOptions<LoyaltyDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<PointsHistory> PointsHistory { get; set; }
        public DbSet<Tier> Tiers { get; set; }
        public DbSet<Redemption> Redemptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Member configuration
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.CurrentTier).HasMaxLength(50);
                entity.Property(e => e.TotalPoints).HasDefaultValue(0);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.JoinDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETUTCDATE()");

                // Indexes
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.CurrentTier);
                entity.HasIndex(e => e.IsActive);
            });

            // Transaction configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETUTCDATE()");

                // Relationships
                entity.HasOne(e => e.Member)
                    .WithMany(m => m.Transactions)
                    .HasForeignKey(e => e.MemberId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes
                entity.HasIndex(e => e.MemberId);
                entity.HasIndex(e => e.TransactionDate);
                entity.HasIndex(e => e.TransactionType);
            });

            // PointsHistory configuration
            modelBuilder.Entity<PointsHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ChangeDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");

                // Relationships
                entity.HasOne(e => e.Member)
                    .WithMany(m => m.PointsHistory)
                    .HasForeignKey(e => e.MemberId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Transaction)
                    .WithMany()
                    .HasForeignKey(e => e.TransactionId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Indexes
                entity.HasIndex(e => e.MemberId);
                entity.HasIndex(e => e.ChangeDate);
                entity.HasIndex(e => e.ChangeType);
            });

            // Tier configuration
            modelBuilder.Entity<Tier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Benefits).HasMaxLength(1000);
                entity.Property(e => e.Multiplier).HasColumnType("decimal(3,2)").HasDefaultValue(1.0m);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETUTCDATE()");

                // Indexes
                entity.HasIndex(e => e.MinimumPoints);
            });

            // Redemption configuration
            modelBuilder.Entity<Redemption>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RedemptionDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.RewardDescription).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(RedemptionStatus.Pending);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETUTCDATE()");

                // Relationships
                entity.HasOne(e => e.Member)
                    .WithMany(m => m.Redemptions)
                    .HasForeignKey(e => e.MemberId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes
                entity.HasIndex(e => e.MemberId);
                entity.HasIndex(e => e.RedemptionDate);
                entity.HasIndex(e => e.Status);
            });

            // Seed data for Tiers
            modelBuilder.Entity<Tier>().HasData(
                new Tier { Id = 1, Name = "Bronze", MinimumPoints = 0, Benefits = "Basic rewards and offers", Multiplier = 1.0m },
                new Tier { Id = 2, Name = "Silver", MinimumPoints = 1000, Benefits = "Enhanced rewards, priority support", Multiplier = 1.2m },
                new Tier { Id = 3, Name = "Gold", MinimumPoints = 5000, Benefits = "Premium rewards, exclusive offers, VIP support", Multiplier = 1.5m }
            );
        }
    }
}
