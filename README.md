# vscode-debug-configs

A collection of VS Code configurations to seamlessly run and debug multiple .NET Web APIs simultaneously.

### Create Sample APIs
```
dotnet new webapi --use-controllers -n ApiX

dotnet new webapi --use-controllers -n ApiY

dotnet new webapi --use-controllers -n ApiZ
```

### Project Structure

```
vscode-debug-configs/
├── .vscode/
│   ├── launch.json
│   └── tasks.json
├── ApiX/
│   ├── ApiX.csproj
│   └── Program.cs
├── ApiY/
│   ├── ApiY.csproj
│   └── Program.cs
└── ApiZ/
    ├── ApiZ.csproj
    └── Program.cs
```

`CMD + Shift + D` (Mac) or `Ctrl + Shift + D` (Windows/Linux) to open the Run and Debug view.
