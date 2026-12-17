CREATE FUNCTION dbo.fn_ConsumoMedioPorPeriodo
(
	@DataInicio DATETIME2,
	@DataFim DATETIME2
)
RETURNS TABLE
AS
RETURN
(
	WITH AbastecimentosComTrecho AS (
		SELECT
			A.IdVeiculo, A.OdometroKm, A.DataHora, A.QuantidadeLitros,
			LAG(A.OdometroKm) OVER (
				PARTITION BY A.IdVeiculo
				ORDER BY A.DataHora ASC
			) AS OdometroAnterior
		FROM Abastecimentos A
		WHERE NOT EXISTS (
			SELECT 1
			FROM AbastecimentosEstornos AE
			WHERE AE.IdAbastecimento = A.Id
		)
	)


	SELECT
		V.Id, V.Placa, V.Modelo,
		COUNT(T.IdVeiculo) AS TrechosCalculados,
		ISNULL(MAX(T.OdometroKm) - MIN(T.OdometroAnterior), 0) AS KmPercorridos,
		ISNULL(SUM(T.QuantidadeLitros), 0) AS LitrosConsumidosNosTrechos, 
		CAST( ISNULL(MAX(T.OdometroKm) - MIN(T.OdometroAnterior) / NULLIF(SUM(T.QuantidadeLitros), 0), 0)
			AS DECIMAL(10, 2)
		) AS ConsumoMedioKmPorLitro
	FROM Veiculos V
	LEFT JOIN AbastecimentosComTrecho T
		ON T.IdVeiculo = V.Id
		AND T.OdometroAnterior IS NOT NULL
		AND T.DataHora >= @DataInicio
		AND T.DataHora <= @DataFim
	GROUP BY V.Id, V.Placa, V.Modelo
);