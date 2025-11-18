# Libs Directory

This directory should contain the following DLL files for Unity Hot Reload to function:

## Required Files

- `0Harmony.dll` - Runtime method patching library
- `Mono.Cecil.dll` - IL manipulation library
- `Microsoft.CodeAnalysis.dll` - Roslyn compiler core
- `Microsoft.CodeAnalysis.CSharp.dll` - Roslyn C# language support

## Additional Dependencies (may be required)

- `System.Collections.Immutable.dll`
- `System.Reflection.Metadata.dll`
- `System.Runtime.CompilerServices.Unsafe.dll`

## How to Get These Files

See [Documentation/DEPENDENCIES.md](../Documentation/DEPENDENCIES.md) for detailed instructions on downloading and installing these libraries.

## Why Are These Not Included?

These libraries are not included in the repository due to:
1. License distribution requirements
2. Package size considerations
3. Version flexibility (users can choose compatible versions)

Each library is freely available from NuGet under permissive licenses (MIT/Apache 2.0).
