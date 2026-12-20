using Frota.Domain.Enums;

namespace Frota.Api.Dtos;

public record CriarVeiculoRequest(string Nome,
                                string Placa,
                                string Modelo,
                                int Ano,
                                decimal QuantidadeCarga,
                                decimal KmAtual,
                                int AnoIpva,
                                decimal? KmUltimaManutencao = null);

public record VeiculoResumoResponse(int Id,
                                    string Placa,
                                    string Modelo,
                                    decimal KmAtual,
                                    Estado Estado);

public record VeiculoDetalheResponse(int Id,
                                    string Placa,
                                    string Nome,
                                    string Modelo,
                                    int Ano,
                                    decimal QuantidadeCarga,
                                    decimal KmAtual,
                                    decimal KmUltimaManutencao,
                                    int AnoIpva,
                                    Estado Estado);