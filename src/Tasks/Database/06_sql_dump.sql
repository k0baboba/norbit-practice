-- =============================================================
-- SQL-дамп базы GameLibrary: структура и данные одним файлом.
-- Второй способ переноса базы (первый — бэкап .bak, см. 05_backup_and_restore.sql).
-- Скрипт самодостаточный: создаёт базу, таблицы, связи, индексы и наполняет данными.
-- Запуск: sqlcmd -S <сервер> -E -f 65001 -i 06_sql_dump.sql
-- =============================================================

-- =============================================================
-- Задание «Базы данных». Шаг 1: создание базы данных.
-- Предметная область: личная игровая библиотека (хобби).
-- =============================================================

IF DB_ID(N'GameLibrary') IS NULL
BEGIN
    CREATE DATABASE GameLibrary;
END
GO

USE GameLibrary;
GO

PRINT N'База данных GameLibrary готова.';
GO

-- =============================================================
-- Задание «Базы данных». Шаг 2: создание таблиц, связей и индекса.
--
-- Использованные типы полей:
--   строка          — NVARCHAR
--   десятичное      — DECIMAL
--   дата и время    — DATETIME2 / DATE
--   guid            — UNIQUEIDENTIFIER
--   булевый         — BIT
--
-- Связи:
--   1:N — Genres -> Games, Developers -> Games, Games -> PlaySessions
--   N:N — Games <-> Platforms (через таблицу GamePlatforms)
-- =============================================================

USE GameLibrary;
GO

-- Удаляем в порядке, обратном зависимостям (для повторного запуска скрипта).
DROP TABLE IF EXISTS dbo.PlaySessions;
DROP TABLE IF EXISTS dbo.GamePlatforms;
DROP TABLE IF EXISTS dbo.Games;
DROP TABLE IF EXISTS dbo.Platforms;
DROP TABLE IF EXISTS dbo.Developers;
DROP TABLE IF EXISTS dbo.Genres;
GO

-- ---------- Справочник жанров ----------
CREATE TABLE dbo.Genres
(
    GenreId     INT             IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(100)   NOT NULL,          -- строка
    CONSTRAINT PK_Genres PRIMARY KEY (GenreId)
);
GO

-- ---------- Разработчики ----------
CREATE TABLE dbo.Developers
(
    DeveloperId INT             IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(200)   NOT NULL,          -- строка
    Country     NVARCHAR(100)   NULL,              -- строка
    FoundedDate DATE            NULL,              -- дата
    CONSTRAINT PK_Developers PRIMARY KEY (DeveloperId)
);
GO

-- ---------- Платформы ----------
CREATE TABLE dbo.Platforms
(
    PlatformId  INT             IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(100)   NOT NULL,          -- строка
    CONSTRAINT PK_Platforms PRIMARY KEY (PlatformId)
);
GO

-- ---------- Игры ----------
CREATE TABLE dbo.Games
(
    GameId      UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Games_GameId DEFAULT NEWID(), -- guid
    Title       NVARCHAR(200)    NOT NULL,         -- строка
    Price       DECIMAL(10, 2)   NOT NULL,         -- десятичное число
    ReleaseDate DATETIME2(0)     NOT NULL,         -- дата и время
    IsCompleted BIT              NOT NULL CONSTRAINT DF_Games_IsCompleted DEFAULT 0,  -- булевый
    GenreId     INT              NOT NULL,
    DeveloperId INT              NOT NULL,
    CONSTRAINT PK_Games PRIMARY KEY (GameId),
    CONSTRAINT FK_Games_Genres
        FOREIGN KEY (GenreId)     REFERENCES dbo.Genres (GenreId),
    CONSTRAINT FK_Games_Developers
        FOREIGN KEY (DeveloperId) REFERENCES dbo.Developers (DeveloperId),
    CONSTRAINT CK_Games_Price CHECK (Price >= 0)
);
GO

-- ---------- Связь N:N между играми и платформами ----------
CREATE TABLE dbo.GamePlatforms
(
    GameId     UNIQUEIDENTIFIER NOT NULL,
    PlatformId INT              NOT NULL,
    CONSTRAINT PK_GamePlatforms PRIMARY KEY (GameId, PlatformId),
    CONSTRAINT FK_GamePlatforms_Games
        FOREIGN KEY (GameId)     REFERENCES dbo.Games (GameId)         ON DELETE CASCADE,
    CONSTRAINT FK_GamePlatforms_Platforms
        FOREIGN KEY (PlatformId) REFERENCES dbo.Platforms (PlatformId) ON DELETE CASCADE
);
GO

-- ---------- Игровые сессии (1:N от игры) ----------
CREATE TABLE dbo.PlaySessions
(
    SessionId INT            IDENTITY(1,1) NOT NULL,
    GameId    UNIQUEIDENTIFIER NOT NULL,
    StartedAt DATETIME2(0)   NOT NULL,             -- дата и время
    Hours     DECIMAL(5, 2)  NOT NULL,             -- десятичное число
    Note      NVARCHAR(300)  NULL,                 -- строка
    CONSTRAINT PK_PlaySessions PRIMARY KEY (SessionId),
    CONSTRAINT FK_PlaySessions_Games
        FOREIGN KEY (GameId) REFERENCES dbo.Games (GameId) ON DELETE CASCADE,
    CONSTRAINT CK_PlaySessions_Hours CHECK (Hours > 0)
);
GO

-- =============================================================
-- Уникальный индекс.
-- Ставим на dbo.Games(Title): в личной библиотеке одна и та же игра
-- не должна заводиться дважды, а поиск по названию — самый частый сценарий.
-- Обоснование и минусы подробно описаны в README.md.
-- =============================================================
CREATE UNIQUE INDEX UX_Games_Title ON dbo.Games (Title);
GO

-- Неуникальные индексы на внешние ключи — ускоряют соединения.
CREATE INDEX IX_Games_GenreId       ON dbo.Games (GenreId);
CREATE INDEX IX_Games_DeveloperId   ON dbo.Games (DeveloperId);
CREATE INDEX IX_PlaySessions_GameId ON dbo.PlaySessions (GameId);
GO

PRINT N'Таблицы, связи и индексы созданы.';
GO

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
