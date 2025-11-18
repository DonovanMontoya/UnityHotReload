# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2024-11-18

### Added
- Initial release of Unity Hot Reload for Unity 6
- Core hot reload functionality with runtime method patching
- Automatic file watching and change detection
- Roslyn-based incremental compilation
- Harmony-based runtime method patching
- State preservation system with IHotReloadable interface
- [HotReload] attribute for explicit opt-in
- [NoHotReload] attribute for excluding methods
- HotReloadManager for global reload events
- Editor control panel (Tools > Hot Reload > Control Panel)
- Settings system with configurable options:
  - Enable/disable hot reload
  - Auto reload on save
  - Show notifications
  - Preserve state
  - Verbose logging
  - Debounce time
- Manual reload trigger from context menu
- MonoBehaviour and ScriptableObject support
- Example scripts demonstrating usage:
  - BasicHotReload
  - StatePreservationExample
  - PlayerController
  - GameManager
- Comprehensive documentation and README
- MIT License

### Features
- Works in Unity 6 Play Mode
- Minimal performance overhead
- Smart method matching and patching
- Detailed logging options
- Editor notifications

### Known Limitations
- Cannot create new types at runtime
- Cannot add new fields to existing classes
- Constructors are not hot reloaded
- Static constructors run only once
- Serialized field changes require restart
- Editor only (not available in builds)

## [Unreleased]

### Planned Features
- Support for new field injection (experimental)
- Better error reporting and diagnostics
- Performance profiling and metrics
- Integration with Unity's Code Coverage tools
- Hot reload history and rollback
- Batch reload optimization
- Custom reload strategies
