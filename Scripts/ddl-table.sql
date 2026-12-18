CREATE DATABASE GerenciadorFrotasDB
GO
USE GerenciadorFrotasDB
GO

CREATE TABLE Veiculos(
	Id INT IDENTITY PRIMARY KEY,
	Nome NVARCHAR(40) NOT NULL,
	Modelo NVARCHAR(30) NOT NULL,
	Ano VARCHAR(4) NOT NULL,
	Placa VARCHAR(10) NOT NULL UNIQUE,
	CapacidadeCarga DECIMAL(10,2) NOT NULL,
	Estado VARCHAR(30) NOT NULL,
	QuilometragemUltimaManutencao DECIMAL (10,2) DEFAULT 0 NOT NULL,
	QuilometragemAtual DECIMAL (10,2) NOT NULL,
	AnoIpva INT NULL

	CONSTRAINT CK_Veiculos_Quilometragem CHECK (QuilometragemAtual >= QuilometragemUltimaManutencao)
);

CREATE TABLE Usuarios(
		Id INT IDENTITY PRIMARY KEY,
		Nome VARCHAR(80) NOT NULL,
		Login NVARCHAR(50) NOT NULL UNIQUE,
		SenhaHash NVARCHAR(255) NOT NULL,
		Perfil VARCHAR(30) NOT NULL,
		Ativo BIT NOT NULL DEFAULT 1,

		CONSTRAINT UQ_Usuarios_Id_Perfil UNIQUE (Id, Perfil)
);

CREATE TABLE Motoristas(
	Id INT IDENTITY PRIMARY KEY,
	UsuarioId INT NOT NULL UNIQUE,
	Cpf VARCHAR(15) NOT NULL UNIQUE,
	NumeroCnh VARCHAR(20) NOT NULL UNIQUE,
	CategoriaCnh VARCHAR(3) NOT NULL,
	ValidadeCnh DATETIME2 NOT NULL,

	CONSTRAINT FK_Motorista_Usuarios FOREIGN KEY (UsuarioId)
		REFERENCES Usuarios(Id)
);

CREATE TABLE Viagens(
	Id INT IDENTITY PRIMARY KEY,
	IdVeiculo INT NOT NULL,
	IdMotorista INT NOT NULL,
	IdOperadorEntrada INT NULL,
	IdOperadorSaida INT NOT NULL,
	KmInicio DECIMAL(10,2) NOT NULL,
	KmFim DECIMAL(10,2) NULL,
	HorarioSaida DATETIME2 NOT NULL,
	HorarioRetorno DATETIME2 NULL,
	Resultado NVARCHAR(20) NULL,

	CONSTRAINT CK_Viagens_Km CHECK(KmFim >= KmInicio),

	CONSTRAINT FK_Viagem_Veiculos FOREIGN KEY (IdVeiculo)
		REFERENCES Veiculos(Id),
	CONSTRAINT FK_Viagem_Motoristas FOREIGN KEY (IdMotorista)
		REFERENCES Motoristas(Id),
	CONSTRAINT FK_Viagem_OperadorEntrada FOREIGN KEY (IdOperadorEntrada)
		REFERENCES Usuarios(Id),
	CONSTRAINT FK_Viagem_OperadorSaida FOREIGN KEY (IdOperadorsaida)
		REFERENCES Usuarios(Id)
);

CREATE TABLE Abastecimentos(
	Id INT IDENTITY PRIMARY KEY,
	IdVeiculo INT NOT NULL,
	IdMotorista INT NOT NULL,
	DataHora DATETIME2 NOT NULL,
	QuantidadeLitros DECIMAL(8,2) NOT NULL CHECK(QuantidadeLitros > 0),
	ValorTotal DECIMAL (10,2) NOT NULL CHECK(ValorTotal > 0),
	OdometroKm DECIMAL(10,2) NOT NULL CHECK(Odometro >= 0),

	CONSTRAINT UQ_Abastecimentos_IdVeiculo_DataHora UNIQUE (IdVeiculo, DataHora),

	CONSTRAINT FK_Abastecimentos_Veiculos FOREIGN KEY (IdVeiculo)
		REFERENCES Veiculos(Id),
	CONSTRAINT FK_Abastecimentos_Motoristas FOREIGN KEY (IdMotorista)
		REFERENCES Motoristas(Id),
);

CREATE TABLE ViagensEstornos(
	Id INT IDENTITY PRIMARY KEY,
	IdViagem INT NOT NULL,
	IdGestor INT NOT NULL,
	DataHora DATETIME2 NOT NULL,
	Justificativa VARCHAR(255) NOT NULL,
	PerfilGestor AS CAST('Gestor' AS VARCHAR(30)) PERSISTED,

	CONSTRAINT FK_ViagensEstornos_Viagens FOREIGN KEY (IdViagem)
		REFERENCES Viagens(Id),
	CONSTRAINT FK_ViagensEstornos_Usuarios_Gestor FOREIGN KEY (IdGestor, PerfilGestor)
		REFERENCES Usuarios(Id, Perfil),
);

CREATE TABLE AbastecimentosEstornos(
	Id INT IDENTITY PRIMARY KEY,
	IdAbastecimento INT NOT NULL,
	IdGestor INT NOT NULL,
	DataHora DATETIME2 NOT NULL,
	Justificativa VARCHAR(255) NOT NULL,
	PerfilGestor, AS CAST('Gestor' AS VARCHAR(30)) PERSISTED,

	CONSTRAINT FK_AbastecimentosEstornos_Abastecimentos FOREIGN KEY (IdAbastecimento)
		REFERENCES Abastecimentos(Id),
	CONSTRAINT FK_AbastecimentosEstornos_Usuarios_Gestor FOREIGN KEY (IdGestor, PerfilGestor)
		REFERENCES Usuarios(Id, perfil),
);

CREATE TABLE Ocorrencias(
	Id INT IDENTITY PRIMARY KEY,
	IdViagem INT NOT NULL,
	Descricao NVARCHAR(255) NOT NULL,
	DataHora DATETIME2 NOT NULL,

	CONSTRAINT FK_Ocorrencias FOREIGN KEY (IdViagem)
		REFERENCES Viagens(Id)
);