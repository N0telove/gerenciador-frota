USE GerenciadorFrotasDB;
GO

CREATE INDEX IX_Viagens_IdVeiculo ON Viagens (IdVeiculo);

CREATE INDEX IX_Viagens_IdMotorista ON Viagens (IdMotorista);

CREATE INDEX IX_Motoristas_ValidadeCnh ON Motoristas (ValidadeCnh);

CREATE INDEX IX_Composto_Abastecimentos_ ON Abastecimentos (IdVeiculo, DataHora)
	INCLUDE (OdometroKm, QuantidadeLitros);