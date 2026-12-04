using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CombatSimulation.Core;
using EditorDatabase.Geometry;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using GameVec2 = CombatSimulation.Physics.Vec2;
using GamePolygon = CombatSimulation.Physics.Polygon;
using GameDecomposition = CombatSimulation.Physics.ConvexDecomposition;
using EditorVec2 = EditorDatabase.Geometry.Vec2;
using EditorPolygon = EditorDatabase.Geometry.Polygon;
using EditorDecomposition = EditorDatabase.Geometry.ConvexDecomposition;

namespace EditorGeometry.Tests
{
    // The database editor has its own copy of the physics geometry (.Editor/DatabaseModel/DatabaseModel/Geometry).
    // These tests fail when the copy drifts from the game: both must split every outline into the same parts, and
    // ColliderValidator must reject exactly the shapes that HullShape rejects.
    public class EditorGeometryDriftTests
    {
        [TestCaseSource(nameof(Outlines))]
        public void DecomposersGiveTheSameParts(TestShape shape)
        {
            var game = Run(() => GameDecomposition.Decompose(shape.Points.Select(ToGame).ToArray()));
            var editor = Run(() => EditorDecomposition.Decompose(shape.Points.Select(ToEditor).ToArray()));

            Assert.AreEqual(game.Error, editor.Error, "exception");
            if (game.Error != null) return;

            Assert.AreEqual(game.Parts.Count, editor.Parts.Count, "part count");
            for (var p = 0; p < game.Parts.Count; ++p)
                AssertSame(game.Parts[p], editor.Parts[p], $"part {p}");
        }

        [TestCaseSource(nameof(Outlines))]
        public void ConvexHullsAreTheSame(TestShape shape)
        {
            var game = Run(() => new List<GamePolygon> { GamePolygon.FromPoints(shape.Points.Select(ToGame).ToArray()) });
            var editor = Run(() => new List<EditorPolygon> { EditorPolygon.FromPoints(shape.Points.Select(ToEditor).ToArray()) });

            Assert.AreEqual(game.Error, editor.Error, "exception");
            if (game.Error == null) AssertSame(game.Parts[0], editor.Parts[0], "hull");
        }

        [TestCaseSource(nameof(Shapes))]
        public void ValidatorAgreesWithHullShape(TestShape shape)
        {
            string gameError = null;
            try
            {
                _ = new HullShape(shape.Points.Select(ToGame).ToArray(), shape.Radius);
            }
            catch (ArgumentException e)
            {
                gameError = e.Message;
            }

            var errors = ColliderValidator.Validate(shape.Points.Select(ToEditor).ToArray(), shape.Radius).Where(i => i.IsError).ToList();
            Assert.AreEqual(gameError != null, errors.Count > 0, $"game: {gameError ?? "valid"}; editor: {string.Join("; ", errors)}");
        }

        [Test]
        public void ValidatorNamesTheCrossingEdges()
        {
            // Bow tie: edge 1 (2,0)-(0,2) crosses edge 3 (2,2)-(0,0).
            var points = new[] { new EditorVec2(0f, 0f), new EditorVec2(2f, 0f), new EditorVec2(0f, 2f), new EditorVec2(2f, 2f) };
            var issue = ColliderValidator.Validate(points, 0f).Single();

            Assert.AreEqual(ColliderFault.SelfIntersection, issue.Fault);
            Assert.AreEqual(1, issue.Edge);
            Assert.AreEqual(3, issue.OtherEdge);
        }

        [Test]
        public void ValidatorWarnsAboutWeldedPoints()
        {
            var points = new[] { new EditorVec2(0f, 0f), new EditorVec2(1f, 0f), new EditorVec2(1f, 0.00001f), new EditorVec2(0f, 1f) };
            var issue = ColliderValidator.Validate(points, 0f).Single();

            Assert.AreEqual(ColliderFault.PointsTooClose, issue.Fault);
            Assert.IsFalse(issue.IsError);
            Assert.AreEqual(1, issue.Edge);
            Assert.AreEqual(2, issue.Vertex);
        }

        public sealed class TestShape
        {
            public TestShape(string name, float radius, params (float X, float Y)[] points)
            {
                Name = name;
                Radius = radius;
                Points = points;
            }

            public string Name { get; }
            public float Radius { get; }
            public (float X, float Y)[] Points { get; }

            public override string ToString() => Name;
        }

        private static IEnumerable<TestShape> Outlines() => Shapes().Where(shape => shape.Points.Length >= 3);

        private static IEnumerable<TestShape> Shapes() => Synthetic().Concat(BuiltIn());

