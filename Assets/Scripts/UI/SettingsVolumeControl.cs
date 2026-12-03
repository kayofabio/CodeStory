using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsVolumeControl : MonoBehaviour
{
    private Slider slider;
    private TMP_Text percentage;
    private PixelIcon icon;
    private bool changed;

    public static void Create(Transform panel)
    {
        if (panel.Find("MusicVolume") != null) return;
        var panelRect = (RectTransform)panel;
        panelRect.offsetMin = new Vector2(panelRect.offsetMin.x, -200);
        panelRect.offsetMax = new Vector2(panelRect.offsetMax.x, 200);
        var sample = panel.Find("SettingsLanguage/LanguageLabel").GetComponent<TMP_Text>();
        Label(panel, "Volume da musica", sample, 24, -225, -24, -195);
        var iconRect = Rect("VolumeIcon", panel, 26, -281, 66, -241, false);
        var icon = iconRect.gameObject.AddComponent<PixelIcon>();
        icon.kind = PixelIcon.Kind.Volume; icon.raycastTarget = false;
        var sliderRect = Rect("MusicVolume", panel, 86, -283, -100, -239);
        var slider = sliderRect.gameObject.AddComponent<Slider>();
        slider.minValue = 0; slider.maxValue = 1; slider.wholeNumbers = false;
        // A transparent hit area makes the whole row easy to click and drag.
        sliderRect.gameObject.AddComponent<Image>().color = Color.clear;
        var rail = Stretch("Track", sliderRect, 0, 16, 0, -16);
        rail.gameObject.AddComponent<Image>().color = new Color32(182, 167, 210, 255);
        var fillArea = Stretch("FillArea", sliderRect, 10, 17, -10, -17);
        var fill = Stretch("Fill", fillArea, 0, 0, 0, 0);
        fill.gameObject.AddComponent<Image>().color = new Color32(116, 95, 165, 255);
        var handleArea = Stretch("HandleArea", sliderRect, 11, 0, -11, 0);
        var handle = Stretch("Handle", handleArea, 0, 8, 0, -8);
        handle.anchorMin = handle.anchorMax = Vector2.one * .5f;
        handle.anchoredPosition = Vector2.zero;
        handle.sizeDelta = new Vector2(22, 28);
        var handleImage = handle.gameObject.AddComponent<Image>();
        handleImage.color = new Color32(255, 246, 202, 255);
        var border = handle.gameObject.AddComponent<PixelFrame>();
        border.style = PixelFrame.Style.Button;
        border.accent = new Color32(139, 119, 184, 255);
        slider.fillRect = fill; slider.handleRect = handle; slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        var percentage = Label(panel, "50%", sample, -88, -281, -22, -241, false);
        percentage.rectTransform.anchorMin = percentage.rectTransform.anchorMax = new Vector2(1, 1);
        percentage.alignment = TextAlignmentOptions.MidlineRight;
        var control = sliderRect.gameObject.AddComponent<SettingsVolumeControl>();
        control.slider = slider; control.percentage = percentage; control.icon = icon;
        slider.SetValueWithoutNotify(BackgroundMusic.Volume);
        control.Refresh(BackgroundMusic.Volume);
        slider.onValueChanged.AddListener(control.Change);
        var close = panel.Find("CloseSettingsButton").GetComponent<Button>();
        var quit = panel.Find("QuitGameButton").GetComponent<Button>();
        var nav = close.navigation; nav.selectOnUp = slider; close.navigation = nav;
        nav = quit.navigation; nav.selectOnUp = slider; quit.navigation = nav;
        slider.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = close };
    }

    private void OnEnable()
    {
        if (slider == null) return;
        slider.SetValueWithoutNotify(BackgroundMusic.Volume);
        Refresh(BackgroundMusic.Volume);
    }
    private void Change(float value)
    {
        BackgroundMusic.SetVolume(value); changed = true; Refresh(value);
    }
    private void Refresh(float value)
    {
        percentage.text = Mathf.RoundToInt(value * 100) + "%";
        icon.kind = value <= 0 ? PixelIcon.Kind.Muted : PixelIcon.Kind.Volume;
        icon.SetVerticesDirty();
    }
    private void Save()
    {
        if (!changed) return;
        BackgroundMusic.SaveVolume(); changed = false;
    }
    private void OnDisable() { Save(); }
    private void OnApplicationQuit() { Save(); }
    private void OnApplicationPause(bool paused) { if (paused) Save(); }

    private static RectTransform Rect(string name, Transform parent, float left, float bottom, float right, float top, bool stretch = true)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(stretch ? 1 : 0, 1);
        rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(right, top);
        return rect;
    }
    private static RectTransform Stretch(string name, Transform parent, float left, float bottom, float right, float top)
    {
        var rect = Rect(name, parent, left, bottom, right, top);
        rect.anchorMin = Vector2.zero;
        rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(right, top);
        return rect;
    }
    private static TMP_Text Label(Transform parent, string value, TMP_Text sample, float left, float bottom, float right, float top, bool stretch = true)
    {
        var text = Rect("VolumeLabel", parent, left, bottom, right, top, stretch).gameObject.AddComponent<TextMeshProUGUI>();
        text.font = sample.font; text.fontSize = 23; text.color = sample.color;
        text.text = value; text.alignment = TextAlignmentOptions.MidlineLeft; text.raycastTarget = false;
        return text;
    }
}
