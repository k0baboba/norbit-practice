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
