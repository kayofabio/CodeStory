
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LogController logController;
    [SerializeField] private SceneController sceneController;
    [SerializeField] private PhaseManager phaseManager;
    [SerializeField] private EndingController endingController;
    [SerializeField] private TMPro.TMP_Text objectiveText;
    [SerializeField] private UnityEngine.UI.Button nextPhaseButton;
    [SerializeField] private StoryPresentation presentation;
    [SerializeField] private IDEController ideController;
    public event System.Action<bool> ExecutionStateChanged;
    private bool executing;
    private PythonRunner pythonRunner;

    private PhaseEvaluator phaseEvaluator;

    private void Start()
    {
        pythonRunner = new PythonRunner();
        phaseEvaluator = new PhaseEvaluator();
        nextPhaseButton.gameObject.SetActive(false);
        nextPhaseButton.onClick.AddListener(AvancarParaProximaFase);
        ApresentarFaseAtual();
    }

    public async void ExecutarCodigo(string codigo)
    {
        if (executing) return;
        int numeroFase = phaseManager.FaseAtual;
        var fase = PhaseCatalog.Get(numeroFase);
        if (fase == null)
        {
            logController.MostrarMensagem("> Esta fase ainda nao esta implementada.");
            return;
        }

        bool primeirasPalavras = numeroFase == 1;
        executing = true;
        try
        {
            endingController.OcultarFinal();
            if (primeirasPalavras) sceneController.MostrarFala(fase.Intro);
            else sceneController.OcultarBalao();
            nextPhaseButton.interactable = false;
            ExecutionStateChanged?.Invoke(true);
            logController.MostrarMensagem(
                "> Executando codigo Python..."
            );

            var resultado = await pythonRunner.ExecutarAsync(codigo, fase.PrintOnly, avaliarPiquenique: numeroFase == 3);
            if (this == null || phaseManager.FaseAtual != numeroFase) return;

            if (!string.IsNullOrEmpty(resultado.erro))
            {
                string erro = resultado.erro;

                if (erro.StartsWith("FASE1_APENAS_PRINT:"))
                {
                    string mensagem = "Lia ainda nao aprendeu a fazer isso! Nesta fase, use apenas print() para ajuda-la a falar.";
                    logController.MostrarMensagem("> " + mensagem);
                    sceneController.MostrarFala(mensagem);
                }
                else if (erro.Contains("SyntaxError"))
                {
                    logController.MostrarMensagem(
                        "> Erro de sintaxe!\n" +
                        "> Verifique parenteses, aspas e a escrita do codigo."
                    );
                }
                else if (erro.Contains("NameError"))
                {
                    logController.MostrarMensagem(
                        "> Nome nao encontrado!\n" +
                        "> Verifique se voce criou a variavel antes de usa-la."
                    );
                }
                else if (erro.Contains("ZeroDivisionError"))
                {
                    logController.MostrarMensagem(
                        "> Nao e possivel dividir um numero por zero."
                    );
                }
                else
                {
                    logController.MostrarMensagem(
                        "> O Python encontrou um erro:\n" + erro
                    );
                }

                return;
            }
            var avaliacao = phaseEvaluator.Avaliar(numeroFase, resultado);
            if (avaliacao.Feedback != null)
            {
                if (!primeirasPalavras && !string.IsNullOrEmpty(resultado.saida))
                    sceneController.MostrarSaida(resultado.saida, numeroFase);
                logController.MostrarMensagem(avaliacao.Feedback);
                return;
            }

            if (avaliacao.Concluida && phaseManager.TemProximaFase)
            {
                nextPhaseButton.gameObject.SetActive(true);
            }

            string mensagemLog =
                "> Codigo executado com sucesso.\n> " + resultado.saida;

            if (avaliacao.TemFinalAlternativo)
            {
                endingController.MostrarFinal(
                    avaliacao.TituloFinal,
                    avaliacao.MensagemFinal
                );
            }
            logController.MostrarMensagem(mensagemLog);
            if (primeirasPalavras)
                sceneController.MostrarPrimeirasPalavras(resultado.saida);
            else
            {
                sceneController.MostrarFala(avaliacao.Fala);
                sceneController.MostrarSaida(resultado.saida, numeroFase);
            }
        }
        finally
        {
            executing = false;
            if (this != null)
            {
                nextPhaseButton.interactable = true;
                ExecutionStateChanged?.Invoke(false);
            }
        }
    }

    private void AvancarParaProximaFase()
    {
        if (executing || !nextPhaseButton.gameObject.activeSelf) return;

        if (!phaseManager.AvancarFase())
        {
            logController.MostrarMensagem(
                "> Voce chegou a ultima fase disponivel."
            );

            nextPhaseButton.gameObject.SetActive(false);
            return;
        }

        if (ideController != null) ideController.LimparCodigo();
        endingController.OcultarFinal();
        nextPhaseButton.gameObject.SetActive(false);
        ApresentarFaseAtual();
    }

    private void ApresentarFaseAtual()
    {
        int numeroFase = phaseManager.FaseAtual;
        var fase = PhaseCatalog.Get(numeroFase);
        if (fase == null) return;

        if (presentation != null) presentation.ShowPhase(numeroFase);
        sceneController.MostrarFala(fase.Intro);
        objectiveText.text = fase.Objective;
        logController.MostrarMensagem(fase.IntroLog);
    }

}
