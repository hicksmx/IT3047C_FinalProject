using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using IT3047C_FinalProject.Models;

#nullable disable

namespace IT3047C_FinalProject.Migrations
{
    /// <summary>
    /// Loads the starting data: platforms, genres, the 11 seed games (with their platform and
    /// genre links) and one sample review per game. The SQL is the same as
    /// Database/02_SeedData.sql and Database/03_SeedReviews.sql,
    /// so do NOT also run those two scripts after "Update-Database".
    /// </summary>
    [DbContext(typeof(GameReviewContext))]
    [Migration("20261204070100_SeedGameData")]
    public partial class SeedGameData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
/* ---------- Platforms ---------- */
INSERT INTO dbo.Platforms (PlatformName) VALUES
    (N'PC (Windows)'),
    (N'macOS'),
    (N'Linux'),
    (N'PlayStation'),
    (N'PlayStation 2'),
    (N'PlayStation 3'),
    (N'PlayStation 4'),
    (N'PlayStation Vita'),
    (N'Xbox'),
    (N'Xbox 360'),
    (N'Xbox One'),
    (N'Sega Saturn'),
    (N'Game Boy Advance'),
    (N'Nintendo DS'),
    (N'Wii'),
    (N'Wii U'),
    (N'Nintendo Switch'),
    (N'iOS'),
    (N'Android');
""");

            migrationBuilder.Sql("""
/* ---------- Genres ---------- */
INSERT INTO dbo.Genres (GenreName) VALUES
    (N'Action'),
    (N'Action-Adventure'),
    (N'Adventure'),
    (N'Metroidvania'),
    (N'Platformer'),
    (N'Puzzle'),
    (N'RPG'),
    (N'First-Person Shooter'),
    (N'Hack and Slash'),
    (N'Simulation'),
    (N'Indie');
""");

            migrationBuilder.Sql("""
/* ---------- Games ----------
   ReleaseDate is the earliest release of the original game.
   ULTRAKILL's date is its Steam Early Access launch.            */
INSERT INTO dbo.Games (Title, ReleaseDate) VALUES
    (N'Castlevania: Symphony of the Night', '1997-03-20'),
    (N'Stardew Valley',                     '2016-02-26'),
    (N'Cave Story+',                        '2011-11-22'),
    (N'ULTRAKILL',                          '2020-09-03'),
    (N'Castlevania: Aria of Sorrow',        '2003-05-06'),
    (N'Castlevania: Dawn of Sorrow',        '2005-08-25'),
    (N'Half-Life',                          '1998-11-19'),
    (N'The Legend of Zelda: Skyward Sword', '2011-11-18'),
    (N'Portal 2',                           '2011-04-19'),
    (N'Castlevania: Curse of Darkness',     '2005-11-08'),
    (N'Journey',                            '2012-03-13');
""");

            migrationBuilder.Sql("""
/* ---------- GamePlatforms ---------- */
INSERT INTO dbo.GamePlatforms (GameId, PlatformId)
SELECT g.GameId, p.PlatformId
FROM (VALUES
    (N'Castlevania: Symphony of the Night', N'PlayStation'),
    (N'Castlevania: Symphony of the Night', N'Sega Saturn'),
    (N'Castlevania: Symphony of the Night', N'Xbox 360'),
    (N'Castlevania: Symphony of the Night', N'PlayStation 3'),
    (N'Castlevania: Symphony of the Night', N'PlayStation 4'),

    (N'Stardew Valley', N'PC (Windows)'),
    (N'Stardew Valley', N'macOS'),
    (N'Stardew Valley', N'Linux'),
    (N'Stardew Valley', N'PlayStation 4'),
    (N'Stardew Valley', N'Xbox One'),
    (N'Stardew Valley', N'Nintendo Switch'),
    (N'Stardew Valley', N'PlayStation Vita'),
    (N'Stardew Valley', N'iOS'),
    (N'Stardew Valley', N'Android'),

    (N'Cave Story+', N'PC (Windows)'),
    (N'Cave Story+', N'macOS'),
    (N'Cave Story+', N'Linux'),
    (N'Cave Story+', N'Nintendo Switch'),

    (N'ULTRAKILL', N'PC (Windows)'),

    (N'Castlevania: Aria of Sorrow', N'Game Boy Advance'),
    (N'Castlevania: Aria of Sorrow', N'Wii U'),
    (N'Castlevania: Aria of Sorrow', N'PC (Windows)'),
    (N'Castlevania: Aria of Sorrow', N'PlayStation 4'),
    (N'Castlevania: Aria of Sorrow', N'Xbox One'),
    (N'Castlevania: Aria of Sorrow', N'Nintendo Switch'),

    (N'Castlevania: Dawn of Sorrow', N'Nintendo DS'),

    (N'Half-Life', N'PC (Windows)'),
    (N'Half-Life', N'macOS'),
    (N'Half-Life', N'Linux'),
    (N'Half-Life', N'PlayStation 2'),

    (N'The Legend of Zelda: Skyward Sword', N'Wii'),
    (N'The Legend of Zelda: Skyward Sword', N'Nintendo Switch'),

    (N'Portal 2', N'PC (Windows)'),
    (N'Portal 2', N'macOS'),
    (N'Portal 2', N'Linux'),
    (N'Portal 2', N'PlayStation 3'),
    (N'Portal 2', N'Xbox 360'),

    (N'Castlevania: Curse of Darkness', N'PlayStation 2'),
    (N'Castlevania: Curse of Darkness', N'Xbox'),

    (N'Journey', N'PlayStation 3'),
    (N'Journey', N'PlayStation 4'),
    (N'Journey', N'PC (Windows)'),
    (N'Journey', N'iOS')
) AS v (Title, PlatformName)
JOIN dbo.Games     g ON g.Title = v.Title
JOIN dbo.Platforms p ON p.PlatformName = v.PlatformName;
""");

            migrationBuilder.Sql("""
/* ---------- GameGenres ---------- */
INSERT INTO dbo.GameGenres (GameId, GenreId)
SELECT g.GameId, ge.GenreId
FROM (VALUES
    (N'Castlevania: Symphony of the Night', N'Action-Adventure'),
    (N'Castlevania: Symphony of the Night', N'Metroidvania'),
    (N'Castlevania: Symphony of the Night', N'RPG'),

    (N'Stardew Valley', N'Simulation'),
    (N'Stardew Valley', N'RPG'),
    (N'Stardew Valley', N'Indie'),

    (N'Cave Story+', N'Action-Adventure'),
    (N'Cave Story+', N'Metroidvania'),
    (N'Cave Story+', N'Platformer'),
    (N'Cave Story+', N'Indie'),

    (N'ULTRAKILL', N'First-Person Shooter'),
    (N'ULTRAKILL', N'Action'),
    (N'ULTRAKILL', N'Indie'),

    (N'Castlevania: Aria of Sorrow', N'Action-Adventure'),
    (N'Castlevania: Aria of Sorrow', N'Metroidvania'),
    (N'Castlevania: Aria of Sorrow', N'RPG'),

    (N'Castlevania: Dawn of Sorrow', N'Action-Adventure'),
    (N'Castlevania: Dawn of Sorrow', N'Metroidvania'),
    (N'Castlevania: Dawn of Sorrow', N'RPG'),

    (N'Half-Life', N'First-Person Shooter'),
    (N'Half-Life', N'Action'),

    (N'The Legend of Zelda: Skyward Sword', N'Action-Adventure'),

    (N'Portal 2', N'Puzzle'),
    (N'Portal 2', N'Platformer'),

    (N'Castlevania: Curse of Darkness', N'Action-Adventure'),
    (N'Castlevania: Curse of Darkness', N'Hack and Slash'),
    (N'Castlevania: Curse of Darkness', N'RPG'),

    (N'Journey', N'Adventure'),
    (N'Journey', N'Indie')
) AS v (Title, GenreName)
JOIN dbo.Games  g  ON g.Title = v.Title
JOIN dbo.Genres ge ON ge.GenreName = v.GenreName;
""");

            migrationBuilder.Sql("""
INSERT INTO dbo.Reviews (GameId, Username, Score, ReviewText, PlatformId, OtherPlatform)
SELECT g.GameId, v.Username, v.Score, v.ReviewText, p.PlatformId, v.OtherPlatform
FROM (VALUES
    -- Title, Username, Score, ReviewText, PlatformName (dropdown), OtherPlatform ("Other" text)
    (N'Castlevania: Symphony of the Night', N'RetroRex',        10, N'Still the gold standard for exploration.',        NULL,                 N'Emulator'),
    (N'Stardew Valley',                     N'CozyFarmer',       9, N'Easy to lose whole weeks to this.',               N'Nintendo Switch',   NULL),
    (N'Cave Story+',                        N'QuoteFan',         9, N'Short, tight, and a great soundtrack.',           N'PC (Windows)',      NULL),
    (N'ULTRAKILL',                          N'BloodIsFuel',     10, N'Fast, stylish, and endlessly replayable.',        N'PC (Windows)',      NULL),
    (N'Castlevania: Aria of Sorrow',        N'SoulCollector',    9, N'Great soul system and atmosphere.',               N'Game Boy Advance',  NULL),
    (N'Castlevania: Dawn of Sorrow',        N'TouchScreenTim',   7, N'Good game, but the touch-screen seals get old.',  N'Nintendo DS',       NULL),
    (N'Half-Life',                          N'LambdaLou',        9, N'Still holds up. The pacing is excellent.',        N'PC (Windows)',      NULL),
    (N'The Legend of Zelda: Skyward Sword', N'SkyKnight',        7, N'Great dungeons, slow start.',                     N'Wii',               NULL),
    (N'Portal 2',                           N'CakeIsReal',      10, N'Clever puzzles and very funny.',                  N'PC (Windows)',      NULL),
    (N'Castlevania: Curse of Darkness',     N'IsaacsInnocent',   8, N'Fun combat, familiar castle.',                    N'PlayStation 2',     NULL),
    (N'Journey',                            N'SilentWanderer',   9, N'Short and beautiful.',                            N'PlayStation 4',     NULL)
) AS v (Title, Username, Score, ReviewText, PlatformName, OtherPlatform)
JOIN dbo.Games g             ON g.Title = v.Title
LEFT JOIN dbo.Platforms p    ON p.PlatformName = v.PlatformName;
""");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM dbo.Reviews;");
            migrationBuilder.Sql("DELETE FROM dbo.GamePlatforms;");
            migrationBuilder.Sql("DELETE FROM dbo.GameGenres;");
            migrationBuilder.Sql("DELETE FROM dbo.Games;");
            migrationBuilder.Sql("DELETE FROM dbo.Platforms;");
            migrationBuilder.Sql("DELETE FROM dbo.Genres;");
        }
    }
}
