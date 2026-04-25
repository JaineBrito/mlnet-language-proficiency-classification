using MachineLearning.ML;
using MachineLearning.Models;


ExemploClassificacaoMulticlasse();

void ExemploClassificacaoMulticlasse()
{
    var trainer = new PerfilAlunoModelTrainer();
    trainer.CarregarDadosCSV(Path.Combine(AppContext.BaseDirectory, "perfil_aluno_idiomas.csv"));
    trainer.TreinarModelo();

    trainer.AvaliarModelo();
    trainer.AvaliarMelhorModelo();


    var pathModelo = Path.Combine(AppContext.BaseDirectory, "modelo-classificacao_multiclasse.zip");
    trainer.SalvarModelo(pathModelo); 

    var predictor = new PerfilAlunoModelPredictor();
    predictor.CarregarModelo(pathModelo);

    var novoAluno = new PerfilAlunoInputData()
    {
        NotaProfecienciaGramatical = 6.5f,
        NotaCompreensaoOral = 7.0f,
        NotaConversacao = 5.5f
    };

    var resultado = predictor.Prever(novoAluno);
    Console.WriteLine($"Perfil previsto: {resultado.PerfilPrevisto}");

    Console.WriteLine("Pontuação por perfil: ");
    var perfis = new[] { "Iniciante", "Intermediário", "Avançado" };

    for (int cont = 0; cont < resultado.Score.Length; cont++)
    {
        Console.WriteLine($"{perfis[cont]}: {resultado.Score[cont]:P2}");
    }
}
