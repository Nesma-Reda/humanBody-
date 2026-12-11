using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace HumanBody;

// Draws the heart
class Heart
{
    private readonly Mesh fill, outline;

    private float phase; // heartbeat time

    private int lastBeat = -1;

    public float Speed = 1.2f; //beats per second

    // The heart beats only while the mouse touches it
    public bool Update(float dt, Vector2 mouse)
    {
        bool touched = Vector2.Distance(mouse, new Vector2(0, 0.02f)) < 0.17f;
        if (!touched) { phase = 0; lastBeat = -1; return false; }

        phase += dt * Speed;

        int beat = (int)phase;
        bool newBeat = beat != lastBeat;
        lastBeat = beat;
        return newBeat;
    }

    public Heart()
    {
        var inside = new List<float> { 0, 0, 1.0f, 0.4f, 0.4f }; // center color
        var border = new List<float>();

        for (int i = 0; i <= 80; i++)
        {
            float t = i * MathF.Tau / 80;
            float x = MathF.Pow(MathF.Sin(t), 3);
            float y = (13 * MathF.Cos(t) - 5 * MathF.Cos(2 * t)
                      - 2 * MathF.Cos(3 * t) - MathF.Cos(4 * t)) / 16;

            inside.AddRange(new[] { x, y, 0.7f, 0.05f, 0.1f });
            border.AddRange(new[] { x, y, 1.0f, 0.8f, 0.8f });
        }

        fill = new Mesh(PrimitiveType.TriangleFan, inside.ToArray());
        outline = new Mesh(PrimitiveType.LineLoop, border.ToArray());
    }

    public void Draw(Shader shader)
    {
        float p = phase % 1;
        float beat = p < 0.3f ? MathF.Sin(p / 0.3f * MathF.PI) : 0;

        // Scaling then Translation
        Matrix4 model = Matrix4.CreateScale(0.15f * (1 + 0.2f * beat))
                      * Matrix4.CreateTranslation(0, 0.02f, 0);
        fill.Draw(shader, model);
        outline.Draw(shader, model);
    }
}