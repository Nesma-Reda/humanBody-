# Human Body Visualization

A 2D interactive OpenGL application (C# + OpenTK) that shows a beating heart,
breathing lungs with a trachea, and two arms controlled from the keyboard.

## Requirements
- Windows
- Visual Studio 2022 or later
- .NET 10 SDK
- NuGet packages (restored automatically):
  - OpenTK 4.9.4
  - System.Windows.Extensions 10.0.16 (heartbeat sound only)

## How to run
1. Clone the repository.
2. Open the .csproj in Visual Studio.
3. Press F5.

## Controls
| Key / Mouse | Action |
|---|---|
| Mouse over the heart | Heart beats with sound |
| Up / Down | Right arm shoulder |
| Left / Right | Right arm elbow |
| W / S | Left arm shoulder |
| A / D | Left arm elbow |
| E | Exercise mode (faster heart and breathing) |
| Space | Pause |
| R | Reset |
| Esc | Exit |

## Implemented requirements
- Primitives: Lines, Triangle Fan, Triangle Strip, Triangles, Line Loop
- Shapes: line, circle, ellipse (Shapes.cs)
- Vertex colors, Vertex Shader and Fragment Shader (Shaders/)
- Transformations (matrices in the Vertex Shader): Translation, Rotation, Scaling, Reflection
- Time-based animation using deltaTime
- Scene objects: heart, two lungs, trachea, two arms
- Creative features: mouse-triggered heartbeat with sound, exercise mode

## Code structure
| File | Purpose |
|---|---|
| Game.cs | Window, input, update and draw loop |
| Shader.cs | Loads and compiles shaders |
| Mesh.cs, Shapes.cs | Drawing helpers |
| Heart.cs, Lungs.cs, Arm.cs | Scene objects |
| Sound.cs | Generates the heartbeat sound |

## Team
| Name | Contribution |
|---|---|
| Name 1 (Leader) | Nesma Reda Aziz|
| Name 2 | Martina Ayman Safwat|


## Sources
- https://opentk.net/learn/
- https://github.com/opentk/LearnOpenTK