# Dependencies Setup Guide

Unity Hot Reload requires several third-party libraries to function. This guide will help you download and install them.

## Required Libraries

### 1. Harmony (0Harmony.dll)

**Purpose**: Runtime method patching using IL manipulation

**Download**:
1. Go to [Lib.Harmony NuGet Package](https://www.nuget.org/packages/Lib.Harmony/)
2. Click "Download package" on the right side
3. Rename the `.nupkg` file to `.zip`
4. Extract the archive
5. Find `lib/netstandard2.0/0Harmony.dll`
6. Copy it to `Packages/com.donovan.unityhotreload/Libs/`

**Version**: 2.3.0 or higher recommended

### 2. Mono.Cecil (Mono.Cecil.dll)

**Purpose**: IL reading and manipulation

**Download**:
1. Go to [Mono.Cecil NuGet Package](https://www.nuget.org/packages/Mono.Cecil/)
2. Click "Download package"
3. Rename to `.zip` and extract
4. Find `lib/netstandard2.0/Mono.Cecil.dll`
5. Copy it to `Packages/com.donovan.unityhotreload/Libs/`

**Version**: 0.11.5 or higher recommended

### 3. Microsoft.CodeAnalysis (Microsoft.CodeAnalysis.dll)

**Purpose**: Core Roslyn compiler infrastructure

**Download**:
1. Go to [Microsoft.CodeAnalysis NuGet Package](https://www.nuget.org/packages/Microsoft.CodeAnalysis/)
2. Click "Download package"
3. Rename to `.zip` and extract
4. Find `lib/netstandard2.0/Microsoft.CodeAnalysis.dll`
5. Copy it to `Packages/com.donovan.unityhotreload/Libs/`

**Version**: 4.0.0 or higher recommended

**Additional Dependencies**: This package may require additional DLLs:
- System.Collections.Immutable.dll
- System.Reflection.Metadata.dll
- System.Runtime.CompilerServices.Unsafe.dll

Copy these from the same NuGet package if needed.

### 4. Microsoft.CodeAnalysis.CSharp (Microsoft.CodeAnalysis.CSharp.dll)

**Purpose**: C# language support for Roslyn

**Download**:
1. Go to [Microsoft.CodeAnalysis.CSharp NuGet Package](https://www.nuget.org/packages/Microsoft.CodeAnalysis.CSharp/)
2. Click "Download package"
3. Rename to `.zip` and extract
4. Find `lib/netstandard2.0/Microsoft.CodeAnalysis.CSharp.dll`
5. Copy it to `Packages/com.donovan.unityhotreload/Libs/`

**Version**: 4.0.0 or higher (must match Microsoft.CodeAnalysis version)

## Quick Setup Script (Windows PowerShell)

```powershell
# Create Libs directory
New-Item -ItemType Directory -Force -Path "Packages/com.donovan.unityhotreload/Libs"

# Define package URLs
$packages = @{
    "Lib.Harmony" = "https://www.nuget.org/api/v2/package/Lib.Harmony/2.3.0"
    "Mono.Cecil" = "https://www.nuget.org/api/v2/package/Mono.Cecil/0.11.5"
    "Microsoft.CodeAnalysis" = "https://www.nuget.org/api/v2/package/Microsoft.CodeAnalysis/4.0.1"
    "Microsoft.CodeAnalysis.CSharp" = "https://www.nuget.org/api/v2/package/Microsoft.CodeAnalysis.CSharp/4.0.1"
}

# Download and extract (requires manual extraction)
foreach ($package in $packages.GetEnumerator()) {
    Write-Host "Download $($package.Key) from:"
    Write-Host $package.Value
}
```

## Quick Setup Script (macOS/Linux)

```bash
#!/bin/bash

# Create Libs directory
mkdir -p Packages/com.donovan.unityhotreload/Libs
cd Packages/com.donovan.unityhotreload/Libs

# Download packages (requires curl and unzip)
curl -L https://www.nuget.org/api/v2/package/Lib.Harmony/2.3.0 -o harmony.zip
curl -L https://www.nuget.org/api/v2/package/Mono.Cecil/0.11.5 -o cecil.zip
curl -L https://www.nuget.org/api/v2/package/Microsoft.CodeAnalysis/4.0.1 -o roslyn.zip
curl -L https://www.nuget.org/api/v2/package/Microsoft.CodeAnalysis.CSharp/4.0.1 -o roslyn-csharp.zip

# Extract DLLs
unzip -j harmony.zip "lib/netstandard2.0/0Harmony.dll"
unzip -j cecil.zip "lib/netstandard2.0/Mono.Cecil.dll"
unzip -j roslyn.zip "lib/netstandard2.0/*.dll"
unzip -j roslyn-csharp.zip "lib/netstandard2.0/Microsoft.CodeAnalysis.CSharp.dll"

# Clean up
rm *.zip

echo "Dependencies installed!"
```

## Folder Structure

After setup, your `Libs` folder should look like this:

```
Packages/com.donovan.unityhotreload/
├── Libs/
│   ├── 0Harmony.dll
│   ├── Mono.Cecil.dll
│   ├── Microsoft.CodeAnalysis.dll
│   ├── Microsoft.CodeAnalysis.CSharp.dll
│   ├── System.Collections.Immutable.dll
│   ├── System.Reflection.Metadata.dll
│   └── System.Runtime.CompilerServices.Unsafe.dll
├── Runtime/
├── Editor/
└── package.json
```

## Troubleshooting

### "FileNotFoundException: Could not load file or assembly '0Harmony'"

- Ensure `0Harmony.dll` is in the `Libs` folder
- Check that the .asmdef file references it correctly
- Restart Unity Editor

### "FileNotFoundException: Could not load file or assembly 'Microsoft.CodeAnalysis'"

- Ensure all Roslyn DLLs are present
- Check for additional dependencies (System.Collections.Immutable, etc.)
- Verify versions are compatible (use same version for all Microsoft.CodeAnalysis packages)

### Version Conflicts

- Use .NET Standard 2.0 versions of all libraries
- Ensure Microsoft.CodeAnalysis and Microsoft.CodeAnalysis.CSharp have matching versions
- Check Unity's console for specific version requirements

## License Compliance

All dependencies are distributed under permissive licenses:

- **Harmony**: MIT License
- **Mono.Cecil**: MIT License
- **Microsoft.CodeAnalysis**: Apache License 2.0

Ensure you comply with their respective licenses when distributing your project.

## Alternative: Use NuGet for Unity

If you have [NuGet for Unity](https://github.com/GlitchEnzo/NuGetForUnity) installed:

1. Open `Window > NuGet > Manage NuGet Packages`
2. Search and install:
   - Lib.Harmony (>= 2.3.0)
   - Mono.Cecil (>= 0.11.5)
   - Microsoft.CodeAnalysis (>= 4.0.0)
   - Microsoft.CodeAnalysis.CSharp (>= 4.0.0)

This will automatically handle dependency resolution.
