using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WallyWombatsAdmin.Models;

public class Location
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? HoursMonFri { get; set; }
    public string? HoursSatSun { get; set; }
    public string? WaiverUrl { get; set; }
    public string? TicketsUrl { get; set; }
    public string? YoutubeUrl { get; set; }
    public string? HeroImageUrl { get; set; }
    public string? MapEmbedUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool ShowPromo { get; set; }
    public string? PromoHeadline { get; set; }
    public string? PromoBody { get; set; }

    public bool UsesThuSunSplit => string.Equals(Slug, "bullhead-city", StringComparison.OrdinalIgnoreCase);
    public string WeekdayHoursLabel => UsesThuSunSplit ? "Mon–Thu" : "Mon–Fri";
    public string WeekendHoursLabel => UsesThuSunSplit ? "Fri–Sun" : "Sat–Sun";
}

public class GeneralAdmission
{
    public int Id { get; set; }
    public string? GAGroup { get; set; }
    public string? GAName { get; set; }
    public decimal GAPrice { get; set; }
    public string? GACategory { get; set; }
    public string? GAInclusion { get; set; }
    public int? LocationId { get; set; }
}

public class PartyPackage
{
    public int Id { get; set; }
    public string? PackageCategory { get; set; }
    public string? PackageImage { get; set; }
    public string? PackageName { get; set; }
    public decimal PackagePrice { get; set; }
    public string? PackageDescription { get; set; }
    public int? LocationId { get; set; }
}

public class Testimonial
{
    public int Id { get; set; }
    public string? Comments { get; set; }
    public string? CommentBy { get; set; }
    public string? CommentByPicture { get; set; }
    public DateTime DateCreated { get; set; }
}

public class FAQ
{
    public int Id { get; set; }
    public string? Category { get; set; }
    public string? Question { get; set; }
    public string? Answer { get; set; }
}

public class SocialCard
{
    public int Id { get; set; }
    public string Platform { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Url { get; set; }
    public string? Thumbnail { get; set; }
    public string? YouTubeId { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class SiteSetting
{
    public int Id { get; set; }
    public string SettingKey { get; set; } = "";
    public string? SettingValue { get; set; }
}

public class Friend
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ShortName { get; set; }
    public string? Tagline { get; set; }
    public string? Headline { get; set; }
    public string? Greeting { get; set; }
    public string? Intro { get; set; }
    public string? Story { get; set; }
    public string? Image { get; set; }
    public string? FactsText { get; set; }
    public string? LovesText { get; set; }
    public string? DidYouKnow { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Subscriber
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime DateCreated { get; set; }
}

public class Users
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? UserName { get; set; }
    public string? EmailAddress { get; set; }
    public string? Password { get; set; }
    public string? ProfilePicture { get; set; }
    public bool IsActive { get; set; }
    public DateTime DateCreated { get; set; }
}

public class WWContext : DbContext
{
    public WWContext(DbContextOptions<WWContext> options) : base(options) { }

    public DbSet<Location> Location => Set<Location>();
    public DbSet<GeneralAdmission> GeneralAdmission => Set<GeneralAdmission>();
    public DbSet<PartyPackage> PartyPackage => Set<PartyPackage>();
    public DbSet<Testimonial> Testimonial => Set<Testimonial>();
    public DbSet<FAQ> FAQ => Set<FAQ>();
    public DbSet<SocialCard> SocialCards => Set<SocialCard>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<Users> Users => Set<Users>();
    public DbSet<Friend> Friends => Set<Friend>();
    public DbSet<Subscriber> Subscribers => Set<Subscriber>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GeneralAdmission>().Property(e => e.GAPrice).HasPrecision(10, 2);
        modelBuilder.Entity<PartyPackage>().Property(e => e.PackagePrice).HasPrecision(10, 2);
        modelBuilder.Entity<Location>().HasIndex(l => l.Slug).IsUnique();
        modelBuilder.Entity<SiteSetting>().HasIndex(s => s.SettingKey).IsUnique();
        modelBuilder.Entity<SocialCard>().Property(s => s.Platform).HasMaxLength(40);
        modelBuilder.Entity<SocialCard>().Property(s => s.Title).HasMaxLength(300);
        modelBuilder.Entity<SiteSetting>().Property(s => s.SettingKey).HasMaxLength(80);
        modelBuilder.Entity<SiteSetting>().Property(s => s.SettingValue).HasMaxLength(2000);
        modelBuilder.Entity<Subscriber>().ToTable("Subscribers");
        modelBuilder.Entity<Subscriber>().HasIndex(s => s.Email).IsUnique();
        modelBuilder.Entity<Subscriber>().Property(s => s.Email).HasMaxLength(200);
        modelBuilder.Entity<Subscriber>().Property(s => s.FirstName).HasMaxLength(120);
        modelBuilder.Entity<Subscriber>().Property(s => s.LastName).HasMaxLength(120);
    }
}

public static class Passwords
{
    private static readonly PasswordHasher<Users> Hasher = new();

    public static bool Check(Users user, string password, WWContext db)
    {
        if (string.IsNullOrEmpty(password) || user.Password == null) return false;
        if (user.Password.StartsWith("PBKDF2:", StringComparison.Ordinal))
        {
            var result = Hasher.VerifyHashedPassword(user, user.Password[7..], password);
            return result != PasswordVerificationResult.Failed;
        }

        if (!string.Equals(user.Password, password, StringComparison.Ordinal)) return false;
        user.Password = Hash(user, password);
        db.SaveChanges();
        return true;
    }

    public static string Hash(Users user, string password) => "PBKDF2:" + Hasher.HashPassword(user, password);
}
