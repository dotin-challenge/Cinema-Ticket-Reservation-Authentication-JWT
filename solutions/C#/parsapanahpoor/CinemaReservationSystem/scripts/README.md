# Setup Scripts

This directory contains setup scripts for different platforms.

## Files

- `setup.ps1`: Windows PowerShell setup script
- `setup.sh`: Linux/Mac bash setup script

## Usage

### Windows

```powershell
.\scripts\setup.ps1
```

### Linux/Mac

```bash
chmod +x scripts/setup.sh
./scripts/setup.sh
```

These scripts will:
1. Check if .NET SDK is installed
2. Restore NuGet packages
3. Build the solution
4. Create necessary directories

