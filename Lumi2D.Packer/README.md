<h1 align="center">
    <a href="#"><img align="center" src="https://raw.githubusercontent.com/DarkTerraYT/Lumi2D/refs/heads/master/assets/logo_full.png"></a>
</h1>
<div align="center">
Lumi2D is a 2D game framework made for and coded in C# and .NET 10 named after my dog, Lumi. Currently, only rendering with OpenGL 3.3, input and audio are added, but, an (optional) asset pipeline, (optional) scene and actor system, and other rendering APIs such as OpenGL ES 3.0 will be added in the future.
</div>

<div align="center">

[![NuGet Version](https://img.shields.io/nuget/v/LerpMcGerk.Lumi2D)](https://nuget.org/packages/LerpMcGerk.Lumi2D)
[![Join the Discord](https://img.shields.io/badge/chat%20on-discord-7289DA)](https://discord.gg/5d7xxjEdpP)

</div>

<div>
<h1 align="center">Lumi2D Packer</h1>
This package is a dotnet tool to package files into Lumi2D's resource package file type, .l2dp. You can read about the file format here: https://github.com/DarkTerraYT/Lumi2D/wiki/.l2dp-File-Format

To use this tool call `lumi2dpacker` in a command line. `lumi2dpacker` has these arguments:

Mandatory arguments:
`--out`: Sets the output file. If the file is in a directory that doesn't exist, the directory is created, if the file already exists it is overwritten.

These commands add new items:
**If none of these are called, then the packer will simply add no files.**

`--directory`: Adds a directory to the packer. This supports .net search patterns (* and ?), if these search patterns are excluded then every file is added. Files are added recursively by default. Add `--no_recurse` after this argument to stop it from doing so, i.e. `--directory my_dir --no_recurse`

`--file`: Adds a single file to the packer, i.e. `--file path/to/file.ext`

These commands change behavior:
**These can be placed before or after the paths, just always after the original argument**

`--alias`: Creates an alias to the file/directory. If this is called after `--file` then it will add the file with the alias name. If this is added after `--directory` it will replace the directory with that name. This may cause conflicts, so use with caution. Examples: `--file my_text.txt --alias my_text` will add the file as `my_text` instead of `my_text.txt`, for directories: `--directory my_dir --alias dir` will add the added files as `dir/file_name` instead of `my_dir/file_name`. Unlike `--compress` or `--no_recurse` this must go after the path

`--no_recurse`: Stops a directory from adding recursively, has no effect on files. Example: `--directory my_dir  --no_recurse` will only add files within `my_dir` and not any directories under it

`--compress`: Whether or not to use DEFLATE compression for each added file. Examples: `--file my_text.txt --compress` will add `my_text.txt` to the package as a compressed file and `--directory my_dir --compress` will compress every added file from that directory as a compressed file

Misc commands:
`--help`: prints everything you're reading now about these arguments.

Example usage:

`lumi2dpacker --out assets.l2dp --directory res/textures/*.png --alias textures --file res/click.wav --alias click.wav`

Example csproj usage (globally installed):

```xml
<Target Name="Pack Resources" AfterTargets="Build">
	<Exec Command="lumi2dpacker --out &quot;$(ProjectDir)assets.l2dp&quot; --directory res/textures/*.png --alias textures --file res/click.wav --alias click.wav"/>
</Target>
```

Example csproj usage (PackageReference):
```xml
<ItemGroup>
	<PackageReference Include="LerpMcGerk.Lumi2D.Packer" Version="1.0.0" GeneratePathProperty="true" PrivateAssets="all"/>
</ItemGroup>

<PropertyGroup>
	<Lumi2dPacker>$(PkgLerpMcGerk_Lumi2D_Packer)\tools\net10.0\any\MyCliTool.dll</Lumi2DPacker>
</PropertyGroup>

<Target Name="Pack Resources" AfterTargets="Build">
	<Exec Command="dotnet &quot;$(Lumi2dPacker)&quot; --out &quot;$(ProjectDir)assets.l2dp&quot; --directory res/textures/*.png --alias textures --file res/click.wav --alias click.wav"/>
</Target>
```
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
- Lumi2D Package Files (l2dp), generate these using Lumi2D.Packer
- Asset Pipeline (supporting both Lumi2D Package files and normal files)

**New in 0.4.0**

- Lumi2D Package Files (l2dp), generate these using Lumi2D.Packer
- Asset Pipeline (supporting both Lumi2D Package files and normal files)

**Next To Come**

- Lightweight physics
- Actor-component + scene system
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