-- =============================================================
-- Задание «Базы данных». Шаг 5: экспорт и импорт базы.
--
-- Два способа переноса базы:
--   1) Полный бэкап .bak — BACKUP DATABASE / RESTORE DATABASE (ниже).
--   2) SQL-дамп (скрипт) — через SSMS:
--      правой кнопкой по базе -> Tasks -> Generate Scripts...
--      -> Advanced -> "Types of data to script" = Schema and data
--      -> сохранить .sql. Такой дамп можно выполнить на другом сервере.
-- =============================================================

USE master;
GO

-- ---------- ЭКСПОРТ: полный бэкап ----------
DECLARE @dir NVARCHAR(500) =
    CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(500));

-- Путь по умолчанию может возвращаться как со слешем на конце, так и без него.
IF RIGHT(@dir, 1) <> N'\'
    SET @dir = @dir + N'\';

DECLARE @backupPath NVARCHAR(500) = @dir + N'GameLibrary.bak';

BACKUP DATABASE GameLibrary
TO DISK = @backupPath
WITH INIT,                       -- перезаписать предыдущий бэкап
     FORMAT,
     NAME = N'GameLibrary — полный бэкап';

PRINT N'Бэкап создан: ' + @backupPath;
GO

-- ---------- Проверка содержимого файла бэкапа ----------
DECLARE @dir NVARCHAR(500) =
    CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(500));
IF RIGHT(@dir, 1) <> N'\'
    SET @dir = @dir + N'\';

DECLARE @headerSql NVARCHAR(MAX) =
    N'RESTORE HEADERONLY FROM DISK = ''' + @dir + N'GameLibrary.bak'';';
EXEC sp_executesql @headerSql;
GO

-- ---------- ИМПОРТ: восстановление из бэкапа ----------
-- Восстанавливаем копию базы под другим именем (GameLibrary_Restored),
-- чтобы не затирать рабочую базу.
DECLARE @dir NVARCHAR(500) =
    CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(500));
IF RIGHT(@dir, 1) <> N'\'
    SET @dir = @dir + N'\';

DECLARE @dataDir NVARCHAR(500) =
    CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(500));
IF RIGHT(@dataDir, 1) <> N'\'
    SET @dataDir = @dataDir + N'\';

DECLARE @sql NVARCHAR(MAX) =
    N'RESTORE DATABASE GameLibrary_Restored FROM DISK = ''' + @dir + N'GameLibrary.bak'' WITH ' +
    N'MOVE ''GameLibrary''     TO ''' + @dataDir + N'GameLibrary_Restored.mdf'', ' +
    N'MOVE ''GameLibrary_log'' TO ''' + @dataDir + N'GameLibrary_Restored_log.ldf'', ' +
    N'RECOVERY, REPLACE;';

EXEC sp_executesql @sql;
PRINT N'База восстановлена из бэкапа как GameLibrary_Restored.';
GO
