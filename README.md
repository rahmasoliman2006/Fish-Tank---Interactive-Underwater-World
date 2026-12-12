# Fish Tank - Interactive Underwater World

A 2D interactive fish tank built with **C#**, **OpenGL** and **OpenTK**.
Fish swim around, bubbles rise, seaweed sways, and you can feed the fish or make them follow your mouse.

Team **Pixels** - Computer Graphics (CG-2026)

## Requirements
- .NET 8 SDK
- OpenTK 4.8.2 (restored automatically from NuGet)
- A graphics card that supports OpenGL 3.3

## How to Run
From the folder that contains `FishTank.csproj`:

```
dotnet run
```

Or open `FishTank.csproj` in Visual Studio or Rider and press Run.

The `Shaders` folder is copied next to the executable automatically at build time.

## Controls
| Input | Action |
|---|---|
| Space | Add a fish |
| Backspace | Remove a fish |
| F | Drop food at the mouse position |
| Left Mouse Button (hold) | Fish follow the cursor |
| P | Pause / resume |
| Esc | Exit |

## Scene Objects
- Fish (animated, different speeds, sizes and colors)
- Bubbles (animated)
- Seaweed (animated)
- Fish food (animated)
- Rocks
- Sand
- Water background and water surface line

## Requirements Coverage
| Requirement | Where it is implemented |
|---|---|
| 4 OpenGL primitives | Lines (water surface), Triangles (fish tail and fin), Triangle Strip (background, seaweed, sand), Triangle Fan (fish body, bubbles, rocks, food) |
| Line, Circle, Ellipse functions | `Core/ShapeBuilder.cs` |
| Vertex colors and shaders | `Shaders/shader.vert`, `Shaders/shader.frag`, per-vertex colors in `ShapeBuilder` |
| Geometric transformations (4 types) | `Core/Transform.cs`: Translation, Rotation, Scaling, Reflection. The model and projection matrices are applied in the vertex shader |
| deltaTime animation | `Game.OnUpdateFrame` computes `dt` and passes it to `Scene.Update`, then to every entity |
| Keyboard / mouse controls | Space, Backspace, F, P, Esc and Left Mouse Button |
| 6 objects, 3 moving at different speeds | Fish, bubbles, seaweed and food move at different speeds. Rocks, sand and background are static |
| Code organization | `Core/`, `Entities/`, `Scene.cs`, `Game.cs` |
| 2 original additions | Food system and mouse-following fish (see below) |

### Where each transformation is used
- **Translation:** fish, bubbles and food movement.
- **Rotation:** fish tail and fin, seaweed swaying, fish tilt while moving up or down.
- **Scaling:** bubbles grow as they rise, seaweed breathing.
- **Reflection:** fish flip using a negative `Scale.X` when they change direction.

## Original Additions
1. **Food system:** food sinks slowly, the nearest fish swims to it and eats it, and uneaten food fades away.
2. **Mouse following:** while the left mouse button is held, all fish swim toward the cursor.

## Bonus
- Transparency and Alpha Blending (semi-transparent bubbles, fading food).
- Object reuse (bubbles respawn instead of being recreated).
- Smooth fish motion based on deltaTime.

## Project Structure
```
FishTank/
  Program.cs  Game.cs  Scene.cs
  Core/      Shader.cs  Mesh.cs  ShapeBuilder.cs  Transform.cs
  Entities/  Entity.cs  Prop.cs  Fish.cs  Bubble.cs  Seaweed.cs  Food.cs
  Shaders/   shader.vert  shader.frag
```

## Team Contributions
| Member | Main topic | Files |
|---|---|---|
| Rahma | Game loop, interaction and scene management | `Game.cs`, `Scene.cs`, `Entities/Food.cs` |
| Laila | Geometric transformations and fish behavior | `Entities/Fish.cs` |
| Maryam Ahmed | Shaders, rendering pipeline and base classes | `Program.cs`, `Core/Shader.cs`, `Core/Mesh.cs`, `Core/Transform.cs`, `Entities/Entity.cs`, `Entities/Prop.cs`, `Shaders/` |
| Mariam Mohamed | Primitives, shape building and animated background objects | `Core/ShapeBuilder.cs`, `Entities/Bubble.cs`, `Entities/Seaweed.cs` |

## Sources
- OpenTK Tutorials: https://opentk.net/learn/
- LearnOpenTK (shader and window structure idea): https://github.com/opentk/LearnOpenTK
