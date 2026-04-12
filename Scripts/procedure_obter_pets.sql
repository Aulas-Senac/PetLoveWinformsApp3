USE petlove_db;
GO

CREATE PROCEDURE ObterDadosPets
AS 
BEGIN
	SELECT * from petlove_db.dbo.pets;
END
GO

EXEC ObterDadosPets



