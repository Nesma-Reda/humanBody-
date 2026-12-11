using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace HumanBody;

// One shape on the GPU. Each vertex = x, y, r, g, b
class Mesh
{
    private readonly int vao, count;
    private readonly PrimitiveType type;

    public Mesh(PrimitiveType type, float[] data)
    {
        this.type = type;
        count = data.Length / 5;
        vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, GL.GenBuffer());
        GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 2 * sizeof(float));
        GL.EnableVertexAttribArray(0);
        GL.EnableVertexAttribArray(1);
    }

    public void Draw(Shader shader, Matrix4 model)
    {
        shader.SetMatrix("uModel", model);
        GL.BindVertexArray(vao);
        GL.DrawArrays(type, 0, count);
    }
}