using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MainMenuValidation
{
    [InitializeOnLoadMethod]
    static void Register()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists("Temp/menu-preview.request") || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/menu-preview.request");
            try { Validate(); File.WriteAllText("Temp/menu-validation.txt", "PASS: menu scene loaded; four interactive buttons; options and credits built; previews at 1600x900 and 1024x768. Play transition and quit require Play validation."); }
            catch (Exception e) { File.WriteAllText("Temp/menu-validation.txt", e.ToString()); Debug.LogException(e); }
        };
    }

    [MenuItem("CodeStory/Validar menu e gerar previas")]
    public static void Validate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Saia do Play antes de validar.");
        var previous = SceneManager.GetActiveScene();
        var preview = EditorSceneManager.NewPreviewScene();
        GameObject root = null;
        try
        {
            // Load a copy into an isolated preview scene, without touching any user's open scene.
            var source = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Menu.unity");
            try
            {
                root = UnityEngine.Object.Instantiate(source.GetRootGameObjects()[0]);
                SceneManager.MoveGameObjectToScene(root, preview);
            }
            finally { EditorSceneManager.ClosePreviewScene(source); }
            var menu = root.GetComponent<MainMenuController>();
            menu.Build();
            if(root.GetComponentsInChildren<Button>().Length != 4)throw new Exception("Expected four menu buttons");
            Render(root, preview, "menu");
            menu.ShowOptions();
            Render(root, preview, "menu-options");
            menu.CloseDialog();
            menu.ShowCredits();
            Render(root, preview, "menu-credits");
            menu.CloseDialog();
            menu.Play();
            var chapterRoot = root.GetComponentInChildren<Canvas>().transform.Find("MenuComposition/ChapterSelection");
            if (chapterRoot == null || !chapterRoot.gameObject.activeSelf) throw new Exception("Chapter selection did not open");
            if (chapterRoot.GetComponentsInChildren<Button>().Length != 4) throw new Exception("Expected Lia, two locked feedback buttons, and Back");
            var lockedAudio = chapterRoot.GetComponent<AudioSource>();
            if (lockedAudio == null || lockedAudio.clip == null || lockedAudio.playOnAwake || lockedAudio.loop)
                throw new Exception("Missing or incorrectly configured locked chapter sound");
            if (chapterRoot.GetComponentsInChildren<ChapterStatic>().Length != 2) throw new Exception("Expected two locked static portraits");
            var portrait = chapterRoot.Find("Chapter1/Portrait").GetComponent<RawImage>();
            if (portrait.texture == null) throw new Exception("Missing Lia portrait");
            Render(root, preview, "menu-chapters");
            menu.BackToMenu();
            if (root.GetComponentsInChildren<Button>().Length != 4) throw new Exception("Back did not restore the menu");
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); SceneManager.SetActiveScene(previous); }
    }

    static void Render(GameObject root, Scene scene, string prefix)
    {
        Directory.CreateDirectory("Temp/MenuPreviews");
        var canvas = root.GetComponentInChildren<Canvas>();
        var scaler = canvas.GetComponent<CanvasScaler>();
        var go = new GameObject("PreviewCamera", typeof(Camera)); SceneManager.MoveGameObjectToScene(go, scene);
        var camera = go.GetComponent<Camera>(); camera.scene = scene;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
        camera.orthographic = true; camera.nearClipPlane = .1f; camera.farClipPlane = 100;
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 10;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        try
        {
            foreach(var size in new[]{new Vector2Int(1600,900),new Vector2Int(1024,768)})
            {
                var rt = new RenderTexture(size.x,size.y,24);
                var image = new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
                var old = RenderTexture.active;
                try
                {
                    camera.targetTexture = rt;
                    scaler.scaleFactor = Mathf.Min(size.x/1600f,size.y/900f);
                    Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = rt;
                    image.ReadPixels(new Rect(0,0,size.x,size.y),0,0); image.Apply();
                    File.WriteAllBytes($"Temp/MenuPreviews/{prefix}-{size.x}x{size.y}.png",image.EncodeToPNG());
                }
                finally { RenderTexture.active=old; camera.targetTexture=null; UnityEngine.Object.DestroyImmediate(image); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); }
            }
        }
        finally { canvas.worldCamera=null; UnityEngine.Object.DestroyImmediate(go); }
    }
}
