# QuickGL
OpenGL bindings for C# (.NET 10)

# Features
- **Native AOT compatible**: uses delegate pointers behind the scenes and no reflection
- **Static and unsafe**: no class instances required and all methods are exposed raw, with pointers
- All OpenGL **feature versions** are supported (including **GLES**), including all **extensions\***
- **Tweakable bindings generator**: no bindings are bundled, instead you generate them yourself, from the latest official GL registry, choosing which features or extensions to include (see `QGLBindingsGen/OpenGL/GLGenerator.cs`)
- **Easily handle unknown context versions**: QuickGL automatically parses and exposes the context version and available extensions, feature versions that aren't compatible will throw exceptions

*not every extension has been tested, but most should work just fine

# Bindings
No bindings are bundled in the repo, so you **must** generate them by running `QGLBindingsGen` in **Release** mode

If you want to customize which features and extensions are generated, see `QGLBindingsGen/OpenGL/GLGenerator.cs`

By default, all features are enabled with no extensions

## Windows
A batch script is provided to automate the whole process

Open either `Command Prompt` or `Powershell` in the repository and run:

```batch
.\genbindings.bat
```

## Linux
```bash
mkdir -p Bindgen
dotnet run --project QGLBindingsGen --configuration Release
dotnet build QuickGL
dotnet test
```
