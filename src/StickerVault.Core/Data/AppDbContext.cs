using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StickerVault.Core.Entities;

namespace StickerVault.Core.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Sticker> Stickers => Set<Sticker>();
    public DbSet<UserStickerEntry> UserStickerEntries => Set<UserStickerEntry>();
    public DbSet<TradeProposal> TradeProposals => Set<TradeProposal>();
    public DbSet<TradeProposalItem> TradeProposalItems => Set<TradeProposalItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserStickerEntry>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.StickerId }).IsUnique();
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Sticker).WithMany().HasForeignKey(e => e.StickerId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TradeProposal>(entity =>
        {
            entity.HasOne(e => e.Offerer).WithMany().HasForeignKey(e => e.OffererId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Receiver).WithMany().HasForeignKey(e => e.ReceiverId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Items).WithOne(i => i.Proposal).HasForeignKey(i => i.TradeProposalId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TradeProposalItem>(entity =>
        {
            entity.HasOne(e => e.Sticker).WithMany().HasForeignKey(e => e.StickerId).OnDelete(DeleteBehavior.Restrict);
        });

        // Seed 200 stickers with Portuguese football team cards
        var stickers = Enumerable.Range(1, 200).Select(n => new Sticker
        {
            Id = n,
            Name = $"Sticker #{n}",
            Number = n,
            SeriesName = "Portugal Football 2026",
            PictureUrl = $"/images/stickers/sticker-{n}.svg",
            Rarity = n <= 120 ? Rarity.Common : n <= 170 ? Rarity.Uncommon : n <= 190 ? Rarity.Rare : Rarity.UltraRare
        }).ToArray();

        modelBuilder.Entity<Sticker>().HasData(stickers);
    }
}