        private static IEnumerable<TestShape> Synthetic()
        {
            yield return new TestShape("L", 0f, (0f, 0f), (2f, 0f), (2f, 1f), (1f, 1f), (1f, 2f), (0f, 2f));
            yield return new TestShape("L clockwise", 0f, (0f, 2f), (1f, 2f), (1f, 1f), (2f, 1f), (2f, 0f), (0f, 0f));
            yield return new TestShape("duplicates and collinear", 0f, (0f, 0f), (0f, 0f), (1f, 0f), (2f, 0f), (2f, 2f), (1f, 2f), (0f, 2f));
            yield return new TestShape("comb", 0f, (0f, 0f), (5f, 0f), (5f, 2f), (4f, 2f), (4f, 1f), (3f, 1f), (3f, 2f), (2f, 2f), (2f, 1f), (1f, 1f), (1f, 2f), (0f, 2f));
            yield return new TestShape("star", 0f, Star(7, 1f, 0.4f));
            yield return new TestShape("circle of 20", 0f, Star(10, 1f, 1f));
            yield return new TestShape("spike", 0f, (0f, 0f), (2f, 0f), (2f, 1f), (3f, 1f), (2f, 1f), (2f, 2f), (0f, 2f));
            yield return new TestShape("bow tie", 0f, (0f, 0f), (2f, 0f), (0f, 2f), (2f, 2f));
            yield return new TestShape("touching vertex", 0f, (0f, 0f), (4f, 0f), (4f, 4f), (2f, 0f), (0f, 4f));
            yield return new TestShape("collinear only", 0f, (0f, 0f), (1f, 0f), (2f, 0f));
            yield return new TestShape("outline with radius", 0.1f, (0f, 0f), (1f, 0f), (0f, 1f));
            yield return new TestShape("circle", 0.3f, (0.1f, 0f));
            yield return new TestShape("circle without radius", 0f, (0f, 0f));
            yield return new TestShape("capsule", 0.2f, (-0.3f, 0f), (0.3f, 0f));
            yield return new TestShape("capsule without radius", 0f, (-0.3f, 0f), (0.3f, 0f));
            yield return new TestShape("capsule too short", 0.2f, (0f, 0f), (0.0005f, 0f));
            yield return new TestShape("not finite", 0f, (0f, 0f), (float.NaN, 0f), (0f, 1f));
        }

        // Every collider shape of the built-in database (Ship.Collider, GameObjectPrefab.Collider).
        private static IEnumerable<TestShape> BuiltIn()
        {
            foreach (var file in Directory.EnumerateFiles(BuiltInPath(), "*.json", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
            {
                if (!(JToken.Parse(File.ReadAllText(file)) is JObject item) || !(item["Collider"] is JArray shapes)) continue;

                var name = Path.GetFileNameWithoutExtension(file);
                for (var s = 0; s < shapes.Count; ++s)
                {
                    var points = ((JArray)shapes[s]["Points"] ?? new JArray())
                        .Select(p => ((float?)p["x"] ?? 0f, (float?)p["y"] ?? 0f))
                        .ToArray();
                    yield return new TestShape($"{Path.GetFileName(Path.GetDirectoryName(file))}/{name}[{s}]", (float?)shapes[s]["Radius"] ?? 0f, points);
                }
            }
        }

        private static (float X, float Y)[] Star(int tips, float outer, float inner)
        {
            var points = new (float, float)[2 * tips];
            for (var i = 0; i < points.Length; ++i)
            {
                var angle = Math.PI * i / tips;
                var r = i % 2 == 0 ? outer : inner;
                points[i] = ((float)(r * Math.Cos(angle)), (float)(r * Math.Sin(angle)));
            }

            return points;
        }

        private static void AssertSame(GamePolygon game, EditorPolygon editor, string what)
        {
            Assert.AreEqual(game.Count, editor.Count, $"{what}: vertex count");
            Assert.AreEqual(game.CutEdges, editor.CutEdges, $"{what}: cut edges");
            Assert.AreEqual(game.Radius, editor.Radius, $"{what}: radius");
            for (var i = 0; i < game.Count; ++i)
            {
                AssertSame(game.Vertex(i), editor.Vertex(i), $"{what}: vertex {i}");
                AssertSame(game.OutlineNormalIn(i), editor.OutlineNormalIn(i), $"{what}: normal in {i}");
                AssertSame(game.OutlineNormalOut(i), editor.OutlineNormalOut(i), $"{what}: normal out {i}");
            }
        }

        // Exact: the copy must give the same bits.
        private static void AssertSame(GameVec2 game, EditorVec2 editor, string what)
        {
            if (game.X.Equals(editor.X) && game.Y.Equals(editor.Y)) return;
            Assert.Fail($"{what}: game {game}, editor {editor}");
        }

        private static (List<T> Parts, string Error) Run<T>(Func<List<T>> decompose)
        {
            try
            {
                return (decompose(), null);
            }
            catch (ArgumentException e)
            {
                return (null, e.Message);
            }
        }

        private static GameVec2 ToGame((float X, float Y) p) => new GameVec2(p.X, p.Y);
        private static EditorVec2 ToEditor((float X, float Y) p) => new EditorVec2(p.X, p.Y);

        private static string BuiltInPath([CallerFilePath] string path = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), "..", "..", "Assets", "Modules", "Database", "Resources", "Database"));
    }
}
