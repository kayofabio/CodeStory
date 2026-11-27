using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Presentation only: phase rules and Python execution remain in GameManager.
public class StoryPresentation : MonoBehaviour
{
    [SerializeField] private TMP_Text chapter;
    [SerializeField] private TMP_Text progress;
    [SerializeField] private TMP_Text example;
    [SerializeField] private Image storyBackground;
    [SerializeField] private Image illustration;
    [SerializeField] private Sprite nursery;
    [SerializeField] private Sprite childhood;
    [SerializeField] private Sprite picnic;
    [SerializeField] private Color babyColor = new Color(1f, .86f, .77f);
    [SerializeField] private Color childhoodColor = new Color(.79f, .91f, .85f);
    [SerializeField] private Color picnicColor = new Color(.98f, .92f, .74f);

    public void ShowPhase(int phase)
    {
        PhaseDefinition definition = PhaseCatalog.Get(phase);
        if (definition == null) return;

        chapter.text = definition.Chapter;
        progress.text = $"{phase} / {PhaseCatalog.Count}";
        if (example != null) example.text = definition.ObjectiveExample;
        storyBackground.color = phase switch
        {
            1 => babyColor,
            3 => picnicColor,
            _ => childhoodColor,
        };
        Sprite childhoodArtwork = childhood != null ? childhood : nursery;
        illustration.sprite = phase switch
        {
            1 => nursery,
            3 when picnic != null => picnic,
            _ => childhoodArtwork,
        };
    }
}
