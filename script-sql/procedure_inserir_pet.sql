USE petlove_db;
GO

CREATE PROCEDURE InserirPet
	@nome VARCHAR(100),
	@tipo VARCHAR(100),
	@raca VARCHAR(100),
	@idade INT
AS
BEGIN
	INSERT INTO pets(nome, tipo, raca, idade) VALUES(@nome, @tipo, @raca, @idade);
END
GO

EXEC InserirPet 'Coringa', 'Palmito', 'Batman Lovers', 3
