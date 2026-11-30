using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class StoryLayoutValidation
{
    [MenuItem("CodeStory/Validar layout e gerar prévias")]
    public static void RenderPreviews() { RenderPreviewSet("layout"); }

    public static void RenderPreviewSet(string prefix)
    {
        var canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
        var scaler = canvas.GetComponent<CanvasScaler>();
        var mode = canvas.renderMode; var previousCamera = canvas.worldCamera; var distance = canvas.planeDistance;
        var scaleMode = scaler.uiScaleMode; var factor = scaler.scaleFactor;
        var cameraObject = new GameObject("LayoutValidationCamera", typeof(Camera));
        var camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.white;
        camera.cullingMask = 1 << 5; camera.orthographic = true; camera.nearClipPlane = .1f; camera.farClipPlane = 100;
        Directory.CreateDirectory("Temp/CodeStoryValidation");
        try
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 10;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            foreach (var size in new[] { new Vector2Int(1600, 900), new Vector2Int(1280, 720), new Vector2Int(1024, 768) })
            {
                var rt = new RenderTexture(size.x, size.y, 24); var previousRT = RenderTexture.active;
                var texture = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
                try
                {
                    camera.targetTexture = rt;
                    scaler.scaleFactor = Mathf.Min(size.x / 1600f, size.y / 900f);
                    Canvas.ForceUpdateCanvases();
                    foreach (var text in canvas.GetComponentsInChildren<TMP_Text>()) text.ForceMeshUpdate();
                    Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = rt;
                    texture.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0); texture.Apply();
                    File.WriteAllBytes("Temp/CodeStoryValidation/" + prefix + "-" + size.x + "x" + size.y + ".png", texture.EncodeToPNG());
                }
                finally { camera.targetTexture = null; RenderTexture.active = previousRT; UnityEngine.Object.DestroyImmediate(texture); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); }
            }
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = previousCamera; canvas.planeDistance = distance;
            scaler.uiScaleMode = scaleMode; scaler.scaleFactor = factor;
            UnityEngine.Object.DestroyImmediate(cameraObject); Canvas.ForceUpdateCanvases();
        }
    }

    [MenuItem("CodeStory/Testar Python e progressão (Play)")]
    public static void RunSmokeTest()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty || SceneManager.GetActiveScene().path != "Assets/Scenes/MVP.unity")
            throw new InvalidOperationException("Abra e salve MVP, fora do Play, antes de testar.");
        SessionState.SetBool("CodeStory.SmokeTest", true);
        EditorApplication.playModeStateChanged -= OnPlayMode;
        EditorApplication.playModeStateChanged += OnPlayMode;
        EditorApplication.isPlaying = true;
    }
    [InitializeOnLoadMethod]
    static void Register()
    {
        EditorApplication.playModeStateChanged -= OnPlayMode; EditorApplication.playModeStateChanged += OnPlayMode;
        EditorApplication.delayCall += () =>
        {
            const string request="Temp/CodeStory-preview.request";
            if(!File.Exists(request))return;
            File.Delete(request);
            try
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().path!="Assets/Scenes/MVP.unity")
                    throw new InvalidOperationException("Abra MVP fora do Play para gerar as previas.");
                RenderPreviews();File.WriteAllText("Temp/CodeStory-preview.result","OK: previews rendered without rebuilding scene");
            }
            catch(Exception e){File.WriteAllText("Temp/CodeStory-preview.result",e.ToString());}
        };
    }
    static async void OnPlayMode(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CodeStory.SmokeTest", false)) return;
        SessionState.SetBool("CodeStory.SmokeTest", false);
        string report;
        try
        {
            await Task.Delay(700);
            var manager = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            var phase = UnityEngine.Object.FindAnyObjectByType<PhaseManager>();
            var all = UnityEngine.Object.FindAnyObjectByType<Canvas>().GetComponentsInChildren<Transform>(true);
            var input = all.Single(t => t.name == "CodeInput").GetComponent<TMP_InputField>();
            var execute = all.Single(t => t.name == "ExecuteButton").GetComponent<Button>();
            var next = all.Single(t => t.name == "NextPhaseButton").GetComponent<Button>();
            var previous = all.Single(t => t.name == "PreviousPhaseButton").GetComponent<Button>();
            var hint = all.Single(t => t.name == "HintButton").GetComponent<Button>();
            var log = all.Single(t => t.name == "LogText").GetComponent<TMP_Text>();
            var ending = all.Single(t => t.name == "EndingPanel").gameObject;
            var endingTitle = all.Single(t => t.name == "EndingTitle").GetComponent<TMP_Text>();
            var backToStory = all.Single(t => t.name == "BackToStory").GetComponent<Button>();
            if (phase.FaseAtual != 1 || phase.TotalFases < 2 || !phase.TemProximaFase)
                throw new Exception("Unexpected playable phases at startup");
            previous.onClick.Invoke();
            if (!previous.isActiveAndEnabled || previous.interactable || phase.FaseAtual != 1)
                throw new Exception("The previous button must be visible and disabled in the first phase");
            var bubble=all.Single(t=>t.name=="BabySpeechBubble").gameObject;
            var bubbleText=all.Single(t=>t.name=="BabySpeechText").GetComponent<TMP_Text>();
            var narrator=all.Single(t=>t.name=="SpeechText").GetComponent<TMP_Text>();
            if(input.text.Contains("print("))throw new Exception("Starter code already contains the answer");
            if(bubble.activeSelf)throw new Exception("Bubble visible before first output");
            var learning = all.Single(t => t.name == "LearningOverlay").gameObject;
            var learn = all.Single(t => t.name == "LearnButton").GetComponent<Button>();
            var settings = all.Single(t => t.name == "SettingsButton").GetComponent<Button>();
            var settingsOverlay = all.Single(t => t.name == "SettingsOverlay").gameObject;
            var closeSettings = all.Single(t => t.name == "CloseSettingsButton").GetComponent<Button>();
            var quitGame = all.Single(t => t.name == "QuitGameButton").GetComponent<Button>();
            void CheckSharedButtons()
            {
                if (!learn.isActiveAndEnabled || !learn.IsInteractable() || !settings.isActiveAndEnabled
                    || !settings.IsInteractable() || settingsOverlay.activeSelf)
                    throw new Exception($"Shared buttons are unavailable in phase {phase.FaseAtual}");

                string code = input.text;
                settings.onClick.Invoke();
                if (!settingsOverlay.activeSelf || !quitGame.IsInteractable())
                    throw new Exception($"Settings did not open in phase {phase.FaseAtual}");
                closeSettings.onClick.Invoke();
                if (settingsOverlay.activeSelf || input.text != code)
                    throw new Exception("Closing settings changed the editor or left the panel open");
            }

            CheckSharedButtons();
            var closeLearning = all.Single(t => t.name == "CloseLearningButton").GetComponent<Button>();
            var useExample = all.Single(t => t.name == "UseExampleButton").GetComponent<Button>();
            var learningTitle = all.Single(t => t.name == "LearningTitle").GetComponent<TMP_Text>();
            var learningPhase = all.Single(t => t.name == "LearningPhase").GetComponent<TMP_Text>();
            var learningContent = all.Single(t => t.name == "LearningContent").GetComponent<TMP_Text>();
            var learningExampleText = all.Single(t => t.name == "LearningExample").GetComponent<TMP_Text>();
            var learningOutput = all.Single(t => t.name == "LearningOutput").GetComponent<TMP_Text>();
            void CheckLesson(string title, string result)
            {
                if (!learning.activeSelf || learningTitle.text != title
                    || learningPhase.text != $"FASE {phase.FaseAtual} / {phase.TotalFases}"
                    || !learningContent.text.Contains("Como usar")
                    || !learningExampleText.text.Contains("print") || learningOutput.text != result)
                    throw new Exception($"The lesson did not update for phase {phase.FaseAtual}");
            }

            if (learning.activeSelf) throw new Exception("Learning panel visible on startup");
            string starter = input.text;
            learn.onClick.Invoke();
            CheckLesson("Aprendendo o print()", "Olá!");
            closeLearning.onClick.Invoke();
            if (learning.activeSelf || input.text != starter)
                throw new Exception("Closing the learning panel affected the editor");
            learn.onClick.Invoke();
            useExample.onClick.Invoke();
            if (learning.activeSelf || input.text != "print(\"Olá!\")")
                throw new Exception("Phase 1 example did not reach the editor");
            input.text=string.Join("\n",Enumerable.Range(1,30).Select(i=>"# linha "+i));
            input.GetComponent<CodeLineNumbers>().Refresh();
            if(!all.Single(t=>t.name=="LineNumbers").GetComponent<TMP_Text>().text.Contains("30"))throw new Exception("Line number gutter did not follow 30 lines");
            async Task Run(string code)
            {
                var done = new TaskCompletionSource<bool>();
                void Changed(bool busy) { if (!busy) done.TrySetResult(true); }
                manager.ExecutionStateChanged += Changed;
                try
                {
                    int startingPhase = phase.FaseAtual;
                    input.text = code; execute.onClick.Invoke();
                    if (execute.interactable) throw new Exception("Execute button did not lock");
                    if (quitGame.interactable) throw new Exception("Quit did not lock during Python execution");
                    previous.onClick.Invoke();
                    if (previous.interactable || phase.FaseAtual != startingPhase)
                        throw new Exception("The previous button allowed navigation during Python execution");
                    if (await Task.WhenAny(done.Task, Task.Delay(15000)) != done.Task) throw new TimeoutException("Python did not complete");
                    if (!execute.interactable) throw new Exception("Execute button did not unlock");
                    if (!quitGame.interactable) throw new Exception("Quit did not unlock after Python execution");
                    if (previous.interactable != phase.TemFaseAnterior)
                        throw new Exception("The previous button did not refresh after Python execution");
                }
                finally { manager.ExecutionStateChanged -= Changed; }
            }
            await Run("# apenas um comentario");
            if(bubble.activeSelf || next.gameObject.activeSelf)throw new Exception("Empty output celebrated or advanced phase");
            await Run("print(\"nao deve aparecer\")\nquantidade = 3");
            if(!log.text.Contains("ainda nao aprendeu") || !narrator.text.Contains("ainda nao aprendeu") || bubble.activeSelf || next.gameObject.activeSelf)
                throw new Exception("Phase 1 allowed another command or showed output before validation");
            await Run("print(\"Olá, mundo!\")");
            if(!bubble.activeSelf || bubbleText.text!="Olá, mundo!" || narrator.text!="Lia disse suas primeiras palavras!")throw new Exception("Baby speech/narration separation failed");
            await Task.Delay(200); // Allow the button color transition to finish before the visual check.
            RenderPreviewSet("first-words");
            if (!log.text.Contains("Olá, mundo!") || !next.gameObject.activeSelf) throw new Exception("Phase 1 output/progression failed");
            string savedCode=input.text;
            hint.onClick.Invoke();
            if(!log.text.Contains("DICA") || input.text!=savedCode)throw new Exception("Hint changed code or did not show");
            await Run("print(\"<b>texto</b>\")");
            if (!log.text.Contains("<b>texto</b>")) throw new Exception("Literal Python markup was changed");
            await Run("print("); if (!log.text.Contains("sintaxe")) throw new Exception("Syntax error feedback failed");
            if(bubble.activeSelf)throw new Exception("Stale bubble after syntax error");
            if (!next.gameObject.activeSelf || !next.interactable)
                throw new Exception("A syntax error removed the phase 1 unlock");
            next.onClick.Invoke();
            if(bubble.activeSelf)throw new Exception("Baby bubble leaked into phase 2");
            if (phase.FaseAtual != 2 || next.gameObject.activeSelf)
                throw new Exception("Phase transition did not reach phase 2 or left Next unlocked");
            if (!previous.IsInteractable())
                throw new Exception("The previous button is unavailable in phase 2");
            CheckSharedButtons();
            if (input.text.Length != 0) throw new Exception("Editor did not clear after advancing");
            input.text = "# rascunho da fase 2";
            previous.onClick.Invoke();
            if (phase.FaseAtual != 1 || previous.interactable || !next.gameObject.activeSelf || input.text.Length != 0)
                throw new Exception("Returning to phase 1 did not preserve access to phase 2 and reset the editor");
            next.onClick.Invoke();
            if (phase.FaseAtual != 2 || !previous.IsInteractable() || next.gameObject.activeSelf)
                throw new Exception("Revisiting phase 2 skipped its challenge or did not refresh navigation");
            if(all.Single(t=>t.name=="StoryIllustration").GetComponent<Image>().sprite.name!="childhood-apples-approved")
                throw new Exception("Phase 2 artwork not assigned");
            await Run("print(\"Ola!\")");
            if (!bubble.activeSelf || bubbleText.text != "Ola!" || !log.text.Contains("variavel inteira quantidade")
                || ending.activeSelf || next.gameObject.activeSelf)
                throw new Exception("Phase 2 output without quantity did not preserve feedback/bubble");
            await Run("print(");
            if(bubble.activeSelf)throw new Exception("Phase 2 stale bubble on error");
            await Run("quantidade = -1\nprint(quantidade)");
            if (!ending.activeSelf || endingTitle.text != "Quantidade invalida" || next.gameObject.activeSelf)
                throw new Exception("Negative quantity did not show the invalid outcome");
            await Run("quantidade = 3");
            if (bubble.activeSelf || ending.activeSelf || next.gameObject.activeSelf)
                throw new Exception("A retry without output completed phase 2 or kept the prior ending");
            await Run("quantidade = 0\nprint(\"Guardamos para depois.\")");
            if (!ending.activeSelf || endingTitle.text != "Macas para depois" || next.gameObject.activeSelf != phase.TemProximaFase
                || !bubble.activeSelf || bubbleText.text != "Guardamos para depois.")
                throw new Exception("Zero quantity with nonnumeric output did not complete phase 2");
            backToStory.onClick.Invoke();
            learn.onClick.Invoke();
            CheckLesson("Aprendendo números inteiros", "3");
            useExample.onClick.Invoke();
            if (learning.activeSelf || input.text != "quantidade = 3\nprint(quantidade)")
                throw new Exception("Phase 2 example did not reach the editor");
            await Run(input.text);
            if(!bubble.activeSelf || bubbleText.text!="3")throw new Exception("Phase 2 printed quantity missing from bubble");
            if (!ending.activeSelf || next.gameObject.activeSelf != phase.TemProximaFase)
                throw new Exception("Completing phase 2 did not show its ending or handled Next incorrectly");
            backToStory.onClick.Invoke();
            if (ending.activeSelf) throw new Exception("Dismiss ending failed");
            await Task.Delay(200);
            RenderPreviewSet("phase-two");
            if (!next.gameObject.activeSelf || !next.interactable)
                throw new Exception("Phase 2 completion did not unlock phase 3");
            next.onClick.Invoke();
            if (phase.FaseAtual != 3 || phase.TemProximaFase || next.gameObject.activeSelf
                || input.text.Length != 0 || bubble.activeSelf || ending.activeSelf)
                throw new Exception("Phase 3 did not start with a fresh editor and story");
            CheckSharedButtons();

            var chapter = all.Single(t => t.name == "Chapter").GetComponent<TMP_Text>();
            var progress = all.Single(t => t.name == "Progress").GetComponent<TMP_Text>();
            var objective = all.Single(t => t.name == "ObjectiveText").GetComponent<TMP_Text>();
            if (!chapter.text.Contains("CALCULAR") || progress.text != "3 / 3"
                || objective.text.IndexOf("piquenique", StringComparison.OrdinalIgnoreCase) < 0)
                throw new Exception("Phase 3 chapter, progress or objective did not update");
            if (all.Single(t => t.name == "StoryIllustration").GetComponent<Image>().sprite.name != "picnic-apples")
                throw new Exception("Phase 3 picnic artwork not assigned");
            hint.onClick.Invoke();
            if (!log.text.Contains("DICA") || !log.text.Contains("grupos") || input.text.Length != 0)
                throw new Exception("Phase 3 hint did not explain the challenge or changed the editor");

            const string learningExample = "soma = 9 + 6\ndiferenca = soma - 3\n"
                + "divisao = diferenca / 4\nproduto = divisao * 4\nprint(soma, diferenca, divisao, produto)";
            learn.onClick.Invoke();
            CheckLesson("Aprendendo a calcular", "15 12 3.0 12.0");
            useExample.onClick.Invoke();
            if (learning.activeSelf || input.text != learningExample)
                throw new Exception("Phase 3 arithmetic example did not reach the editor");

            const string calculations = "juntas = 8 + 4\nrestantes = juntas - 2\ngrupos = 2\n"
                + "por_grupo = restantes / grupos\nreunidas = por_grupo * grupos";
            const string showResults = "\nprint(juntas, restantes, por_grupo, reunidas)";
            await Run(calculations);
            if (ending.activeSelf || bubble.activeSelf || next.gameObject.activeSelf)
                throw new Exception("Phase 3 completed without stdout");
            await Run("juntas = 12\nrestantes = 10\ngrupos = 2\npor_grupo = 5\nreunidas = 10" + showResults);
            if (ending.activeSelf || next.gameObject.activeSelf
                || log.text.IndexOf("operador", StringComparison.OrdinalIgnoreCase) < 0)
                throw new Exception("Phase 3 accepted hard-coded results or gave no operator guidance");
            await Run(calculations + "\nprint(juntas)");
            if (ending.activeSelf || next.gameObject.activeSelf
                || log.text.IndexOf("print", StringComparison.OrdinalIgnoreCase) < 0)
                throw new Exception("Phase 3 accepted incomplete stdout or gave no print guidance");
            await Run("print(10 / 0)");
            if (ending.activeSelf || bubble.activeSelf || next.gameObject.activeSelf
                || !log.text.Contains("dividir um numero por zero"))
                throw new Exception("Division by zero did not give friendly feedback");

            await Run(calculations + showResults);
            if (!ending.activeSelf || endingTitle.text != "Piquenique pronto!" || next.gameObject.activeSelf
                || !bubble.activeSelf || bubbleText.text != "12 10 5.0 10.0")
                throw new Exception("Phase 3 did not complete with the two-group ending");
            backToStory.onClick.Invoke();
            await Run(calculations.Replace("grupos = 2", "grupos = 5")
                + "\nprint(\"Juntas:\", juntas)\nprint(\"Restantes:\", restantes)"
                + "\nprint(\"Por grupo:\", por_grupo)\nprint(\"Reunidas:\", reunidas)");
            if (!ending.activeSelf || endingTitle.text != "Maçãs para cinco grupos" || next.gameObject.activeSelf)
                throw new Exception("Phase 3 did not complete with the five-group ending and labeled output");
            backToStory.onClick.Invoke();
            if (ending.activeSelf) throw new Exception("Dismiss phase 3 ending failed");
            previous.onClick.Invoke();
            if (phase.FaseAtual != 2 || progress.text != "2 / 3" || !next.gameObject.activeSelf
                || !previous.IsInteractable() || bubble.activeSelf || input.text.Length != 0)
                throw new Exception("Returning from phase 3 did not restore phase 2 and its unlocked next phase");
            next.onClick.Invoke();
            if (phase.FaseAtual != 3 || progress.text != "3 / 3" || next.gameObject.activeSelf)
                throw new Exception("The already unlocked phase 3 could not be revisited");
            all.Single(t=>t.name=="ClearButton").GetComponent<Button>().onClick.Invoke();
            if(input.text.Length!=0)throw new Exception("Clear did not clear the code");
            report = "PASS: phase 1 print-only restriction; starter without print; no bubble on empty output/errors in either phase; separate narration and speech; phase 2 approved artwork and print bubble (with/without quantity); 30-line gutter; clear and hint; live Python UTF-8; execute lock/unlock; bidirectional phase navigation and editor reset; learning panel and examples for all three phases; phase 2 output and integer validation; phase 3 arithmetic, output validation and two picnic endings; ending dismissal.";
        }
        catch (Exception e) { report = "FAIL: " + e; }
        Directory.CreateDirectory("Temp/CodeStoryValidation");
        File.WriteAllText("Temp/CodeStoryValidation/play-tests.txt", report);
        Debug.Log(report); EditorApplication.isPlaying = false;
    }
}
