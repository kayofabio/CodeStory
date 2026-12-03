using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        var previous = settingsPanel;
        int sibling = previous.transform.GetSiblingIndex();
        settingsPanel = SharedSettingsPanel.Create(previous.transform.parent, out closeButton, out quitButton);
        settingsPanel.transform.SetSiblingIndex(sibling);
        previous.SetActive(false);
        Destroy(previous);
    }

    private void OnEnable()
    {
        settingsButton.onClick.AddListener(AbrirPainel);
        closeButton.onClick.AddListener(FecharPainel);
        quitButton.onClick.AddListener(SairDoJogo);
        gameManager.ExecutionStateChanged += AtualizarBotaoSair;
    }

    private void OnDisable()
    {
        settingsButton.onClick.RemoveListener(AbrirPainel);
        closeButton.onClick.RemoveListener(FecharPainel);
        quitButton.onClick.RemoveListener(SairDoJogo);
        gameManager.ExecutionStateChanged -= AtualizarBotaoSair;
    }

    private void AbrirPainel()
    {
        settingsPanel.SetActive(true);
        closeButton.Select();
    }

    private void FecharPainel()
    {
        settingsPanel.SetActive(false);
        settingsButton.Select();
    }

    private void AtualizarBotaoSair(bool executando)
    {
        quitButton.interactable = !executando;
    }

    private void SairDoJogo()
    {
        if (!settingsPanel.activeInHierarchy || !quitButton.IsInteractable()) return;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
