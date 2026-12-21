<h1 align="center">
    <a href="#"><img align="center" src="assets/logo_full.png"></a>
</h1>
<div align="center">
Lumi2D is a 2D game framework made for and coded in C# and .NET 10 named after my dog, Lumi. Currently, only rendering with OpenGL 3.3, input and audio are added, but, an (optional) asset pipeline, (optional) scene and actor system, and other rendering APIs such as OpenGL ES 3.0 will be added in the future.
</div>

<div align="center">

[![NuGet Version](https://img.shields.io/nuget/v/LerpMcGerk.Lumi2D)](https://nuget.org/packages/LerpMcGerk.Lumi2D)
[![Join the Discord](https://img.shields.io/badge/chat%20on-discord-7289DA)](https://discord.gg/5d7xxjEdpP)

</div>

<div>
<h1 align="center">Lumi2D Features</h1>

- Batched sprite rendering via SpriteBatch
- Sprite Font, SDF and MSDF rendering
- Direct Access to the OpenGL API to create lower level rendering code directly (note: this will be eventually replaced with a Lumi2D rendering api)
- Custom cursor images
- Cross-platform windowing via GLFW
- Mouse Input
- Keyboard Input
- Static and streamed audio clips
- Audio input
- Logging

**New in 0.3.0**

- Logging
- Static and streamed audio clips
- Audio input

**Next To Come**

- Lightweight physics
- Actor-component + scene system
- Asset pipeline
- Extra built-in tools for drawing sprites
- And more!
</div>

<div>
<h1 align="center">Build from Source</h1>

**Requirements**

- .NET 10 SDK
- Some IDE (ex: Visual Studio 2026 version 18.0 or newer, Rider 2025.3 or newer, etc.)

**Instructions**
- Download or clone the repository
- Run the command `dotnet build Lumi2D.sln Release` within the root folder of the repository
- Use the built assemblies.
  - Make sure you add the following dependencies to your project. (Silk.Net: Input, OpenGL, & Windowing, Misc: StbImageSharp & StbImageWriteSharp)
  - If you desire a NuGet package instead run `dotnet pack -c Release` instead.
</div>

<div>
<h1 align="center">Contributing</h1>

1. [Fork Lumi2D](https://github.com/DarkTerraYT/Lumi2D/fork/)
2. Add an empty commit to a new branch and start working! `git commit --allow-empty -m "Start of <thing>"`
3. If you'd like, create a pull request right away (as a draft pull request)
4. As you work create small incremental commits with descriptive enough messages
5. When you are done create a pull request, or if you created a draft pull request mark it as complete and mention me.
</div>

<div>
<h1 align="center">Licensing</h1>
The Lumi2D project is under the very unrestrictive zlib license and all depedencies are under an MIT/zlib/X11 license, except for OpenAL Soft, which uses an LGPL-2.0 license. The ExampleGame project is under the MIT license
</div>