using System;
using UnityEngine;
using UnityEngine.UI;

// One prefab, extracted from the existing game settings, is used by both screens.
public static class SharedSettingsPanel
{
    public static GameObject Create(Transform parent, out Button close, out Button quit)
    {
        var prefab = Resources.Load<GameObject>("UI/SettingsPanel");
        if (prefab == null) throw new InvalidOperationException("UI/SettingsPanel nao encontrado.");
        var panel = UnityEngine.Object.Instantiate(prefab, parent, false);
        panel.name = "SettingsOverlay";
        SettingsVolumeControl.Create(panel.transform.Find("SettingsPanel"));
        close = null; quit = null;
        foreach (var button in panel.GetComponentsInChildren<Button>(true))
        {
            if (button.GetComponent<MenuButtonHover>() == null)
                button.gameObject.AddComponent<MenuButtonHover>();
            if (button.name == "CloseSettingsButton") close = button;
            if (button.name == "QuitGameButton") quit = button;
        }
        if (close == null || quit == null) throw new InvalidOperationException("Botoes de configuracoes ausentes.");
        return panel;
    }
}
