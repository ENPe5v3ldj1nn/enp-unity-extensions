using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ENP.UnityExtensions.Runtime
{
    /// <summary>
    /// Draws the graphic twice: a darker base that stays put and a face that sinks onto it.
    /// Use a sprite without a baked bottom lip, otherwise the lip is drawn twice.
    /// </summary>
    [AddComponentMenu("UI/Effects/Button Depth")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Graphic))]
    public sealed class ButtonDepthEffect : BaseMeshEffect
    {
        private const float HALF = 0.5f;

        [SerializeField, Min(0f)] private float _depth = 14f;
        [SerializeField, Range(0f, 1f)] private float _baseShade = 0.68f;

        private readonly List<UIVertex> _source = new List<UIVertex>();
        private readonly List<UIVertex> _result = new List<UIVertex>();

        private float _press;

        public float Depth
        {
            get => _depth;
            set
            {
                _depth = Mathf.Max(0f, value);
                Redraw();
            }
        }

        public float BaseShade
        {
            get => _baseShade;
            set
            {
                _baseShade = Mathf.Clamp01(value);
                Redraw();
            }
        }

        /// <summary>0 is at rest, 1 is fully pushed down.</summary>
        public float Press
        {
            get => _press;
            set
            {
                _press = Mathf.Clamp01(value);
                Redraw();
            }
        }

        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (!IsActive())
            {
                return;
            }

            _source.Clear();
            _result.Clear();
            vertexHelper.GetUIVertexStream(_source);

            AddLayer(-_depth * HALF, _baseShade);
            AddLayer(_depth * (HALF - _press), 1f);

            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(_result);
        }

        private void Redraw()
        {
            if (graphic != null)
            {
                graphic.SetVerticesDirty();
            }
        }

        private void AddLayer(float offsetY, float shade)
        {
            foreach (UIVertex sourceVertex in _source)
            {
                UIVertex vertex = sourceVertex;
                vertex.position.y += offsetY;
                Color32 color = vertex.color;
                vertex.color = new Color32(
                    (byte)(color.r * shade),
                    (byte)(color.g * shade),
                    (byte)(color.b * shade),
                    color.a);
                _result.Add(vertex);
            }
        }
    }
}
