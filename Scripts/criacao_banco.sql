CREATE DATABASE petlove_db;
GO

USE petlove_db;
GO

CREATE TABLE pets (
	id_pet INT IDENTITY(1, 1) PRIMARY KEY,
	nome VARCHAR(100),
	tipo VARCHAR(100),
	raca VARCHAR(100),
	idade INT
);
GO

SELECT * FROM pets;

use master
GO

drop database petlove_db
GO

drop table pets
GO