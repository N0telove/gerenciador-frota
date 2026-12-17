# Documento de Requisitos de Software (SRS)
Projeto: Gerenciador de Frota
Versão: 1.0

## Problema
A TransCerrado Logística possuí um controle defasado manual de sua frota e
vem enfrentando três problemas recorrentes:
- Veículos liberados para viagem sem revisão preventiva;
- Motoristas com CNH vencida;
- Divergência nos relatórios de consumo de combustível.

## Atores
Gestor de Frota -> Gerencia a frota, cadastrando ou inativando veículos, realiza o cadastro de motoristas;
Operador de Portaria -> Consulta disponibilidade da frota, registra movimentos de saída e retorno;
Motorista -> Consultar próprias viagens, registrar abastecimento ou pane durante trajeto.

## Glossário técnico do domínio
Viagens -> trajetos com início e fim, e kilometragem válida
Frota -> conjunto de veículos, placa e modelos válidos
Disponibilidade -> Cada veículo tem um estado definido, só é liberado aquele que está disponível

## Modelo de Dados
- Veículo -> Id(PK), Nome, Modelo, Ano, Placa(unique), CapacidadeCarga, QuilometragemAtual, Estado (enum), AnoIpva, QuilometragemUltimaManutencao;
- Viagem -> Id(PK), IdVeiculo(fk), IdMotorista(FK), Veiculo (Navegação), Motorista (Navegação), IdOperadorEntrada(FK -> Usuario), IdOperadorSaída(FK -> Usuario), KmInicio, KmFim(null), HorarioRetorno, HorarioSaida, Resultado(enum, null), Ocorrencias (Coleção de Navegação);
- Motorista -> Id(PK), UsuarioId(FK), Cpf(unique), NumeroCNH(unique), CategoriaCNH, ValidadeCNH;
- Abastecimento -> Id(PK), IdVeiculo(Fk), IdMotorita(FK), DataHora, QuantidadeLitros, ValorTotal, OdometroKm;
- Usuário -> Id(PK), Nome, Login(unique), SenhaHash, Perfil(enum), Ativo(bool);
- ViagemEstorno -> Id(PK), IdViagem(FK), IdGestor(FK), DataHora, Justificativa;
- AbastecimentoEstorno -> Id(PK), IdAbastecimento(FK), IdGestor(FK), DataHora, Justificativa;
- Ocorrência -> Id(PK), IdViagem(FK), Viagem (Navegação), Descricao, DataHora;

## Relacionamentos
- 1 Motorista faz muitas viagens 1 : N.
- 1 veículo pode ter várias viagens 1 : N; Cada viagem apenas um veículo.
- Motorista aponta para usuário, mas nem todo usuárío é Motorista 1 : 0..1.
- 1 usuário(Operador de Portaria) pode ter várias viagens 1 : N;
- Todo abastecimento referencia 1 Motorista e 1 Veículo; 1 veículo e 1 motorista podem ter vários abastecimentos 1 : N.
- 1 Viagem pode ter várias ocorrências 1 : N.
- O odometroKm é um snapshot do momento do veículo.
- A quilometragemAtual é a soma da antiga com a diferença do inicio e final da viagem. 

