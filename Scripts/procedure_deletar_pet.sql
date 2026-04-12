USE petlove_db;
GO

CREATE PROCEDURE DeletarPet
	@id INT
AS
BEGIN
	DELETE FROM pets
	WHERE id_pet = @id;
END
GO

EXEC DeletarPet 1