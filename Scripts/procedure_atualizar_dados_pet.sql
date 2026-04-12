USE petlove_db;
GO

CREATE PROCEDURE AtualizarDadosPet
	@id INT,
	@nome VARCHAR(100),
	@tipo VARCHAR(100),
	@raca VARCHAR(100),
	@idade INT
AS
BEGIN
	UPDATE pets
	SET 
		nome = @nome,
		tipo = @tipo,
		raca = @raca,
		idade = @idade
	WHERE 
		id_pet = @id
END
GO

EXEC AtualizarDadosPet 1, 'Coringao', 'Palmito', 'Batman Lovers', 3