## RF (Requisitos Funcionais)
- RF01 (Must) -> Perfis são acessados com login e senha.
====> Aceite: Sistema rejeita acessos com dados incorretos.
- RF02 (Must) -> Apenas o Gestor de Frota pode cadastrar ou inativar veículos e motoristas.
====> Aceite: Não permite gerenciamento dos veículos e motoristas para outros usuários que não sejam o Gestor.
- RF03 (Must) -> Operador de Portaria tem acesso a disponibilidade da frota.
====> Aceite: Funcionalidade deve ser restrita ao Operador.
- RF04 (Should) -> Exportar relatório de consumo médio (Km/L) por veículo e período.
====> Aceite: Relatório deve conter filtros para consulta.
- RF05 (Must) -> O operador de Portaria pode iniciar viagens e registra inicio e final.
====> Aceite: A ação só pode ser permitida caso o veículo esteja disponível e o Motorista esteja com a habilitação em dia.
- RF06 (Must) -> Motorista registra abastecimento e panes no trajeto.
====> Aceite: O abastecimento deve ter receber um snapshot do odometro atual.
- RF07 (Must) -> O sistema deve encerrar a viagem automaticamente após o Operador preencher o resultado.
====> Aceite: Ao encerrar, a quilometragem do veículo deve ser atualizado e o estado alterado.
- RF08 (Must) -> Motorista faz abastecimento preenchendo os dados necessários em relação ao veículo.
====> Aceite: Quilometragem do odômetro não pode ser inferior à atual e data/hora é inserida automaticamente.
- RF09 (Must) -> Registros de viagem e abastecimento não podem ser alterados após criados.
====> Aceite: Ao tentar alterar, sistema deve impedir e avisar o usuário que a ação não pode ser realizada.
- RF10 (Must) -> Gestor pode lançar estornos para erros em registros.
====> Aceite: Estorno deve contar com justificativa e referenciar a ação que deseja estornar.
- RF11 (Should) -> Alertas devem ser enviados ao Gestor sobre vencimentos de CNH.
====> Aceite: Prazo de validade dentro de 30 dias gera alerta.
- RF12 (Should) -> Alerta de revisão preventiva para o Gestor.
====> Aceite: Veículos a menos de 500Km da próxima revisão devem gerar alertas ao Gestor.

## RN (Regras de Negócio)
- RN01 -> Acesso restritos a usuários com permissões. Funcionalidades são restritas a permissões específicas.
- RN02 -> Motoristas não podem realizar viagens com CNH vencida.
- RN03 -> Abastecimentos e viagens são imutáveis. Alteração permitida apenas com estorno do Gestor.
- RN04 -> Kilometragem mínima por viagem. Uma viagem não pode ter kilometragem menor que a inicial.
- RN05 -> Uma viagem não pode ser iniciada se o veículo não estiver disponível ou estiver com uma diferença entre quilometragem atual e quilometragemUltimaManutenção maior ou igual à 10000.
- RN06 -> Estornos de registros devem conter justificativas.

## RFN (Requisitos não Funcionais)
- RNF01 -> Segurança: Login obrigatório. Senhas devem ser guardadas como HASH e sessão expirada após 30 minutos de inatividade.
- RNF02 -> Usabilidade: Operador novo deve gerar uma viagem em menos de 3 minutos.
- RNF03 -> Integridade/Atomicidade: Na mesma operação atômica no banco de dados, o sistema deve encerrar a viagem, atualizar a quilometragem atual e alterar o status do veículo.
- RNF04 -> Desempenho: Em horário comercial, a busca de veículo por placa deve responder em menos de 1 segundo para até 30 usuários simultâneos.
- RNF05 -> Integridade: Abastecimento e Registros são imutáveis, podendo alterar apenas com permissão especial.
- RNF06 -> Interoperabilidade: Relatório exportado deve seguir CVS em UFT-8 com BOM, separador ; e vírgula como separador decimal.

## Matriz de Rastreabilidade
- RF01, RF02, RF06, RF08 Login -> Usuário -> RNF01, RN01: Entrada válida concede acessos; entrada inválida recusa liberação.
- RF03 Consulta -> Veículo -> RNF04: Realizar consultar com vários usuários onlines, a consulta deve ser realizada instantaneamente para o usuário.
- RF05 Saída -> Viagem -> RN02, RN04, RN05: Não atendimento dos requisitos, uma viagem não deve ser iniciada. Requisitos atendidos, inicia a viagem e muda o status do Veículo para Em Viagem.
- RF07 Atomicidade -> Viagem, Veículo -> RNF03 -> Se ocorrer um erro na operação, um rollback deve ser executado.
- RF09, RF10 Integridade, Login -> Viagem, Abastecimento -> RN03, RNF05 -> Estornos são feitos com justificativa pelo Gestor. Tanto o registro errado quanto do estorno são gravados.