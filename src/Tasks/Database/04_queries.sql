-- =============================================================
-- Задание «Базы данных». Шаг 4: SQL-запросы.
--   1) выборка с фильтрацией и сортировкой
--   2) изменение и удаление данных
--   3) выборка с группировкой
--   4) выборка из связанных таблиц: INNER / LEFT / RIGHT / пересечение
-- =============================================================

USE GameLibrary;
GO

-- -------------------------------------------------------------
-- 1. ВЫБОРКА С ФИЛЬТРАЦИЕЙ И СОРТИРОВКОЙ
-- -------------------------------------------------------------

-- 1.1 Игры дороже 500 рублей, вышедшие после 2014 года,
--     отсортированные по убыванию цены.
SELECT
    g.Title       AS Название,
    g.Price       AS Цена,
    g.ReleaseDate AS ДатаВыхода,
    g.IsCompleted AS Пройдена
FROM dbo.Games AS g
WHERE g.Price > 500
  AND g.ReleaseDate >= '2015-01-01'
ORDER BY g.Price DESC;
GO

-- 1.2 Только пройденные игры (фильтр по булеву полю),
--     сортировка по названию.
SELECT g.Title, g.Price, g.IsCompleted
FROM dbo.Games AS g
WHERE g.IsCompleted = 1
ORDER BY g.Title ASC;
GO

-- -------------------------------------------------------------
-- 2. ИЗМЕНЕНИЕ И УДАЛЕНИЕ ДАННЫХ
-- -------------------------------------------------------------

-- 2.1 UPDATE: снижаем цену на 10% для игр, вышедших до 2016 года.
UPDATE dbo.Games
SET Price = ROUND(Price * 0.9, 2)
WHERE ReleaseDate < '2016-01-01';
GO

-- 2.2 UPDATE: отмечаем конкретную игру как пройденную.
UPDATE dbo.Games
SET IsCompleted = 1
WHERE Title = N'Elden Ring';
GO

-- 2.3 DELETE: удаляем слишком короткие игровые сессии (менее 2 часов).
DELETE FROM dbo.PlaySessions
WHERE Hours < 2.00;
GO

-- -------------------------------------------------------------
-- 3. ВЫБОРКА С ГРУППИРОВКОЙ
-- -------------------------------------------------------------

-- 3.1 Количество игр и средняя цена по каждому жанру.
SELECT
    ge.Name          AS Жанр,
    COUNT(g.GameId)  AS КоличествоИгр,
    AVG(g.Price)     AS СредняяЦена,
    MAX(g.Price)     AS МаксЦена
FROM dbo.Genres AS ge
INNER JOIN dbo.Games AS g ON g.GenreId = ge.GenreId
GROUP BY ge.Name
ORDER BY КоличествоИгр DESC;
GO

-- 3.2 Суммарное время игры по каждой игре, только там,
--     где наиграно более 2 часов (GROUP BY + HAVING).
SELECT
    g.Title      AS Игра,
    SUM(s.Hours) AS ВсегоЧасов,
    COUNT(*)     AS КоличествоСессий
FROM dbo.Games AS g
INNER JOIN dbo.PlaySessions AS s ON s.GameId = g.GameId
GROUP BY g.Title
HAVING SUM(s.Hours) > 2
ORDER BY ВсегоЧасов DESC;
GO

-- -------------------------------------------------------------
-- 4. ВЫБОРКА ИЗ НЕСКОЛЬКИХ СВЯЗАННЫХ ТАБЛИЦ
-- -------------------------------------------------------------

-- 4.1 INNER JOIN (пересечение): игры вместе с жанром и разработчиком.
--     В результат попадают только строки, для которых есть совпадение
--     в обеих таблицах.
SELECT
    g.Title    AS Игра,
    ge.Name    AS Жанр,
    d.Name     AS Разработчик,
    d.Country  AS Страна
FROM dbo.Games AS g
INNER JOIN dbo.Genres AS ge     ON ge.GenreId = g.GenreId
INNER JOIN dbo.Developers AS d  ON d.DeveloperId = g.DeveloperId
ORDER BY g.Title;
GO

-- 4.2 LEFT JOIN: все игры и их сессии.
--     Игры без единой сессии тоже попадут в результат (со значениями NULL).
SELECT
    g.Title       AS Игра,
    s.StartedAt   AS НачалоСессии,
    s.Hours       AS Часов
FROM dbo.Games AS g
LEFT JOIN dbo.PlaySessions AS s ON s.GameId = g.GameId
ORDER BY g.Title, s.StartedAt;
GO

-- 4.3 RIGHT JOIN: все платформы и связанные с ними игры.
--     Платформы, для которых игр нет, тоже будут показаны.
SELECT
    p.Name  AS Платформа,
    g.Title AS Игра
FROM dbo.Games AS g
INNER JOIN dbo.GamePlatforms AS gp ON gp.GameId = g.GameId
RIGHT JOIN dbo.Platforms AS p      ON p.PlatformId = gp.PlatformId
ORDER BY p.Name, g.Title;
GO

-- 4.4 Связь N:N целиком: игра — платформы, через промежуточную таблицу.
SELECT
    g.Title AS Игра,
    STRING_AGG(p.Name, N', ') AS Платформы
FROM dbo.Games AS g
INNER JOIN dbo.GamePlatforms AS gp ON gp.GameId = g.GameId
INNER JOIN dbo.Platforms AS p      ON p.PlatformId = gp.PlatformId
GROUP BY g.Title
ORDER BY g.Title;
GO

-- 4.5 Пересечение множеств оператором INTERSECT:
--     игры, которые доступны и на PC, и на PlayStation 5.
SELECT g.Title
FROM dbo.Games AS g
INNER JOIN dbo.GamePlatforms AS gp ON gp.GameId = g.GameId
INNER JOIN dbo.Platforms AS p      ON p.PlatformId = gp.PlatformId
WHERE p.Name = N'PC'
INTERSECT
SELECT g.Title
FROM dbo.Games AS g
INNER JOIN dbo.GamePlatforms AS gp ON gp.GameId = g.GameId
INNER JOIN dbo.Platforms AS p      ON p.PlatformId = gp.PlatformId
WHERE p.Name = N'PlayStation 5';
GO
