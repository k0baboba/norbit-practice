-- =============================================================
-- Задание «Базы данных». Шаг 3: наполнение таблиц данными.
-- =============================================================

USE GameLibrary;
GO

DELETE FROM dbo.PlaySessions;
DELETE FROM dbo.GamePlatforms;
DELETE FROM dbo.Games;
DELETE FROM dbo.Platforms;
DELETE FROM dbo.Developers;
DELETE FROM dbo.Genres;
GO

-- ---------- Жанры ----------
INSERT INTO dbo.Genres (Name) VALUES
    (N'Экшен'), (N'Ролевая игра'), (N'Стратегия'), (N'Головоломка');
GO

-- ---------- Разработчики ----------
INSERT INTO dbo.Developers (Name, Country, FoundedDate) VALUES
    (N'CD Projekt RED', N'Польша',      '1994-05-01'),
    (N'Valve',          N'США',         '1996-08-24'),
    (N'FromSoftware',   N'Япония',      '1986-11-01'),
    (N'Team Cherry',    N'Австралия',   '2014-01-01');
GO

-- ---------- Платформы ----------
INSERT INTO dbo.Platforms (Name) VALUES
    (N'PC'), (N'PlayStation 5'), (N'Xbox Series X'), (N'Nintendo Switch');
GO

-- ---------- Игры ----------
DECLARE @rpg INT = (SELECT GenreId FROM dbo.Genres WHERE Name = N'Ролевая игра');
DECLARE @action INT = (SELECT GenreId FROM dbo.Genres WHERE Name = N'Экшен');
DECLARE @puzzle INT = (SELECT GenreId FROM dbo.Genres WHERE Name = N'Головоломка');

DECLARE @cdpr INT = (SELECT DeveloperId FROM dbo.Developers WHERE Name = N'CD Projekt RED');
DECLARE @valve INT = (SELECT DeveloperId FROM dbo.Developers WHERE Name = N'Valve');
DECLARE @from INT = (SELECT DeveloperId FROM dbo.Developers WHERE Name = N'FromSoftware');
DECLARE @cherry INT = (SELECT DeveloperId FROM dbo.Developers WHERE Name = N'Team Cherry');

INSERT INTO dbo.Games (Title, Price, ReleaseDate, IsCompleted, GenreId, DeveloperId) VALUES
    (N'The Witcher 3',   1999.00, '2015-05-19 00:00:00', 1, @rpg,    @cdpr),
    (N'Cyberpunk 2077',  2499.50, '2020-12-10 00:00:00', 0, @rpg,    @cdpr),
    (N'Portal 2',         449.00, '2011-04-19 00:00:00', 1, @puzzle, @valve),
    (N'Elden Ring',      3499.00, '2022-02-25 00:00:00', 0, @action, @from),
    (N'Hollow Knight',    620.00, '2017-02-24 00:00:00', 1, @action, @cherry);
GO

-- ---------- Связь игр и платформ (N:N) ----------
INSERT INTO dbo.GamePlatforms (GameId, PlatformId)
SELECT g.GameId, p.PlatformId
FROM dbo.Games AS g
CROSS JOIN dbo.Platforms AS p
WHERE (g.Title = N'The Witcher 3'  AND p.Name IN (N'PC', N'PlayStation 5', N'Nintendo Switch'))
   OR (g.Title = N'Cyberpunk 2077' AND p.Name IN (N'PC', N'PlayStation 5', N'Xbox Series X'))
   OR (g.Title = N'Portal 2'       AND p.Name IN (N'PC'))
   OR (g.Title = N'Elden Ring'     AND p.Name IN (N'PC', N'PlayStation 5', N'Xbox Series X'))
   OR (g.Title = N'Hollow Knight'  AND p.Name IN (N'PC', N'Nintendo Switch'));
GO

-- ---------- Игровые сессии (1:N) ----------
INSERT INTO dbo.PlaySessions (GameId, StartedAt, Hours, Note)
SELECT g.GameId, s.StartedAt, s.Hours, s.Note
FROM dbo.Games AS g
INNER JOIN (VALUES
    (N'The Witcher 3',  CAST('2026-07-01 19:00:00' AS DATETIME2(0)), CAST(3.50 AS DECIMAL(5,2)), N'Прохождение основной линии'),
    (N'The Witcher 3',  CAST('2026-07-03 20:30:00' AS DATETIME2(0)), CAST(2.25 AS DECIMAL(5,2)), N'Побочные задания'),
    (N'Elden Ring',     CAST('2026-07-05 18:00:00' AS DATETIME2(0)), CAST(4.00 AS DECIMAL(5,2)), N'Первый босс'),
    (N'Portal 2',       CAST('2026-07-07 21:00:00' AS DATETIME2(0)), CAST(1.75 AS DECIMAL(5,2)), N'Кооператив'),
    (N'Hollow Knight',  CAST('2026-07-09 17:15:00' AS DATETIME2(0)), CAST(2.00 AS DECIMAL(5,2)), NULL)
) AS s (Title, StartedAt, Hours, Note) ON s.Title = g.Title;
GO

SELECT N'Жанры' AS Таблица, COUNT(*) AS Записей FROM dbo.Genres
UNION ALL SELECT N'Разработчики', COUNT(*) FROM dbo.Developers
UNION ALL SELECT N'Платформы',    COUNT(*) FROM dbo.Platforms
UNION ALL SELECT N'Игры',         COUNT(*) FROM dbo.Games
UNION ALL SELECT N'Игры-Платформы', COUNT(*) FROM dbo.GamePlatforms
UNION ALL SELECT N'Сессии',       COUNT(*) FROM dbo.PlaySessions;
GO
