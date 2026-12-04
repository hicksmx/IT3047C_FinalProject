using Microsoft.EntityFrameworkCore;

namespace IT3047C_FinalProject.Models
{
    public class GameReviewContext : DbContext
    {
        public GameReviewContext(DbContextOptions<GameReviewContext> options)
            : base(options)
        { }

        public DbSet<Game> Games => Set<Game>();
        public DbSet<Platform> Platforms => Set<Platform>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<GamePlatform> GamePlatforms => Set<GamePlatform>();
        public DbSet<GameGenre> GameGenres => Set<GameGenre>();
        public DbSet<Review> Reviews => Set<Review>();

        // Fluent API: keeps the generated tables identical to the hand-written
        // Database/01_CreateTables.sql script.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>(e =>
            {
                e.ToTable("Games");
                e.HasKey(x => x.GameId).HasName("PK_Games");
                e.Property(x => x.Title).HasMaxLength(200).IsRequired();
                e.Property(x => x.ReleaseDate).HasColumnType("date");
                e.HasIndex(x => new { x.Title, x.ReleaseDate })
                    .IsUnique()
                    .HasDatabaseName("UQ_Games_Title_ReleaseDate");
            });

            modelBuilder.Entity<Platform>(e =>
            {
                e.ToTable("Platforms");
                e.HasKey(x => x.PlatformId).HasName("PK_Platforms");
                e.Property(x => x.PlatformName).HasMaxLength(100).IsRequired();
                e.HasIndex(x => x.PlatformName)
                    .IsUnique()
                    .HasDatabaseName("UQ_Platforms_PlatformName");
            });

            modelBuilder.Entity<Genre>(e =>
            {
                e.ToTable("Genres");
                e.HasKey(x => x.GenreId).HasName("PK_Genres");
                e.Property(x => x.GenreName).HasMaxLength(100).IsRequired();
                e.HasIndex(x => x.GenreName)
                    .IsUnique()
                    .HasDatabaseName("UQ_Genres_GenreName");
            });

            modelBuilder.Entity<GamePlatform>(e =>
            {
                e.ToTable("GamePlatforms");
                e.HasKey(x => new { x.GameId, x.PlatformId }).HasName("PK_GamePlatforms");
                e.HasOne(x => x.Game).WithMany(g => g.GamePlatforms)
                    .HasForeignKey(x => x.GameId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_GamePlatforms_Games");
                e.HasOne(x => x.Platform).WithMany(p => p.GamePlatforms)
                    .HasForeignKey(x => x.PlatformId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_GamePlatforms_Platforms");
            });

            modelBuilder.Entity<GameGenre>(e =>
            {
                e.ToTable("GameGenres");
                e.HasKey(x => new { x.GameId, x.GenreId }).HasName("PK_GameGenres");
                e.HasOne(x => x.Game).WithMany(g => g.GameGenres)
                    .HasForeignKey(x => x.GameId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_GameGenres_Games");
                e.HasOne(x => x.Genre).WithMany(g => g.GameGenres)
                    .HasForeignKey(x => x.GenreId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_GameGenres_Genres");
            });

            modelBuilder.Entity<Review>(e =>
            {
                e.ToTable("Reviews", t =>
                {
                    t.HasCheckConstraint("CK_Reviews_Score", "[Score] BETWEEN 1 AND 10");
                    t.HasCheckConstraint("CK_Reviews_Username", "LEN(LTRIM(RTRIM([Username]))) > 0");
                    t.HasCheckConstraint("CK_Reviews_PlatformSource",
                        "([PlatformId] IS NOT NULL AND [OtherPlatform] IS NULL) OR " +
                        "([PlatformId] IS NULL AND [OtherPlatform] IS NOT NULL AND LEN(LTRIM(RTRIM([OtherPlatform]))) > 0)");
                });
                e.HasKey(x => x.ReviewId).HasName("PK_Reviews");
                e.Property(x => x.Username).HasMaxLength(50).IsRequired();
                e.Property(x => x.Score).IsRequired();
                e.Property(x => x.ReviewText).IsRequired();
                e.Property(x => x.OtherPlatform).HasMaxLength(100);
                e.Property(x => x.CreatedAtUtc)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .ValueGeneratedOnAdd();
                e.Ignore(x => x.PlatformPlayed);

                e.HasOne(x => x.Game).WithMany(g => g.Reviews)
                    .HasForeignKey(x => x.GameId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Reviews_Games");
                e.HasOne(x => x.Platform).WithMany()
                    .HasForeignKey(x => x.PlatformId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Reviews_Platforms");

                e.HasIndex(x => x.GameId).HasDatabaseName("IX_Reviews_GameId");
            });
        }
    }
}
