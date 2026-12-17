using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Editor.Fracture;
using UnityEngine;

namespace RadialPrototype.Editor.Tests
{
    public sealed class MeshSlicerTests
    {
        private static readonly int[] s_oneMaterial = { 0 };

        [Test]
        public void AQuarterOfACubeIsAClosedQuarter()
        {
            List<MeshSlicer.Face> cube = Primitive("Cube.fbx", Matrix4x4.identity);

            List<MeshSlicer.Face> piece = MeshSlicer.Cut(cube, new Vector2(-0.5f, -0.5f), new Vector2(0f, 0f));

            Assert.That(MeshSlicer.Volume(cube), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(MeshSlicer.Volume(piece), Is.EqualTo(0.25f).Within(1e-4f));
            Assert.That(OpenEdges(piece), Is.Zero);
        }

        [Test]
        public void ACutAlongAFaceAddsNoCap()
        {
            List<MeshSlicer.Face> cube = Primitive("Cube.fbx", Matrix4x4.identity);

            List<MeshSlicer.Face> piece = MeshSlicer.Cut(cube, new Vector2(-0.5f, -0.5f), new Vector2(0.5f, 0.5f));

            Assert.That(piece, Has.Count.EqualTo(cube.Count));
            Assert.That(MeshSlicer.Volume(piece), Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void ACutOutsideTheModelIsEmpty()
        {
            List<MeshSlicer.Face> cube = Primitive("Cube.fbx", Matrix4x4.identity);

            List<MeshSlicer.Face> piece = MeshSlicer.Cut(cube, new Vector2(0.5f, -0.5f), new Vector2(1f, 0.5f));

            Assert.That(MeshSlicer.Volume(piece), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void HalvesOfARoundModelAreClosedAndAddUp()
        {
            // A disc facing the camera, as the obstacles use it.
            List<MeshSlicer.Face> disc = Primitive("Cylinder.fbx", Matrix4x4.Rotate(Quaternion.Euler(90f, 0f, 0f)));
            float whole = MeshSlicer.Volume(disc);

            List<MeshSlicer.Face> left = MeshSlicer.Cut(disc, new Vector2(-1f, -1f), new Vector2(0.1f, 1f));
            List<MeshSlicer.Face> right = MeshSlicer.Cut(disc, new Vector2(0.1f, -1f), new Vector2(1f, 1f));

            Assert.That(MeshSlicer.Volume(left) + MeshSlicer.Volume(right), Is.EqualTo(whole).Within(whole * 1e-3f));
            Assert.That(OpenEdges(left) + OpenEdges(right), Is.Zero);
        }

        private static List<MeshSlicer.Face> Primitive(string name, Matrix4x4 transform)
        {
            return MeshSlicer.FacesOf(Resources.GetBuiltinResource<Mesh>(name), transform, s_oneMaterial);
        }

        // Every edge of a closed surface is walked once each way.
        private static int OpenEdges(List<MeshSlicer.Face> faces)
        {
            var edges = new Dictionary<(Vector3Int, Vector3Int), int>();
            foreach (MeshSlicer.Face face in faces)
            {
                for (int i = 0; i < face.Corners.Count; i++)
                {
                    Vector3Int from = Key(face.Corners[i].Position);
                    Vector3Int to = Key(face.Corners[(i + 1) % face.Corners.Count].Position);
                    if (edges.TryGetValue((to, from), out int count) && count > 0)
                    {
                        edges[(to, from)] = count - 1;
                    }
                    else
                    {
                        edges[(from, to)] = edges.TryGetValue((from, to), out int own) ? own + 1 : 1;
                    }
                }
            }

            int open = 0;
            foreach (int count in edges.Values)
            {
                open += count;
            }

            return open;
        }

        private static Vector3Int Key(Vector3 point)
        {
            return Vector3Int.RoundToInt(point * 1e4f);
        }
    }
}
