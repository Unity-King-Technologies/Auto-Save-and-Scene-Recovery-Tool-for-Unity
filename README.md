# Auto-Save & Scene Recovery Tool for Unity

A robust Unity Editor extension that **automatically saves scenes and project state at configurable intervals**, maintains **multiple recovery versions**, and provides a **dedicated recovery interface** to restore work after crashes, freezes, or accidental closures.

Built to solve one of the most painful and universal problems in game development: **lost work due to unsaved changes**.

---

## Overview

Every Unity developer has faced this scenario:

> Unity crashes.  
> Last manual save was an hour ago.  
> All progress — gone.

While Unity offers limited autosave and cloud-based solutions, they are:
- Not always configurable
- Not versioned in a developer-friendly way
- Not easily recoverable inside the Editor

**Auto-Save & Scene Recovery Tool** provides a **local, fast, configurable, and versioned autosave system**, fully integrated into the Unity Editor.

---

## Problem Statement

### Common Issues
- Forgetting to manually save scenes
- Editor crashes due to scripts, shaders, or memory issues
- Power outages or forced restarts
- Accidental scene overwrites
- No easy rollback to earlier working versions

These problems are especially costly during:
- Level design
- Scene composition
- Lighting and environment work
- Long uninterrupted editing sessions

---

## Solution

A **silent background autosave system** that:
- Periodically saves open scenes and project assets
- Stores multiple historical versions
- Allows easy recovery through an Editor window
- Works entirely offline with zero runtime impact

---

## Key Features

### Configurable Auto-Save
- User-defined save interval (e.g. every 2, 5, 10 minutes)
- Toggle auto-save on/off
- Per-project settings

### Versioned Scene Backups
- Keeps last **N versions** per scene (configurable)
- Automatic cleanup of older backups
- Timestamped versions for clarity

### Hidden Backup Storage
- Backups stored in a hidden project folder
- Clean workspace with no clutter
- Safe from accidental deletion

### Scene Recovery Window
- Dedicated Editor Window to:
  - View autosaved versions
  - Preview metadata (time, scene name)
  - Restore with a single click

### Crash-Friendly Design
- Autosaves persist even if Unity crashes
- Recovery available on next Editor launch
- Optional crash-detection prompt

### Multi-Scene Support
- Supports:
  - Single-scene workflows
  - Multi-scene editing
  - Additive scene setups

---

## Use Cases

### Game Developers
- Never lose level or gameplay setup progress
- Safe iteration during experimental coding

### Level & Environment Artists
- Confidence to work longer without manual saves
- Easy rollback when visual experiments go wrong

### Technical Artists & R&D
- Protection during shader or editor experimentation
- Reduced fear of crashes during complex setups

### Teams & Studios
- Consistent autosave behavior across machines
- Reduced productivity loss from crashes

---

## Technical Architecture

### Folder Structure
```

Editor/
├── AutoSaveManager.cs
├── SceneBackupService.cs
├── RecoveryWindow.cs
├── AutoSaveSettings.cs
└── Utilities/
├── BackupCleaner.cs
└── TimeUtils.cs

```

### Core Systems

#### AutoSave Manager
- Uses `EditorApplication.update`
- Time-based execution
- Lightweight and non-blocking

#### Scene Backup Service
- Saves active scenes using `EditorSceneManager`
- Copies serialized scene data
- Handles version naming and indexing

#### Backup Retention System
- Keeps configurable number of backups
- Automatically deletes oldest versions
- Prevents storage bloat

#### Recovery Interface
- Custom `EditorWindow`
- Lists available backups
- Safe restore with confirmation prompts

---

## Installation

### Manual Installation
1. Clone or download the repository
2. Place it in your project:
```

Assets/Editor/AutoSaveRecovery/

```
3. Open Unity
4. Access the tool via:
```

Tools → Auto-Save & Scene Recovery

```

---

## Performance & Safety

- Editor-only execution (no runtime overhead)
- Minimal disk I/O (interval-based)
- Unity Undo system respected
- Safe restore workflow to prevent accidental overwrites

### Performance Considerations
- Auto-save operations use disk I/O and may cause brief stutters during saves
- Disable auto-save temporarily if experiencing performance issues during critical work
- The system is interval-based and non-blocking, but large scenes may take longer to backup

### Limitations
- Only backs up the active open scene; does not backup prefabs, materials, or other assets directly
- Backups are limited by available disk space
- This tool cannot recover work lost before it was enabled

### Use at Your Own Risk
- This tool is provided **AS-IS** with no warranties
- The developers are **not responsible** for lost work, corrupted saves, or data loss
- Use this tool at your own discretion
- **Test thoroughly** before relying on it for critical projects

### Best Practices
1. Use this tool **alongside version control**, not as a replacement
2. Keep manual backups of important milestones
3. Regularly verify backups are being created (check the backup folder)
4. Monitor your disk space to ensure backups can be stored
5. Document your scene recovery process
6. Test restores periodically to ensure they work correctly
---

## Compatibility

- Unity 2020 LTS and above
- Built-in Render Pipeline
- URP / HDRP compatible
- Works with version control systems (Git, Perforce)

---

## 🤝 Contributing

Contributions are welcome:
- Feature improvements
- Performance optimizations
- UI/UX enhancements
- Bug fixes and tests

Fork the repo and submit a pull request with clear documentation.

---

## License

MIT License  
Free for personal and commercial use.

---

## Why This Tool Matters

This tool exists because **every developer has lost work at least once**.  
Its purpose is simple:

> *Protect your time, your effort, and your creativity.*

---

## Support & Feedback

For issues, suggestions, or feature requests, please open an issue in the repository.

Happy (and safe) developing

