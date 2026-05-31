# .NET Development Environment Setup

This repository is configured with GitHub Codespaces for C#/.NET development.

## What's Included

- **.NET 8 SDK**: Latest LTS version of .NET
- **C# Dev Kit**: Full-featured C# extension pack including:
  - C# language support
  - IntelliSense and code completion
  - Debugging capabilities
  - Project templates
- **Optimized Settings**: Pre-configured VS Code settings for C# development

## Getting Started

### 1. Launch Codespace
Click the "Code" button on GitHub and select "Create codespace on main"

### 2. Verify Setup
Once your Codespace is ready, you can verify the .NET environment by running:
```bash
dotnet --version
dotnet --info
```

Or run the provided test script:
```bash
./test-dotnet-setup.sh
```

### 3. Create a New C# Project
```bash
# Create a console application
dotnet new console -n MyApp
cd MyApp

# Build the project
dotnet build

# Run the project
dotnet run
```

### 4. Create a Class Library
```bash
# Create a class library
dotnet new classlib -n MyLibrary
cd MyLibrary

# Build the library
dotnet build
```

### 5. Running Tests
```bash
# Create a test project
dotnet new xunit -n MyApp.Tests
cd MyApp.Tests

# Run tests
dotnet test
```

## Available .NET CLI Commands

- `dotnet new` - Create new projects from templates
- `dotnet build` - Build the project
- `dotnet run` - Run the application
- `dotnet test` - Run unit tests
- `dotnet restore` - Restore NuGet packages
- `dotnet add package` - Add NuGet packages
- `dotnet publish` - Publish the application

## Environment Variables

The following environment variables are pre-configured:
- `DOTNET_CLI_TELEMETRY_OPTOUT=1` - Disables telemetry
- `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1` - Skips first-time setup messages

## Automatic Package Restoration

When the Codespace is created, it automatically runs `dotnet restore` if any .csproj or .sln files are found in the workspace.

## Troubleshooting

If you encounter issues:
1. Check that the .NET CLI is available: `dotnet --version`
2. Ensure your project files are valid: `dotnet build`
3. Restart the Codespace if extensions aren't loading properly
4. Run the test script to verify the environment: `./test-dotnet-setup.sh` 