using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class SlideToggleView : MonoBehaviour
{
    [SerializeField] private Graphic[] _onView;
    [SerializeField] private Graphic[] _offView;
    [SerializeField] private bool _invertView;

    private Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        _toggle.onValueChanged.AddListener(HandleToggleValueChanged);
        UpdateView(_toggle.isOn);
    }

    private void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(HandleToggleValueChanged);
    }

    private void HandleToggleValueChanged(bool isOn)
    {
        UpdateView(isOn);
    }

    private void UpdateView(bool isOn)
    {
        bool showOnView = _invertView ? !isOn : isOn;

        SetGraphicsEnabled(_onView, showOnView);
        SetGraphicsEnabled(_offView, !showOnView);
    }

    private void SetGraphicsEnabled(Graphic[] graphics, bool isEnabled)
    {
        if (graphics == null)
            return;

        foreach (Graphic graphic in graphics)
        {
            if (graphic != null)
                graphic.enabled = isEnabled;
        }
    }
}