using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// A separate scene keeps the existing lesson scene and its initialization intact.
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Texture2D background;
    [SerializeField] private TMP_FontAsset font;
    private GameObject choices, dialog, chapters;
    private Button liaChapter;
    private RectTransform page;
    private Button play, options, credits, close;
    private bool settingsDialog;
    private bool loading;
    private AudioSource menuMusic;
    private AudioSource lockedSound;
    private static readonly Color Ink = new Color32(76, 36, 55, 255);
    private static readonly Color Cream = new Color32(242, 222, 205, 255);

    private void Start()
    {
        Build();
        if (FindAnyObjectByType<AudioListener>() == null)
            gameObject.AddComponent<AudioListener>();
        menuMusic = BackgroundMusic.Play(gameObject, "Music/menu");
    }

    public void Build()
    {
        if (page != null) return;
        var cameraObject = new GameObject("MenuCamera", typeof(Camera));
        cameraObject.transform.SetParent(transform, false);
        var menuCamera = cameraObject.GetComponent<Camera>();
        menuCamera.clearFlags = CameraClearFlags.SolidColor;
        menuCamera.backgroundColor = new Color32(46, 32, 50, 255);
        menuCamera.cullingMask = 0;
        var canvasObject = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var matte = Rect("Matte", canvasObject.transform, Vector2.zero, Vector2.one);
        matte.gameObject.AddComponent<Image>().color = new Color32(46, 32, 50, 255);
        page = Rect("MenuComposition", canvasObject.transform, Vector2.one * .5f, Vector2.one * .5f);
        page.sizeDelta = new Vector2(1600, 900);
        var art = Rect("Background", page, Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>();
        var animatedBackground = Resources.Load<Texture2D>("CodeStoryMenu/background");
        art.texture = animatedBackground != null ? animatedBackground : background;
        art.raycastTarget = false;
        var logo = Resources.Load<Texture2D>("CodeStoryMenu/title");
        if (logo != null && animatedBackground != null)
        {
            var title = Rect("AnimatedTitle", page, Vector2.one * .5f, Vector2.one * .5f);
            title.sizeDelta = new Vector2(570, 570f * logo.height / logo.width);
            title.anchoredPosition = new Vector2(0, 300);
            var titleImage = title.gameObject.AddComponent<RawImage>();
            titleImage.texture = logo; titleImage.raycastTarget = false;
            title.gameObject.AddComponent<MenuTitleFloat>();
        }
        choices = Rect("Choices", page, Vector2.zero, Vector2.one).gameObject;
        play = MakeButton(choices.transform, "Jogar", 0, () => Play());
        options = MakeButton(choices.transform, "Opcoes", 1, ShowOptions);
        credits = MakeButton(choices.transform, "Creditos", 2, ShowCredits);
        MakeButton(choices.transform, "Sair", 3, Quit);
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(transform, false);
        }
        play.Select();
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame || loading) return;
        if (dialog != null) CloseDialog();
        else if (chapters != null && chapters.activeSelf) BackToMenu();
    }

    public void Play()
    {
        if (loading) return;
        if (chapters == null) BuildChapters();
        choices.SetActive(false);
        var title = page.Find("AnimatedTitle");
        if (title != null) title.gameObject.SetActive(false);
        chapters.SetActive(true);
        liaChapter.Select();
    }

    public void BackToMenu()
    {
        if (loading) return;
        if (chapters != null) chapters.SetActive(false);
        choices.SetActive(true);
        var title = page.Find("AnimatedTitle");
        if (title != null) title.gameObject.SetActive(true);
        play.Select();
    }

    private void BuildChapters()
    {
        chapters = Rect("ChapterSelection", page, Vector2.zero, Vector2.one).gameObject;
        lockedSound = chapters.AddComponent<AudioSource>();
        lockedSound.playOnAwake = false;
        lockedSound.loop = false;
        lockedSound.spatialBlend = 0;
        lockedSound.clip = Resources.Load<AudioClip>("Audio/UI/chapter-locked");
        chapters.AddComponent<Image>().color = new Color32(36, 25, 48, 225);
        Text(chapters.transform, "Escolha seu capitulo", new Vector2(0, 340), new Vector2(1200, 80), 64).color = Cream;
        Text(chapters.transform, "Cada vida, uma nova historia", new Vector2(0, 275), new Vector2(1200, 46), 30).color = new Color32(208, 190, 218, 255);
        for (int i = 0; i < 3; i++)
        {
            var card = Rect("Chapter" + (i + 1), chapters.transform, Vector2.one * .5f, Vector2.one * .5f);
            card.sizeDelta = new Vector2(320, 460);
            card.anchoredPosition = new Vector2((i - 1) * 390, -10);
            var face = Frame(card.gameObject, i == 0 ? Cream : new Color32(157, 143, 166, 255));
            Text(card, "CAPITULO 0" + (i + 1), new Vector2(0, 201), new Vector2(296, 42), 30);
            var portrait = Rect("Portrait", card, Vector2.one * .5f, Vector2.one * .5f);
            portrait.sizeDelta = new Vector2(264, 352);
            portrait.anchoredPosition = new Vector2(0, 0);
            if (i == 0)
            {
                var art = portrait.gameObject.AddComponent<RawImage>();
                art.texture = Resources.Load<Texture2D>("CodeStoryMenu/lia-portrait");
                art.raycastTarget = false;
                liaChapter = card.gameObject.AddComponent<Button>();
                liaChapter.targetGraphic = face;
                liaChapter.onClick.AddListener(StartLiaChapter);
                card.gameObject.AddComponent<MenuButtonHover>();
            }
            else
            {
                var lockedButton = card.gameObject.AddComponent<Button>();
                lockedButton.targetGraphic = face;
                lockedButton.transition = Selectable.Transition.None;
                lockedButton.navigation = new Navigation { mode = Navigation.Mode.None };
                lockedButton.onClick.AddListener(PlayLockedSound);
                portrait.gameObject.AddComponent<ChapterStatic>().Initialize();
                var badge = Rect("LockBackdrop", portrait, Vector2.one * .5f, Vector2.one * .5f);
                badge.sizeDelta = new Vector2(116, 116);
                Frame(badge.gameObject, new Color32(232, 216, 196, 255)).raycastTarget = false;
                var icon = Rect("Lock", badge, Vector2.one * .5f, Vector2.one * .5f);
                icon.sizeDelta = new Vector2(72, 84);
                var glyph = icon.gameObject.AddComponent<PixelIcon>();
                glyph.kind = PixelIcon.Kind.Lock;
                glyph.raycastTarget = false;
            }
            Text(card, i == 0 ? "Lia" : "Em breve", new Vector2(0, -202), new Vector2(296, 44), 36);
        }
        var back = Rect("BackToMenu", chapters.transform, Vector2.one * .5f, Vector2.one * .5f);
        back.sizeDelta = new Vector2(280, 68);
        back.anchoredPosition = new Vector2(0, -330);
        var backButton = SetupButton(back, "Voltar", BackToMenu, Cream, 36);
        var navigation = liaChapter.navigation;
        navigation.mode = Navigation.Mode.Explicit;
        navigation.selectOnDown = backButton;
        liaChapter.navigation = navigation;
        navigation = backButton.navigation;
        navigation.mode = Navigation.Mode.Explicit;
        navigation.selectOnUp = liaChapter;
        backButton.navigation = navigation;
    }

    private void PlayLockedSound()
    {
        // A shared source avoids overlapping denial sounds on repeated clicks.
        if (loading || lockedSound == null || lockedSound.clip == null || lockedSound.isPlaying) return;
        lockedSound.Play();
    }

    private void StartLiaChapter()
    {
        if (loading) return;
        loading = true;
        if (lockedSound != null) lockedSound.Stop();
        if (menuMusic != null) menuMusic.Stop();
        foreach (var button in chapters.GetComponentsInChildren<Button>()) button.interactable = false;
        SceneManager.LoadSceneAsync("MVP");
    }

    public void ShowOptions()
    {
        if (dialog != null) RemoveDialog();
        choices.SetActive(false);
        settingsDialog = true;
        dialog = SharedSettingsPanel.Create(page, out close, out var quit);
        close.onClick.AddListener(CloseDialog);
        quit.onClick.AddListener(Quit);
        dialog.SetActive(true);
        close.Select();
    }

    public void ShowCredits()
    {
        OpenDialog("Creditos");
        Text(dialog.transform, "codeStory\nProgramacao e narrativa interativa\n\nDesenvolvimento: equipe CodeStory\nArte: criada com apoio de IA\nFontes: VT323, Press Start 2P e IBM Plex Mono\nLicencas OFL incluidas no projeto.", new Vector2(0, 10), new Vector2(560, 240), 26);
        close = DialogButton("Voltar", -155, CloseDialog);
        close.Select();
    }

    private void OpenDialog(string title)
    {
        if (dialog != null) RemoveDialog();
        settingsDialog = false;
        choices.SetActive(false);
        dialog = Rect("MenuDialog", page, Vector2.one * .5f, Vector2.one * .5f).gameObject;
        var rect = (RectTransform)dialog.transform;
        rect.anchoredPosition = new Vector2(0, -55); rect.sizeDelta = new Vector2(640, 440);
        Frame(dialog, Cream);
        Text(dialog.transform, title, new Vector2(0, 172), new Vector2(560, 60), 46);
    }

    public void CloseDialog()
    {
        bool wasOptions = settingsDialog;
        RemoveDialog(); dialog = null; settingsDialog = false;
        choices.SetActive(true);
        (wasOptions ? options : credits).Select();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void RemoveDialog()
    {
        if (Application.isPlaying) Destroy(dialog);
        else DestroyImmediate(dialog);
    }

    private Button MakeButton(Transform parent, string label, int index, UnityEngine.Events.UnityAction action)
    {
        var rect = Rect(label, parent, Vector2.one * .5f, Vector2.one * .5f);
        rect.sizeDelta = new Vector2(435, 90);
        rect.anchoredPosition = new Vector2(0, 160 - index * 117);
        return SetupButton(rect, label, action, Cream, 48);
    }

    private Button DialogButton(string label, float y, UnityEngine.Events.UnityAction action)
    {
        var rect = Rect(label, dialog.transform, Vector2.one * .5f, Vector2.one * .5f);
        rect.sizeDelta = new Vector2(440, 66); rect.anchoredPosition = new Vector2(0, y);
        return SetupButton(rect, label, action, new Color32(200, 187, 217, 255), 32);
    }

    private Button SetupButton(RectTransform rect, string label, UnityEngine.Events.UnityAction action, Color color, float size)
    {
        var face = Frame(rect.gameObject, color);
        var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = face;
        var colors = button.colors;
        colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color(.8f, .8f, .8f);
        button.colors = colors; button.onClick.AddListener(action);
        rect.gameObject.AddComponent<MenuButtonHover>();
        Text(rect, label, Vector2.zero, rect.sizeDelta - new Vector2(26, 10), size);
        return button;
    }

    private Image Frame(GameObject target, Color color)
    {
        var image = target.AddComponent<Image>(); image.color = color;
        var frame = target.AddComponent<PixelFrame>(); frame.style = PixelFrame.Style.Button;
        frame.ink = Ink; frame.accent = new Color32(207, 162, 104, 255);
        return image;
    }

    private TMP_Text Text(Transform parent, string value, Vector2 position, Vector2 size, float pointSize)
    {
        var rect = Rect("Label", parent, Vector2.one * .5f, Vector2.one * .5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font; text.text = value; text.fontSize = pointSize; text.color = Ink;
        text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false;
        return text;
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false); rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        return rect;
    }
}
