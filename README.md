# ML.NET Language Proficiency Classification

Idioma: **Portugues** | [English](README.en.md)

Projeto de estudo em C# com ML.NET para classificar o nivel de proficiencia em idiomas usando classificacao multiclasse.

O objetivo e praticar o fluxo completo de Machine Learning no .NET:
- carregar dados;
- treinar modelo;
- avaliar metricas;
- executar AutoML;
- salvar/carregar modelo;
- prever novos exemplos.

## Estrutura do projeto

- `mlnet-language-proficiency-classification`  
  Biblioteca com a logica de ML (treino, avaliacao, persistencia e predicao).
- `mlnet-language-proficiency-classification-console`  
  Aplicacao de console que executa o fluxo completo.

### Arquivos principais

- `mlnet-language-proficiency-classification-console/Program.cs`  
  Orquestra todo o processo (treino -> avaliacao -> AutoML -> salvar -> prever).
- `mlnet-language-proficiency-classification/ML/PerfilAlunoModelTrainer.cs`  
  Contem os metodos de treino, avaliacao, AutoML e salvamento do modelo.
- `mlnet-language-proficiency-classification/ML/PerfilAlunoModelPredictor.cs`  
  Carrega o modelo salvo e faz previsoes.
- `mlnet-language-proficiency-classification/Models/PerfilAlunoInputData.cs`  
  Define as colunas de entrada do CSV (`NotaProfecienciaGramatical`, `NotaCompreensaoOral`, `NotaConversacao`, `PerfilAluno`).
- `mlnet-language-proficiency-classification/Models/PerfilAlunoPredictionResult.cs`  
  Define a saida da predicao (`PerfilPrevisto`, mapeado de `PredictedLabel`, e `Score`).

## Como os dados sao lidos

O dataset CSV e carregado por `LoadFromTextFile<PerfilAlunoInputData>()` com:
- cabecalho (`hasHeader: true`);
- separador virgula (`separatorChar: ','`).

Mapeamento de colunas no `PerfilAlunoInputData`:
- coluna `0`: `NotaProfecienciaGramatical`;
- coluna `1`: `NotaCompreensaoOral`;
- coluna `2`: `NotaConversacao`;
- coluna `3`: `PerfilAluno` (rotulo real para treino).

## Pipeline de treino

No `PerfilAlunoModelTrainer`:

1. Converte `PerfilAluno` para chave em `Label` (`MapValueToKey`).
2. Concatena notas em `Features`.
3. Treina classificacao multiclasse com `SdcaMaximumEntropy`.
4. Converte `PredictedLabel` de chave para texto (`MapKeyToValue`).
5. Gera previsoes sobre os dados.
6. Calcula metricas:
   - `MicroAccuracy`;
   - `MacroAccuracy`;
   - `LogLoss`;
   - `LogLossReduction`.

## AutoML

O metodo `AvaliarMelhorModelo()` roda um experimento de classificacao multiclasse por 60 segundos:
- testa algoritmos automaticamente;
- escolhe o melhor `BestRun`;
- imprime nome do treinador e metricas;
- atualiza `modeloTreinado` para o melhor modelo encontrado.

## Salvar e carregar modelo

- `SalvarModelo(path)` salva o modelo treinado em arquivo `.zip`.
- `CarregarModelo(path)` recupera esse modelo para uso futuro.

Isso permite separar treino e inferencia.

## Predicao

A predicao e feita com:
- `CreatePredictionEngine<PerfilAlunoInputData, PerfilAlunoPredictionResult>()`
- `Predict(novoAluno)`

Exemplo do projeto:
- entrada: aluno com notas (`NotaProfecienciaGramatical = 6.5`, `NotaCompreensaoOral = 7.0`, `NotaConversacao = 5.5`);
- saida: `PerfilPrevisto` e distribuicao de probabilidade em `Score`.

## Como executar

Na raiz do repositorio:

```bash
dotnet restore "mlnet-language-proficiency-classification.sln"
dotnet build "mlnet-language-proficiency-classification.sln" -c Debug
dotnet run --project "mlnet-language-proficiency-classification-console/mlnet-language-proficiency-classification-console.csproj"
```

## Dependencias

No projeto de biblioteca:
- `Microsoft.ML`
- `Microsoft.ML.AutoML`

## Observacoes de estudo

- O projeto e focado em aprendizado, nao em producao.
- Para evoluir, voce pode:
  - fazer `TrainTestSplit`;
  - usar validacao cruzada;
  - incluir mais atributos de linguagem (ex.: escrita, vocabulario, leitura);
  - comparar diferentes treinadores de classificacao manualmente e por AutoML.