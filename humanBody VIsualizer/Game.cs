using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Media;

namespace HumanBody;

// Main window of the project
class Game : GameWindow
{
    private Shader shader = null;
    private Heart heart = null!;
    private SoundPlayer sound = null!;
    private bool exercise, paused;
    private Lungs lungs = null!;
    private Arm rightArm = null!,leftArm = null!;
    
    public Game() :
        base(GameWindowSettings.Default,
        new NativeWindowSettings
        {
            ClientSize = new Vector2i(1000, 700),
            Title = "Human Body Visualization"
        })
    { }

    // Runs once at the start
    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.05f, 0.07f, 0.13f, 1.0f); // dark blue

        shader = new Shader();
        shader.Use();

        heart = new Heart();

        lungs = new Lungs();

        rightArm = new Arm(1);
        leftArm = new Arm(-1);

        sound = Sound.CreateHeartbeat();
    }

    // Updates the movement
    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        var k = KeyboardState;
        if (k.IsKeyPressed(Keys.Escape)) Close();
        if (k.IsKeyPressed(Keys.E)) exercise = !exercise;
        if (k.IsKeyPressed(Keys.Space)) paused = !paused;
        if (k.IsKeyPressed(Keys.R))
        {
            rightArm.Reset(); leftArm.Reset();
            exercise = false; paused = false;
        }

        heart.Speed = exercise ? 2.2f : 1.2f;
        lungs.Speed = exercise ? 3.5f : 1.6f;
        Title = "Human Body | " + (exercise ? "Exercise" : "Rest") + (paused ? " | Paused" : "");

        if (paused) return; // stop the movement
        lungs.Update((float)args.Time);

        float step = 90 * (float)args.Time; // degrees per second

        var keys = KeyboardState;

        if (keys.IsKeyDown(Keys.Up)) rightArm.Move(step, 0);
        if (keys.IsKeyDown(Keys.Down)) rightArm.Move(-step, 0);
        if (keys.IsKeyDown(Keys.Right)) rightArm.Move(0, step);
        if (keys.IsKeyDown(Keys.Left)) rightArm.Move(0, -step);

        if (keys.IsKeyDown(Keys.W)) leftArm.Move(step, 0);
        if (keys.IsKeyDown(Keys.S)) leftArm.Move(-step, 0);
        if (keys.IsKeyDown(Keys.A)) leftArm.Move(0, step);
        if (keys.IsKeyDown(Keys.D)) leftArm.Move(0, -step);

        // Convert the mouse position from pixels to scene units
        float width = 3.4f;
        float height = width * ClientSize.Y / ClientSize.X;
        Vector2 mouse = new Vector2(
            (MousePosition.X / ClientSize.X - 0.5f) * width,
            (0.5f - MousePosition.Y / ClientSize.Y) * height);

       if( heart.Update((float)args.Time, mouse)) sound.Play();
    }

    // Draws every frame
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        float height = 3.4f * ClientSize.Y / ClientSize.X;
        shader.SetMatrix("uProjection", Matrix4.CreateOrthographic(3.4f, height, -1, 1));

        lungs.Draw(shader);
        heart.Draw(shader);

        rightArm.Draw(shader);
        leftArm.Draw(shader);

        SwapBuffers();
    }

    // Keeps the drawing area equal to the window size
    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
        base.OnFramebufferResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }
}