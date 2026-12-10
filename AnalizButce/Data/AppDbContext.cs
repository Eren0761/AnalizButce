using Microsoft.EntityFrameworkCore;
using AnalizButce.Models;
namespace AnalizButce.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<HelpRequest> HelpRequests { get; set; }
        public DbSet<HelpMessage> HelpMessages { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<HelpMessage>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Akaryakıt", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 2, Name = "Ulaşım", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 3, Name = "Otomotiv", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 4, Name = "Sigorta", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 5, Name = "Kira & Konut", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 6, Name = "Faturalar", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 7, Name = "Abonelikler", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 8, Name = "Market & Pazar", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 9, Name = "Restorant & Cafe", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 10, Name = "Giyim", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 11, Name = "Kozmetik", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 12, Name = "Eğlence & Kültür", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 13, Name = "Elektronik & Beyaz Eşya", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 14, Name = "Mobilya & Dekorasyon", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 15, Name = "Sağlık", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 16, Name = "Eğitim & Kırtasiye", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 23, Name = "Kredi Kartı Harcamaları", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 17), ProcessTime = new DateTime(2026, 9, 17)},
                new Category { Id = 17, Name = "Diğer Giderler", IsActive = true, IsIncome = false, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },

                new Category { Id = 18, Name = "Maaş", IsActive = true, IsIncome = true, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 19, Name = "Burs & Kredi", IsActive = true, IsIncome = true, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 20, Name = "Kira Geliri", IsActive = true, IsIncome = true, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 21, Name = "Yatırım & Borsa", IsActive = true, IsIncome = true, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) },
                new Category { Id = 22, Name = "Diğer Gelirler", IsActive = true, IsIncome = true, CreatedTime = new DateTime(2026, 9, 3), ProcessTime = new DateTime(2026, 9, 3) }
             );
        }
    }
}
