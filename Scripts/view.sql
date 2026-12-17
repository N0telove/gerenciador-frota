USE GerenciadorFrotasDB;
GO

CREATE OR ALTER VIEW VW_Veiculos_UltimaManutencao AS 
(
	SELECT V.Id, V.Modelo, V.Placa, V.Ano, (V.QuilometragemAtual - V.QuilometragemUltimaManutencao) AS KmDesdeUltimaManutecao
	FROM Veiculos V
	WHERE (V.QuilometragemAtual - V.QuilometragemUltimaManutencao) >= 9500
);
GO

SELECT * FROM Veiculos;

INSERT INTO Veiculos (Nome, Modelo, Ano, Placa, CapacidadeCarga, Estado, QuilometragemAtual, QuilometragemUltimaManutencao)
VALUES
	('Nome', 'Modelo', 2007, 'ALCD031', 3000, 'Disponivel', 14900, 5000),
	('Nome2', 'Modelo2', 2020, 'PCLS040', 2500, 'Manutencao', 10000, 1000),
	('Nome3', 'Modelo3', 2018, 'LEMD039', 5000, 'Disponivel', 10000, 500),
	('Nome4', 'Modelo4', 2010, 'ASDW032', 3500, 'Indisponivel', 14000, 5000);

SELECT * FROM VW_Veiculos_UltimaManutencao;