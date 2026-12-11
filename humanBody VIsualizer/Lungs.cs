using OpenTK.Mathematics;

namespace HumanBody;

// Two breathing lungs and the trachea
class Lungs
{
    private readonly Mesh lung = Shapes.Ellipse(0.22f, 0.38f, new Vector3(0.85f, 0.45f, 0.55f));
    private readonly Mesh trachea = Shapes.Line(new Vector2(0, 0.75f), new Vector2(0, 0.35f), Vector3.One);
    private readonly Mesh bronchus = Shapes.Line(new Vector2(0, 0.35f), new Vector2(0.27f, 0.15f), Vector3.One);
    private float time;
    public float Speed = 1.6f; // breathing speed

    // deltaTime makes the speed the same on any computer
    public void Update(float dt) => time += dt * Speed;

    public void Draw(Shader shader)
    {
        float size = 1 + 0.1f * MathF.Sin(time); // breathing

        foreach (float side in new[] { 1f, -1f })       // -1 = Reflection
        {
            Matrix4 mirror = Matrix4.CreateScale(side, 1, 1);
            lung.Draw(shader, Matrix4.CreateScale(size) * Matrix4.CreateTranslation(0.31f, 0.08f, 0) * mirror);
            bronchus.Draw(shader, mirror);
        }
        trachea.Draw(shader, Matrix4.Identity);
    }
}