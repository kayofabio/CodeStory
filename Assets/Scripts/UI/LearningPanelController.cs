using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LearningPanelController : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject learningPanel;
    [SerializeField] private TMP_Text learningTitle;
    [SerializeField] private TMP_Text learningPhase;
    [SerializeField] private TMP_Text learningContent;
    [SerializeField] private TMP_Text learningExample;
    [SerializeField] private TMP_Text learningOutput;

    [Header("Botões")]
    [SerializeField] private Button learnButton;
    [SerializeField] private Button closeButton;

    [Header("Fases")]
    [SerializeField] private PhaseManager phaseManager;

    [SerializeField] private Button useExampleButton;
    [SerializeField] private IDEController ideController;

    private string exemploAtual;

    private void Start()
    {
        learnButton.onClick.AddListener(AbrirPainel);
        closeButton.onClick.AddListener(FecharPainel);
        useExampleButton.onClick.AddListener(UsarExemplo);

        learningPanel.SetActive(false);
    }

    public void AbrirPainel()
    {
        int fase = phaseManager.FaseAtual;
        var lesson = PhaseCatalog.Get(fase)?.Lesson;
        exemploAtual = lesson?.ExampleCode;
        learningTitle.text = lesson?.Title ?? "Ajuda da fase";
        if (learningPhase != null) learningPhase.text = $"FASE {fase} / {phaseManager.TotalFases}";
        learningContent.text = lesson == null ? "Ainda não há uma explicação cadastrada para esta fase."
            : $"<b><color=#67429A>O que é?</color></b>\n{lesson.Concept}\n\n" +
              $"<b><color=#67429A>Como usar</color></b>\n{lesson.HowToUse}\n\n" +
              $"<b><color=#67429A>Dica</color></b>\n{lesson.Tip}";
        if (learningExample != null && learningOutput != null)
        {
            learningExample.text = lesson == null ? "" : PythonSyntaxHighlight.FormatCode(lesson.ExampleCode);
            learningOutput.text = lesson?.ExampleOutput ?? "";
        }
        else if (lesson != null)
        {
            learningContent.text += $"\n\n<b>Exemplo</b>\n{PythonSyntaxHighlight.FormatCode(lesson.ExampleCode)}" +
                $"\n\n<b>Saída do exemplo</b>\n{lesson.ExampleOutput}";
        }
        useExampleButton.interactable = !string.IsNullOrEmpty(exemploAtual);
        learningPanel.SetActive(true);
        var scroll = learningContent.GetComponentInParent<ScrollRect>();
        if (scroll != null)
        {
            Canvas.ForceUpdateCanvases();
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1;
        }
        closeButton.Select();
    }

    public void FecharPainel()
    {
        learningPanel.SetActive(false);
        learnButton.Select();
    }

    private void OnDestroy()
    {
        learnButton.onClick.RemoveListener(AbrirPainel);
        closeButton.onClick.RemoveListener(FecharPainel);
        useExampleButton.onClick.RemoveListener(UsarExemplo);
    }

    private void UsarExemplo()
    {
        if (string.IsNullOrEmpty(exemploAtual)) return;
        FecharPainel();
        ideController.PreencherCodigo(exemploAtual);
    }
}
