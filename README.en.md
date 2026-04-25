# ML.NET Language Proficiency Classification

Language: [Portugues](README.md) | **English**

Study project in C# with ML.NET to classify language proficiency levels using multiclass classification.

The goal is to practice the full Machine Learning workflow in .NET:
- load data;
- train a model;
- evaluate metrics;
- run AutoML;
- save/load model artifacts;
- predict new examples.

## Project structure

- `mlnet-language-proficiency-classification`  
  Class library with ML logic (training, evaluation, persistence, and prediction).
- `mlnet-language-proficiency-classification-console`  
  Console app that runs the end-to-end workflow.

### Main files

- `mlnet-language-proficiency-classification-console/Program.cs`  
  Orchestrates the full process (train -> evaluate -> AutoML -> save -> predict).
- `mlnet-language-proficiency-classification/ML/PerfilAlunoModelTrainer.cs`  
  Contains training, evaluation, AutoML, and model-saving methods.
- `mlnet-language-proficiency-classification/ML/PerfilAlunoModelPredictor.cs`  
  Loads the saved model and performs predictions.
- `mlnet-language-proficiency-classification/Models/PerfilAlunoInputData.cs`  
  Defines CSV input columns (`NotaProfecienciaGramatical`, `NotaCompreensaoOral`, `NotaConversacao`, `PerfilAluno`).
- `mlnet-language-proficiency-classification/Models/PerfilAlunoPredictionResult.cs`  
  Defines prediction output (`PerfilPrevisto`, mapped from `PredictedLabel`, plus `Score`).

## How data is loaded

The CSV dataset is loaded with `LoadFromTextFile<PerfilAlunoInputData>()` using:
- header row (`hasHeader: true`);
- comma separator (`separatorChar: ','`).

Column mapping in `PerfilAlunoInputData`:
- column `0`: `NotaProfecienciaGramatical`;
- column `1`: `NotaCompreensaoOral`;
- column `2`: `NotaConversacao`;
- column `3`: `PerfilAluno` (ground-truth label for training).

## Training pipeline

Inside `PerfilAlunoModelTrainer`:

1. Convert `PerfilAluno` into keyed `Label` (`MapValueToKey`).
2. Concatenate scores into `Features`.
3. Train multiclass classification with `SdcaMaximumEntropy`.
4. Convert `PredictedLabel` from key back to value (`MapKeyToValue`).
5. Generate predictions on the dataset.
6. Compute metrics:
   - `MicroAccuracy`;
   - `MacroAccuracy`;
   - `LogLoss`;
   - `LogLossReduction`.

## AutoML

`AvaliarMelhorModelo()` runs a multiclass AutoML experiment for 60 seconds:
- tests multiple algorithms automatically;
- selects the best run (`BestRun`);
- prints trainer name and metrics;
- updates `modeloTreinado` with the best model found.

## Save and load model

- `SalvarModelo(path)` saves the trained model to a `.zip` file.
- `CarregarModelo(path)` loads that model for future use.

This allows training and inference to be separated.

## Prediction

Prediction is done with:
- `CreatePredictionEngine<PerfilAlunoInputData, PerfilAlunoPredictionResult>()`
- `Predict(novoAluno)`

Project example:
- input: a student with scores (`NotaProfecienciaGramatical = 6.5`, `NotaCompreensaoOral = 7.0`, `NotaConversacao = 5.5`);
- output: `PerfilPrevisto` and score distribution in `Score`.

## How to run

From repository root:

```bash
dotnet restore "mlnet-language-proficiency-classification.sln"
dotnet build "mlnet-language-proficiency-classification.sln" -c Debug
dotnet run --project "mlnet-language-proficiency-classification-console/mlnet-language-proficiency-classification-console.csproj"
```

## Dependencies

In the class library project:
- `Microsoft.ML`
- `Microsoft.ML.AutoML`

## Study notes

- This project is learning-focused, not production-ready.
- To evolve it further, you can:
  - add `TrainTestSplit`;
  - use cross-validation;
  - add more language features (for example: writing, vocabulary, and reading scores);
  - compare different multiclass trainers manually and with AutoML.