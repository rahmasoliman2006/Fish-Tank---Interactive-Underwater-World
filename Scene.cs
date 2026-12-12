using FishTank.Core;
using FishTank.Entities;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace FishTank;

/// <summary>المشهد كله: بيبني العناصر، يحدثها، ويرسمها بالترتيب الصحيح.</summary>
public class Scene : IDisposable
{
    public const float Width = 800f, Height = 600f;
    public const float SurfaceY = 555f;   // ارتفاع سطح الماء
    public const float FloorY = 88f;      // ارتفاع القاع
    public const int MaxFish = 25;

    private readonly List<Entity> _back = new();    // خلفية + صخور + أعشاب + رمل
    private readonly List<Entity> _front = new();   // خط سطح الماء
    private readonly List<Fish> _fish = new();
    private readonly List<Food> _foods = new();
    private readonly Bubble[] _bubbles = new Bubble[35];

    public IReadOnlyList<Food> Foods => _foods;
    public Vector2? Attractor;      // موضع الماوس (لو الزر مضغوط)

    public Scene()
    {
        Fish.LoadMeshes();
        Bubble.LoadMesh();
        Food.LoadMesh();

        // الخلفية: تدرج الماء (Triangle Strip)
        _back.Add(new Prop(new Mesh(
            ShapeBuilder.Rect(0, 0, Width, Height,
                new Color4(0.02f, 0.18f, 0.42f, 1f),
                new Color4(0.30f, 0.78f, 0.92f, 1f)),
            PrimitiveType.TriangleStrip)));

        // صخرتين: شكل بيضاوي (Triangle Fan)
        var rockLight = new Color4(0.60f, 0.60f, 0.66f, 1f);
        var rockDark = new Color4(0.28f, 0.28f, 0.34f, 1f);

        _back.Add(new Prop(new Mesh(
            ShapeBuilder.Ellipse(55f, 40f, rockLight, rockDark),
            PrimitiveType.TriangleFan), new Vector2(140f, 78f)));

        _back.Add(new Prop(new Mesh(
            ShapeBuilder.Ellipse(40f, 28f, rockLight, rockDark),
            PrimitiveType.TriangleFan), new Vector2(640f, 72f)));

        // الأعشاب: 8 أماكن ثابتة وطول عشوائي
        float[] xs = { 55, 85, 250, 330, 520, 600, 700, 745 };
        foreach (float x in xs)
            _back.Add(new Seaweed(x, 110f + Random.Shared.NextSingle() * 110f));

        // الرمل: أرضية متموجة (Triangle Strip)
        _back.Add(new Prop(new Mesh(
            ShapeBuilder.Sand(Width,
                new Color4(0.55f, 0.42f, 0.22f, 1f),
                new Color4(0.93f, 0.82f, 0.55f, 1f)),
            PrimitiveType.TriangleStrip)));

        // 6 أسماك في البداية
        for (int i = 0; i < 6; i++) AddFish();

        // الفقاعات
        for (int i = 0; i < _bubbles.Length; i++)
            _bubbles[i] = new Bubble(true);

        // سطح الماء: خط (Lines)
        _front.Add(new Prop(new Mesh(
            ShapeBuilder.Line(0, SurfaceY, Width, SurfaceY, new Color4(1f, 1f, 1f, 0.8f)),
            PrimitiveType.Lines)));
    }

    // ===== أوامر التحكم =====
    public void AddFish()
    {
        if (_fish.Count >= MaxFish) return;
        _fish.Add(new Fish(this, new Vector2(
            100f + Random.Shared.NextSingle() * 600f,
            200f + Random.Shared.NextSingle() * 300f)));
    }

    public void RemoveFish()
    {
        if (_fish.Count > 1) _fish.RemoveAt(_fish.Count - 1);
    }

    public void DropFood(float x) => _foods.Add(new Food(Math.Clamp(x, 20f, Width - 20f)));

    // ===== Update / Draw =====
    public void Update(float dt)
    {
        foreach (var e in _back) e.Update(dt);
        foreach (var f in _fish) f.Update(dt);
        foreach (var f in _foods) f.Update(dt);
        _foods.RemoveAll(f => f.IsDead);        // نشيل الأكل اللي اتاكل أو خلص وقته
        foreach (var b in _bubbles) b.Update(dt);
    }

    public void Draw(Shader shader)
    {
        // الترتيب مهم: اللي بيترسم بعد حاجة بيغطيها
        foreach (var e in _back) e.Draw(shader);
        foreach (var f in _fish) f.Draw(shader);
        foreach (var f in _foods) f.Draw(shader);
        foreach (var b in _bubbles) b.Draw(shader);
        foreach (var e in _front) e.Draw(shader);
    }

    public void Dispose()
    {
        foreach (var e in _back) e.Dispose();
        foreach (var e in _front) e.Dispose();
        Fish.UnloadMeshes();
        Bubble.UnloadMesh();
        Food.UnloadMesh();
    }
}