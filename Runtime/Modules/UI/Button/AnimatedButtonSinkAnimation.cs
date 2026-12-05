using DG.Tweening;
using UnityEngine;

namespace ENP.UnityExtensions.Runtime
{
    /// <summary>
    /// Sinks the face and content of an <see cref="AnimatedButton"/> at once on press and lets them rise
    /// softly on release. Set the button's Pressed Scale to 1 so the scale animation does not stack on top.
    /// </summary>
    [AddComponentMenu("UI/Animated Button Sink Animation")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AnimatedButton))]
    public sealed class AnimatedButtonSinkAnimation : MonoBehaviour
    {
        private const float PRESSED = 1f;
        private const float RESTING = 0f;

        [SerializeField] private ButtonDepthEffect _depthEffect;
        [SerializeField, Min(0f)] private float _releaseDuration = 0.1f;

        [Tooltip("Moved together with the face. Empty means all direct children.")]
        [SerializeField] private RectTransform[] _content;

        private AnimatedButton _button;
        private RectTransform[] _movedContent;
        private Vector2[] _restPositions;
        private Tween _releaseTween;
        private float _press;

        private void Awake()
        {
            _button = GetComponent<AnimatedButton>();
            UnityEngine.Debug.Assert(_depthEffect != null, "AnimatedButtonSinkAnimation requires a ButtonDepthEffect.");
        }

        private void OnEnable()
        {
            _button.Pressed += HandlePressed;
            _button.Released += HandleReleased;
        }

        private void OnDisable()
        {
            _button.Pressed -= HandlePressed;
            _button.Released -= HandleReleased;
            KillTween();

            if (_movedContent != null)
            {
                ApplyPress(RESTING);
            }
        }

        private void Reset()
        {
            _depthEffect = GetComponentInChildren<ButtonDepthEffect>();
        }

        private void HandlePressed()
        {
            CaptureContent();
            KillTween();
            ApplyPress(PRESSED);
        }

        private void HandleReleased()
        {
            CaptureContent();
            KillTween();
            _releaseTween = DOTween.To(() => _press, ApplyPress, RESTING, _releaseDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        // Captured on the first press rather than in Awake: layout has settled by then.
        private void CaptureContent()
        {
            if (_movedContent != null)
            {
                return;
            }

            _movedContent = _content != null && _content.Length > 0 ? _content : CollectChildren();
            _restPositions = new Vector2[_movedContent.Length];

            for (int i = 0; i < _movedContent.Length; i++)
            {
                _restPositions[i] = _movedContent[i].anchoredPosition;
            }
        }

        private RectTransform[] CollectChildren()
        {
            var children = new RectTransform[transform.childCount];

            for (int i = 0; i < children.Length; i++)
            {
                children[i] = (RectTransform)transform.GetChild(i);
            }

            return children;
        }

        private void ApplyPress(float press)
        {
            _press = press;
            _depthEffect.Press = press;
            Vector2 sink = Vector2.down * (_depthEffect.Depth * press);

            for (int i = 0; i < _movedContent.Length; i++)
            {
                _movedContent[i].anchoredPosition = _restPositions[i] + sink;
            }
        }

        private void KillTween()
        {
            _releaseTween?.Kill();
            _releaseTween = null;
        }
    }
}
