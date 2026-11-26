using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LearningPanelController : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject learningPanel;
    [SerializeField] private TMP_Text learningTitle;
    [SerializeField] private TMP_Text learningContent;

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
        PhaseDefinition definition = PhaseCatalog.Get(phaseManager.FaseAtual);
        exemploAtual = definition?.ExampleCode;
        learningTitle.text = definition?.LearningTitle ?? "Ajuda da fase";
        learningContent.text = definition?.LearningContent ?? "Ainda não há uma explicação cadastrada para esta fase.";
        useExampleButton.interactable = !string.IsNullOrEmpty(exemploAtual);
        learningPanel.SetActive(true);
    }

    public void FecharPainel()
    {
        learningPanel.SetActive(false);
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
