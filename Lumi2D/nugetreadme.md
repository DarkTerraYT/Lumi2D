![Lumi2D Logo](https://raw.githubusercontent.com/DarkTerraYT/Lumi2D/refs/heads/master/assets/logo_full.png)

Lumi2D is a 2D game framework made for and coded in C# and .NET 10 named after my dog, Lumi. Currently, only rendering with OpenGL 3.3, input and audio are added, but, an (optional) asset pipeline, (optional) scene and actor system, and other rendering APIs such as OpenGL ES 3.0 will be added in the future.

[![Join the Discord](https://img.shields.io/badge/chat%20on-discord-7289DA)](https://discord.gg/5d7xxjEdpP)
[![Our Github Repo](https://img.shields.io/badge/github-repo-blue?logo=github)](https://github.com/DarkTerraYT/Lumi2D)

# Lumi2D Features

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
- Lumi2D Package Files (l2dp), generate these using Lumi2D.Packer
- Asset Pipeline (supporting both Lumi2D Package files and normal files)

**New in 0.4.0**

- Lumi2D Package Files (l2dp), generate these using Lumi2D.Packer
- Asset Pipeline (supporting both Lumi2D Package files and normal files)

**Next To Come**

- Lightweight physics
- Actor-component + scene system
- Asset pipeline
- Extra built-in tools for drawing sprites
- And more!

# Contributing

1. [Fork Lumi2D](https://github.com/DarkTerraYT/Lumi2D/fork/)
2. Add an empty commit to a new branch and start working! `git commit --allow-empty -m "Start of <thing>"`
3. If you'd like, create a pull request right away (as a draft pull request)
4. As you work create small incremental commits with descriptive enough messages
5. When you are done create a pull request, or if you created a draft pull request mark it as complete and mention me.

# Licensing

The Lumi2D project is under the very unrestrictive zlib license and all depedencies are under an MIT/zlib/X11 license, except for OpenAL Soft, which uses an LGPL-2.0 license. The ExampleGame project is under the MIT license