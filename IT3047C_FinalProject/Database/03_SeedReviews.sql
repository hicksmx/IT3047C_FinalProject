/* ============================================================
   Game Review Site - Sample review data
   Author   : Max Hicks
   Database : GameReviewDB_Hicks
   Run AFTER the create and seed scripts. One short sample review per game.
   Platform is either a dropdown pick (PlatformName) or "Other" text (OtherPlatform).
   CreatedAtUtc is filled in by the database default (UTC).
   ============================================================ */

USE GameReviewDB_Hicks;
GO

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
GO

/* ---------- Quick check ---------- */
SELECT g.Title, r.Username, r.Score,
       COALESCE(p.PlatformName, r.OtherPlatform) AS PlatformPlayed,
       r.ReviewText, r.CreatedAtUtc
FROM dbo.Reviews r
JOIN dbo.Games g          ON g.GameId = r.GameId
LEFT JOIN dbo.Platforms p ON p.PlatformId = r.PlatformId
ORDER BY g.Title;
GO
