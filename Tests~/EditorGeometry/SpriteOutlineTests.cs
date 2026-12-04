using System.Linq;
using EditorDatabase.Geometry;
using NUnit.Framework;

namespace EditorGeometry.Tests
{
    // The database editor's "Build from sprite" tracer (.Editor/DatabaseModel/DatabaseModel/Geometry/SpriteOutline.cs).
    public class SpriteOutlineTests
    {
        [Test]
        public void SquareWithAHoleGivesOneOutline()
        {
            var mask = Mask(
                "......",
                ".####.",
                ".#..#.",
                ".#..#.",
                ".####.",
                "......");

            var outlines = SpriteOutline.Build(mask, 6, 6, Identity, 0.01f);

            Assert.AreEqual(1, outlines.Count);
            Assert.Greater(ConvexDecomposition.Area(outlines[0]), 0f, "counter-clockwise");
        }

        [Test]
        public void SeparateBlobsGiveSeparateOutlines()
        {
            var mask = Mask(
                "##...",
                "##...",
                ".....",
                "...##",
                "...##");

            Assert.AreEqual(2, SpriteOutline.Build(mask, 5, 5, Identity, 0.01f).Count);
        }

        [Test]
        public void DiagonalPixelsAreJoined()
        {
            var mask = Mask(
                "##..",
                "##..",
                "..##",
                "..##");

            Assert.AreEqual(1, SpriteOutline.Build(mask, 4, 4, Identity, 0.01f).Count);
        }

        [Test]
        public void ToleranceRemovesTheStairs()
        {
            // A right triangle drawn in pixels: its stairs are within one pixel of the hypotenuse.
            const int size = 32;
            var mask = new bool[size * size];
            for (var j = 0; j < size; ++j)
            for (var i = 0; i <= j; ++i)
                mask[j * size + i] = true;

            var outline = SpriteOutline.Build(mask, size, size, Identity, 1.5f).Single();

            Assert.LessOrEqual(outline.Length, 4);
            Assert.IsEmpty(ColliderValidator.Validate(outline, 0f).Where(issue => issue.IsError));
        }

        private static Vec2 Identity(Vec2 point) => point;

        private static bool[] Mask(params string[] rows) => rows.SelectMany(row => row.Select(c => c == '#')).ToArray();
    }
}
