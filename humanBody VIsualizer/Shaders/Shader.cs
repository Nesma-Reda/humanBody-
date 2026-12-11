using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace HumanBody;

// Loads and compiles the two shaders
class Shader
{
    private readonly int program;

    public Shader()
    {
        int vertex = Compile(ShaderType.VertexShader, "shader.vert");
        int fragment = Compile(ShaderType.FragmentShader, "shader.frag");
        program = GL.CreateProgram();
        GL.AttachShader(program, vertex);
        GL.AttachShader(program, fragment);
        GL.LinkProgram(program);
        GL.DeleteShader(vertex);
        GL.DeleteShader(fragment);
    }

    private static int Compile(ShaderType type, string file)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Shaders", file);
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, File.ReadAllText(path));
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception(GL.GetShaderInfoLog(shader));
        return shader;
    }

    public void Use() => GL.UseProgram(program);

    public void SetMatrix(string name, Matrix4 matrix) =>
        GL.UniformMatrix4(GL.GetUniformLocation(program, name), false, ref matrix);
}