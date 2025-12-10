# Unity Hot Reload || WIP

A powerful hot reload plugin for Unity 6 that allows you to edit code and see changes immediately without stopping the game, recompiling, and restarting.

## Features

- **Instant Code Updates**: Edit C# code and see changes immediately in Play Mode
- **No Restart Required**: Keep your game running while making code changes
- **State Preservation**: Optional callbacks to preserve object state during reload
- **MonoBehaviour Support**: Works seamlessly with Unity's MonoBehaviour and ScriptableObject
- **Smart Detection**: Automatically detects file changes and triggers reload
- **Manual Control**: Trigger reloads manually for specific files
- **Verbose Logging**: Optional detailed logging for debugging
- **Unity 6 Compatible**: Built specifically for the latest Unity 6

## Installation

### Option 1: Unity Package Manager (Git URL)

1. Open Unity 6
2. Go to `Window > Package Manager`
3. Click the `+` button in the top-left
4. Select `Add package from git URL...`
5. Enter: `https://github.com/DonovanMontoya/UnityHotReload.git`
6. Click `Add`

### Option 2: Manual Installation

1. Clone or download this repository
2. Copy the folder into your Unity project's `Packages` directory
3. Unity will automatically detect and import the package

### Required Dependencies

This package requires the following DLL files to be placed in the `Libs` folder:

- **0Harmony.dll** - For runtime method patching ([Download from NuGet](https://www.nuget.org/packages/Lib.Harmony/))
- **Mono.Cecil.dll** - For IL manipulation ([Download from NuGet](https://www.nuget.org/packages/Mono.Cecil/))
- **Microsoft.CodeAnalysis.dll** - Roslyn compiler ([Download from NuGet](https://www.nuget.org/packages/Microsoft.CodeAnalysis/))
- **Microsoft.CodeAnalysis.CSharp.dll** - Roslyn C# compiler ([Download from NuGet](https://www.nuget.org/packages/Microsoft.CodeAnalysis.CSharp/))

> **Note**: These DLLs are not included in the repository due to licensing. You must download them separately from NuGet.

## Quick Start

### Basic Usage

1. **Enable Hot Reload**
   - Go to `Tools > Hot Reload > Control Panel`
   - Check "Enable Hot Reload"

2. **Enter Play Mode**
   - Press Play in Unity Editor

3. **Edit Your Code**
   - Make changes to any C# file
   - Save the file
   - Changes will be automatically applied!

### Using Attributes

Mark classes for hot reload with the `[HotReload]` attribute:

```csharp
using UnityEngine;
using UnityHotReload;

[HotReload]
public class MyGameScript : MonoBehaviour
{
    void Update()
    {
        // Edit this code while playing!
        Debug.Log("Hot reload is working!");
    }
}
```

Exclude specific methods from hot reload:

```csharp
[HotReload]
public class PlayerController : MonoBehaviour
{
    [NoHotReload]
    void Awake()
    {
        // This method won't be hot reloaded
    }

    void Update()
    {
        // This method will be hot reloaded
    }
}
```

### State Preservation

Implement `IHotReloadable` to preserve state during reload:

```csharp
using UnityEngine;
using UnityHotReload;

[HotReload]
public class Player : MonoBehaviour, IHotReloadable
{
    private int health = 100;
    private int savedHealth;

    public void OnBeforeHotReload()
    {
        // Save state before reload
        savedHealth = health;
        Debug.Log($"Saving health: {health}");
    }

    public void OnAfterHotReload()
    {
        // Restore state after reload
        health = savedHealth;
        Debug.Log($"Restored health: {health}");
    }

    void Update()
    {
        // Your game code here
        if (Input.GetKeyDown(KeyCode.Space))
        {
            health -= 10;
            Debug.Log($"Health: {health}");
        }
    }
}
```

### Register for Reload Events

You can also register callbacks without implementing the interface:

```csharp
using UnityEngine;
using UnityHotReload;

public class GameManager : MonoBehaviour
{
    void OnEnable()
    {
        HotReloadManager.OnBeforeReload += HandleBeforeReload;
        HotReloadManager.OnAfterReload += HandleAfterReload;
    }

    void OnDisable()
    {
        HotReloadManager.OnBeforeReload -= HandleBeforeReload;
        HotReloadManager.OnAfterReload -= HandleAfterReload;
    }

    void HandleBeforeReload()
    {
        Debug.Log("About to hot reload...");
    }

    void HandleAfterReload()
    {
        Debug.Log("Hot reload complete!");
    }
}
```

## Settings

Access settings from `Tools > Hot Reload > Control Panel`:

- **Enable Hot Reload**: Master switch for hot reload functionality
- **Auto Reload on Save**: Automatically reload when files are saved
- **Show Notifications**: Display notifications when hot reload completes
- **Preserve State**: Call OnBeforeHotReload/OnAfterHotReload callbacks
- **Verbose Logging**: Enable detailed logging for debugging
- **Debounce Time**: Wait time after file changes before reloading (default: 0.5s)

## Manual Reload

You can manually trigger a reload for specific files:

1. Select one or more C# files in the Project window
2. Right-click and select `Hot Reload > Reload Selected Files`

## How It Works

1. **File Watching**: Monitors your project's C# files for changes
2. **Incremental Compilation**: Uses Roslyn to compile only changed files
3. **Runtime Patching**: Uses Harmony to patch methods at runtime
4. **State Preservation**: Optional callbacks to save/restore state

## Limitations

- **New Classes**: Cannot create entirely new types at runtime (Unity limitation)
- **New Fields**: Cannot add new fields to existing classes
- **Constructor Changes**: Constructors are not hot reloaded
- **Static Constructors**: Static constructors run only once
- **Serialized Fields**: Changes to serialized fields require a restart

## Compatibility

- **Unity Version**: Unity 6 (6000.0+)
- **Scripting Backend**: Both Mono and IL2CPP supported in Editor
- **Platforms**: Editor only (not available in builds)
- **.NET**: .NET Standard 2.1 / .NET Framework 4.7.1

## Performance

Hot reload is designed to be lightweight:

- File watching has minimal overhead
- Compilation is incremental and happens in the background
- Method patching is nearly instantaneous
- No performance impact when disabled

## Troubleshooting

### Hot Reload Not Working

1. Check that Hot Reload is enabled in the Control Panel
2. Ensure you're in Play Mode
3. Check the Console for error messages
4. Enable "Verbose Logging" in settings

### Compilation Errors

- Check that all required DLLs are in the `Libs` folder
- Ensure your code compiles in Unity normally
- Check Console for specific error messages

### State Not Preserved

- Implement `IHotReloadable` interface
- Enable "Preserve State" in settings
- Use `OnBeforeHotReload`/`OnAfterHotReload` callbacks

## License

MIT License - See LICENSE file for details

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Support

- **Issues**: [GitHub Issues](https://github.com/DonovanMontoya/UnityHotReload/issues)
- **Discussions**: [GitHub Discussions](https://github.com/DonovanMontoya/UnityHotReload/discussions)

## Credits

Built with:
- [Harmony](https://github.com/pardeike/Harmony) - Runtime method patching
- [Roslyn](https://github.com/dotnet/roslyn) - C# compilation
- [Mono.Cecil](https://github.com/jbevain/cecil) - IL manipulation

## Changelog

### Version 1.0.0
- Initial release
- Full Unity 6 support
- MonoBehaviour and ScriptableObject support
- State preservation system
- Editor UI and controls
- Automatic file watching
- Manual reload triggers
