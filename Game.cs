using FishTank.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace FishTank;

/// <summary>النافذة الرئيسية: Input + Game Loop.</summary>
public class Game : GameWindow
{
    private Shader _shader = null!;
    private Scene _scene = null!;
    private bool _paused;

    public Game(GameWindowSettings g, NativeWindowSettings n) : base(g, n) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0f, 0f, 0f, 1f);
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        string dir = AppContext.BaseDirectory;
        _shader = new Shader(Path.Combine(dir, "Shaders", "shader.vert"),
                             Path.Combine(dir, "Shaders", "shader.frag"));
        _scene = new Scene();

        Console.WriteLine("=== Fish Tank ===");
        Console.WriteLine("Space: add fish | Backspace: remove fish | F: drop food");
        Console.WriteLine("Mouse Left (hold): fish follow cursor | P: pause | Esc: exit");
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        float dt = MathF.Min((float)e.Time, 0.05f);   // deltaTime
        var k = KeyboardState;

        // ===== الكيبورد =====
        if (k.IsKeyPressed(Keys.Escape)) Close();
        if (k.IsKeyPressed(Keys.P)) _paused = !_paused;
        if (k.IsKeyPressed(Keys.Space)) _scene.AddFish();
        if (k.IsKeyPressed(Keys.Backspace)) _scene.RemoveFish();
        if (k.IsKeyPressed(Keys.F)) _scene.DropFood(ScreenToWorld(MouseState.Position).X);

        // ===== الماوس: السمك يتبع المؤشر لو الزر الشمال مضغوط =====
        _scene.Attractor = MouseState.IsButtonDown(MouseButton.Left)
            ? ScreenToWorld(MouseState.Position)
            : null;

        if (!_paused) _scene.Update(dt);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        _shader.Use();
        _shader.SetMatrix4("uProjection",
            Matrix4.CreateOrthographicOffCenter(0f, Scene.Width, 0f, Scene.Height, -1f, 1f));
        _scene.Draw(_shader);

        SwapBuffers();
    }

    protected override void OnUnload()
    {
        _scene.Dispose();
        _shader.Dispose();
        base.OnUnload();
    }

    /// <summary>تحويل موضع الماوس (بكسل) لإحداثيات المشهد (0..800 , 0..600).</summary>
    private Vector2 ScreenToWorld(Vector2 mouse) =>
        new(mouse.X / ClientSize.X * Scene.Width,
            Scene.Height - mouse.Y / ClientSize.Y * Scene.Height);
}