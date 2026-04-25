using System;
using Microsoft.ML.Data;

namespace MachineLearning.Models;

public class PerfilAlunoInputData
{
    [LoadColumn(0)]
    public float NotaProfecienciaGramatical { get; set; }
    [LoadColumn(1)]
    public float NotaCompreensaoOral { get; set; }
    [LoadColumn(2)]
    public float NotaConversacao { get; set; }
    [LoadColumn(3)]
    public string PerfilAluno {get; set; }

}
