using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.ML.Data;

namespace MachineLearning.Models;

public class PerfilAlunoPredictionResult
{
    [ColumnName("PredictedLabel")]
   public string PerfilPrevisto { get; set; }

   public float [] Score { get; set; }
}
