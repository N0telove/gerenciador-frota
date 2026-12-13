# Gerenciador de Frota - TransCerrado Logística

> :construction: Projeto em construção :construction:

Sistema para gerenciar a frota, realizando movimentações de viagens, gerando alertas e registrando eventos diversos com regras de validação a atomicidade.

## Principais Regras de Negócio Implementadas
- **Acessos restritos:** cada usuário tem privilégios de acordo com seu perfil.
- **Registros imutáveis:** cada registro não pode ser alterado após persistido. 
- **Estornos:** estornos são feitos para justificar erros em registros.
- **Validações:** toda ação deve respeitar certas validações - um motorista não pode fazer uma viagem com cnh vencida, por exemplo.

## Tecnologias Utilizadas
- **Back-end:** C# / .NET10 (ASP.NET Core Web Api)
- **ORM:** Entity Framework Core
- **Banco de Dados:** Sql Server (T-SQL com `CHECK` e constraints)
- **Front-end:** .NET MAUI
- **Testes:** XUNIT

## Como executar o projeto

### Pré-requisitos
- [.NET10 SDK](https://dotnet.microsoft.com/pt-br/)
- SQL SERVER (LocalDB ou instância Express/Developer)

### Passo a Passo



## Documentação Adicional
- [Especificação de Requisitos de Software (SRS) e Matriz de Responsabilidade](./docs/srs.md)


## Autor
Feito por Luan - [Git: NoteLove](https://github.com/N0telove/gerenciador-frota)