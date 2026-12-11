using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace HumanBody;

// side: 1 = right arm, -1 = left arm (Reflection)
class Arm
{
    private static readonly Vector3 Skin = new(0.95f, 0.76f, 0.6f);
    private readonly Mesh upper = Segment(0.42f, 0.09f, 0.065f);
    private readonly Mesh fore = Segment(0.38f, 0.065f, 0.045f);
    private readonly Mesh joint = Shapes.Circle(0.075f, new Vector3(0.85f, 0.62f, 0.48f));
    private readonly Mesh hand = Shapes.Ellipse(0.09f, 0.065f, Skin);
    private readonly float side;
    private float shoulderAngle = -70, elbowAngle = 15;

    public Arm(float side) => this.side = side;

    private static Mesh Segment(float length, float w1, float w2) =>
        new Mesh(PrimitiveType.TriangleStrip, new[]
        {
            0, w1, Skin.X, Skin.Y, Skin.Z,
            0, -w1, Skin.X, Skin.Y, Skin.Z,
            length, w2, Skin.X, Skin.Y, Skin.Z,
            length, -w2, Skin.X, Skin.Y, Skin.Z
        });

    public void Move(float shoulder, float elbow)
    {
        shoulderAngle = Math.Clamp(shoulderAngle + shoulder, -85, 60);
        elbowAngle = Math.Clamp(elbowAngle + elbow, 0, 140);
    }

    public void Reset()
    {
        shoulderAngle = -70;
        elbowAngle = 15;
    }

    public void Draw(Shader shader)
    {
        Matrix4 shoulder = Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(shoulderAngle))
            * Matrix4.CreateTranslation(0.66f, 0.3f, 0) * Matrix4.CreateScale(side, 1, 1);
        // The forearm follows the upper arm
        Matrix4 elbow = Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(elbowAngle))
            * Matrix4.CreateTranslation(0.42f, 0, 0) * shoulder;

        upper.Draw(shader, shoulder);
        joint.Draw(shader, shoulder);
        fore.Draw(shader, elbow);
        joint.Draw(shader, elbow);
        hand.Draw(shader, Matrix4.CreateTranslation(0.45f, 0, 0) * elbow);
    }
}