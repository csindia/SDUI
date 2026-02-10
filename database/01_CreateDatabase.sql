-- ============================================
-- SDUI News & Blogs Application
-- Database Creation Script
-- ============================================

-- Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SDUINewsDB')
BEGIN
    CREATE DATABASE SDUINewsDB;
END
GO

USE SDUINewsDB;
GO

PRINT 'Database SDUINewsDB created successfully.';
