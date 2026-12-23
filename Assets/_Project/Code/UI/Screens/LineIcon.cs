using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// A line drawing, by default inside a round outlined button face, in the element's text colour. It only shows
    /// the way on: the tap itself is read anywhere on the screen.
    /// </summary>
    [UxmlElement]
    public partial class LineIcon : VisualElement
    {
        public LineIcon()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public enum Shape
        {
            Play = 0,
            Retry = 1,
            Chart = 2,
            Home = 3,
            Gear = 4,
            Cross = 5,
        }

        [UxmlAttribute]
        public Shape Kind { get; set; }

        [UxmlAttribute]
        public float LineWidth { get; set; } = 5f;

        [UxmlAttribute]
        public bool HasRing { get; set; } = true;

        private static void Polyline(Painter2D painter, Vector2 centre, float unit, bool isClosed, params Vector2[] points)
        {
            painter.BeginPath();
            painter.MoveTo(centre + (points[0] * unit));
            for (int i = 1; i < points.Length; i++)
            {
                painter.LineTo(centre + (points[i] * unit));
            }

            if (isClosed)
            {
                painter.ClosePath();
            }

            painter.Stroke();
        }

        // Eight square teeth around a ring, with a hole in the middle.
        private static void DrawGear(Painter2D painter, Vector2 centre, float radius)
        {
            const int Teeth = 8;
            float inner = radius * 0.72f;
            painter.BeginPath();
            for (int i = 0; i < Teeth * 4; i++)
            {
                float angle = (i - 0.5f) * Mathf.PI * 2f / (Teeth * 4);
                float reach = (i % 4) < 2 ? radius : inner;
                Vector2 point = centre + (new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach);
                if (i == 0)
                {
                    painter.MoveTo(point);
                }
                else
                {
                    painter.LineTo(point);
                }
            }

            painter.ClosePath();
            painter.Stroke();
            painter.BeginPath();
            painter.Arc(centre, radius * 0.32f, 0f, 360f);
            painter.Stroke();
        }

        // An arc open at the top that turns anticlockwise, ending in a filled head at the right of the gap.
        private static void DrawRetry(Painter2D painter, Vector2 centre, float unit)
        {
            const float Radius = 0.5f;
            const float EndAngle = -55f;
            painter.BeginPath();
            painter.Arc(centre, unit * Radius, EndAngle, 235f);
            painter.Stroke();
            float angle = EndAngle * Mathf.Deg2Rad;
            Vector2 end = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Radius;
            var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
            var side = new Vector2(-forward.y, forward.x);
            painter.fillColor = painter.strokeColor;
            painter.BeginPath();
            painter.MoveTo(centre + ((end + (forward * 0.2f)) * unit));
            painter.LineTo(centre + ((end + (side * 0.17f)) * unit));
            painter.LineTo(centre + ((end - (side * 0.17f)) * unit));
            painter.ClosePath();
            painter.Fill();
        }

        private void Draw(MeshGenerationContext context)
        {
            Rect area = contentRect;
            float size = Mathf.Min(area.width, area.height);
            if (size <= 0f)
            {
                return;
            }

            Painter2D painter = context.painter2D;
            painter.strokeColor = resolvedStyle.color;
            painter.lineWidth = LineWidth;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            Vector2 centre = area.center;
            float radius = (size - LineWidth) * 0.5f;
            if (HasRing)
            {
                painter.BeginPath();
                painter.Arc(centre, radius, 0f, 360f);
                painter.Stroke();
            }
            else
            {
                // Without the ring the drawing fills the element.
                radius *= 1.9f;
            }

            // The drawings are laid out on a unit square around the centre.
            float unit = radius;
            switch (Kind)
            {
                case Shape.Play:
                    Polyline(painter, centre, unit, true, new Vector2(-0.3f, -0.42f), new Vector2(0.45f, 0f), new Vector2(-0.3f, 0.42f));
                    break;
                case Shape.Retry:
                    DrawRetry(painter, centre, unit);
                    break;
                case Shape.Chart:
                    Polyline(painter, centre, unit, true, new Vector2(-0.42f, 0.38f), new Vector2(-0.42f, -0.1f), new Vector2(-0.16f, -0.1f), new Vector2(-0.16f, 0.38f));
                    Polyline(painter, centre, unit, true, new Vector2(-0.13f, 0.38f), new Vector2(-0.13f, -0.4f), new Vector2(0.13f, -0.4f), new Vector2(0.13f, 0.38f));
                    Polyline(painter, centre, unit, true, new Vector2(0.16f, 0.38f), new Vector2(0.16f, 0.05f), new Vector2(0.42f, 0.05f), new Vector2(0.42f, 0.38f));
                    break;
                case Shape.Home:
                    Polyline(painter, centre, unit, false, new Vector2(-0.48f, -0.02f), new Vector2(0f, -0.45f), new Vector2(0.48f, -0.02f));
                    Polyline(painter, centre, unit, false, new Vector2(-0.34f, -0.14f), new Vector2(-0.34f, 0.4f), new Vector2(0.34f, 0.4f), new Vector2(0.34f, -0.14f));
                    Polyline(painter, centre, unit, false, new Vector2(-0.1f, 0.4f), new Vector2(-0.1f, 0.12f), new Vector2(0.1f, 0.12f), new Vector2(0.1f, 0.4f));
                    break;
                case Shape.Gear:
                    DrawGear(painter, centre, unit * 0.5f);
                    break;
                case Shape.Cross:
                    Polyline(painter, centre, unit, false, new Vector2(-0.3f, -0.3f), new Vector2(0.3f, 0.3f));
                    Polyline(painter, centre, unit, false, new Vector2(0.3f, -0.3f), new Vector2(-0.3f, 0.3f));
                    break;
            }
        }
    }
}
