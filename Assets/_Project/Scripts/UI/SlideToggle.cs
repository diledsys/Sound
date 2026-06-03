using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WoodenGUI
{
    public class SlideToggle : MonoBehaviour, IPointerDownHandler
    {
        [Header("View")]
        [SerializeField] private Graphic[] _onView;
        [SerializeField] private Graphic[] _offView;

        [Header("Settings")]
        [SerializeField] private bool _startValue = true;
        [SerializeField] private bool _invertView;

        private bool _isOn;

        public event Action<bool> OnSlideToggle;

        public bool IsOn => _isOn;

        private void Awake()
        {
            SetToggle(_startValue, false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            SetToggle(!_isOn, true);
        }

        public void SetToggle(bool isOn)
        {
            SetToggle(isOn, true);
        }

        private void SetToggle(bool isOn, bool invokeEvent)
        {
            _isOn = isOn;

            UpdateView();

            if (invokeEvent)
                OnSlideToggle?.Invoke(_isOn);
        }

        private void UpdateView()
        {
            bool showOnView = _invertView ? !_isOn : _isOn;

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
}