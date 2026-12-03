using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button button;
    private Vector3 restingScale;
    private bool hovered;
    private float scale = 1f;
    private AudioSource hoverSound;

    private void Awake()
    {
        button = GetComponent<Button>();
        restingScale = transform.localScale;
        hoverSound = gameObject.AddComponent<AudioSource>();
        hoverSound.playOnAwake = false;
        hoverSound.loop = false;
        hoverSound.spatialBlend = 0f;
        hoverSound.dopplerLevel = 0f;
        hoverSound.clip = Resources.Load<AudioClip>("Audio/UI/button-hover");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!hovered && button.IsInteractable() && hoverSound.clip != null)
            hoverSound.Play();
        hovered = true;
    }
    public void OnPointerExit(PointerEventData eventData) { hovered = false; }

    private void Update()
    {
        float target = hovered && button.IsInteractable() ? 1.04f : 1f;
        scale = Mathf.MoveTowards(scale, target, Time.unscaledDeltaTime * .3f);
        transform.localScale = restingScale * scale;
    }

    private void OnDisable()
    {
        hovered = false; scale = 1f;
        transform.localScale = restingScale;
    }
}
