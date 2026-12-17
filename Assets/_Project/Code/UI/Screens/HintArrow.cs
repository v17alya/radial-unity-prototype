using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// A short dashed arrow that curves from the element's lower left up to its upper right, in the element's text
    /// colour.
    /// </summary>
    [UxmlElement]
    public partial class HintArrow : VisualElement
    {
        private const float LineWidth = 4f;
        private const int Dashes = 4;
        private const float HeadLength = 12f;
        private const float HeadAngle = 32f;

        public HintArrow()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        private static Vector2 Curve(Vector2 start, Vector2 bend, Vector2 end, float t)
        {
            float rest = 1f - t;
            return (rest * rest * start) + (2f * rest * t * bend) + (t * t * end);
        }

        private void Draw(MeshGenerationContext context)
        {
            Rect area = contentRect;
            if (area.width <= 0f || area.height <= 0f)
            {
                return;
            }

            var start = new Vector2(area.xMin, area.yMax);
            var bend = new Vector2(area.xMin + (area.width * 0.6f), area.yMax);
            var end = new Vector2(area.xMax, area.yMin);
            Painter2D painter = context.painter2D;
            painter.strokeColor = resolvedStyle.color;
            painter.lineWidth = LineWidth;
            painter.lineCap = LineCap.Round;

            // Each dash takes the first half of its share of the curve.
            painter.BeginPath();
            for (int i = 0; i < Dashes; i++)
            {
                painter.MoveTo(Curve(start, bend, end, (float)i / Dashes));
                painter.LineTo(Curve(start, bend, end, (i + 0.45f) / Dashes));
            }

            painter.Stroke();

            // The head points along the curve's last stretch.
            Vector2 back = (bend - end).normalized * HeadLength;
            painter.BeginPath();
            painter.MoveTo(end + (Vector2)(Quaternion.Euler(0f, 0f, HeadAngle) * back));
            painter.LineTo(end);
            painter.LineTo(end + (Vector2)(Quaternion.Euler(0f, 0f, -HeadAngle) * back));
            painter.Stroke();
        }
    }
}
