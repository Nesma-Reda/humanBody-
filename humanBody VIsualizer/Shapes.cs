using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace HumanBody;

// Line, ellipse and circle
static class Shapes
{
    public static Mesh Line(Vector2 a, Vector2 b, Vector3 c) =>
        new Mesh(PrimitiveType.Lines, new[] { a.X, a.Y, c.X, c.Y, c.Z, b.X, b.Y, c.X, c.Y, c.Z });

    public static Mesh Ellipse(float rx, float ry, Vector3 c)
    {
        var data = new List<float> { 0, 0, c.X, c.Y, c.Z }; // center
        for (int i = 0; i <= 60; i++)
        {
            float angle = i * MathF.Tau / 60;
            data.AddRange(new[] { rx * MathF.Cos(angle), ry * MathF.Sin(angle), c.X, c.Y, c.Z });
        }
        return new Mesh(PrimitiveType.TriangleFan, data.ToArray());
    }

    public static Mesh Circle(float r, Vector3 c) => Ellipse(r, r, c);
}