# Development Environment Setup

This guide will help you set up a complete development environment for C# programming using Visual Studio Code, Git, and the .NET SDK. Follow the instructions for your operating system.

## Prerequisites Overview

You'll need to install three main tools:
1. **Visual Studio Code** - Code editor with built-in terminal
2. **Git** - Version control system
3. **.NET 9 SDK** - Development platform for C#

## Windows Installation

### 1. Install Visual Studio Code

1. Visit [https://code.visualstudio.com/](https://code.visualstudio.com/)
2. Click **Download for Windows**
3. Run the downloaded installer (`VSCodeUserSetup-{version}.exe`)
4. Follow the installation wizard:
   - Accept the license agreement
   - Choose installation location (default is fine)
   - **Important**: Check "Add to PATH" option
   - Check "Create a desktop icon" if desired
   - Click Install

### 2. Install Git

1. Visit [https://git-scm.com/download/win](https://git-scm.com/download/win)
2. Download the latest version for Windows
3. Run the installer (`Git-{version}-64-bit.exe`)
4. Follow the installation wizard:
   - Use default settings for most options
   - **Important**: Choose "Git from the command line and also from 3rd-party software"
   - Choose "Use Visual Studio Code as Git's default editor"
   - Use default branch name "main"
   - Complete the installation

### 3. Install .NET 9 SDK

1. Visit [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
2. Click **Download .NET 9.0**
3. Under ".NET 9.0", click **Download x64** for the SDK (not Runtime)
4. Run the downloaded installer (`dotnet-sdk-9.0.x-win-x64.exe`)
5. Follow the installation wizard (default settings are fine)

## macOS Installation

### 1. Install Visual Studio Code

1. Visit [https://code.visualstudio.com/](https://code.visualstudio.com/)
2. Click **Download for Mac**
3. Open the downloaded file (`VSCode-darwin-universal.zip`)
4. Drag **Visual Studio Code** to your **Applications** folder
5. Open Visual Studio Code from Applications
6. If prompted about security, go to System Preferences > Security & Privacy and click "Open Anyway"

### 2. Install Git

**Option A: Using Homebrew (Recommended)**
1. First install Homebrew if you don't have it. Open Terminal and run:
   ```bash
   /bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
   ```
2. Install Git using Homebrew:
   ```bash
   brew install git
   ```

**Option B: Download Installer**
1. Visit [https://git-scm.com/download/mac](https://git-scm.com/download/mac)
2. Download the latest version
3. Open the downloaded `.dmg` file
4. Run the installer and follow the instructions

### 3. Install .NET 9 SDK

1. Visit [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
2. Click **Download .NET 9.0**
3. Under ".NET 9.0", click **Download x64** for the SDK (not Runtime)
4. Open the downloaded file (`dotnet-sdk-9.0.x-osx-x64.pkg`)
5. Follow the installation wizard (default settings are fine)

## Verify Installation

After installing all three tools, verify they're working correctly:

### 1. Open Visual Studio Code
- **Windows**: Search for "Visual Studio Code" in the Start menu
- **macOS**: Open from Applications folder or Spotlight search

### 2. Open the Built-in Terminal in VS Code
1. In Visual Studio Code, go to **View** > **Terminal** (or press `Ctrl+`` on Windows, `Cmd+`` on Mac)
2. A terminal panel will appear at the bottom of the VS Code window

### 3. Verify Git Installation
In the VS Code terminal, run:
```bash
git --version
```
**What this command does**: `git --version` asks Git to display its current version number. This confirms that Git is properly installed and accessible from the command line.

You should see something like: `git version 2.x.x`

### 4. Verify .NET Installation
In the VS Code terminal, run:
```bash
dotnet --version
```
**What this command does**: `dotnet --version` asks the .NET SDK to display its current version number. This confirms that the .NET development platform is properly installed and ready to create and run C# programs.

You should see something like: `9.0.xxx`

## Creating and Running Your First Project

Now let's create a simple C# project to test everything is working:

### 1. Create a Project Folder
In the VS Code terminal, run these commands:
```bash
mkdir my-first-csharp-project
cd my-first-csharp-project
```

**Command explanations**:
- `mkdir my-first-csharp-project` - **mkdir** stands for "make directory" (create folder). This creates a new folder called "my-first-csharp-project" in your current location.
- `cd my-first-csharp-project` - **cd** stands for "change directory" (move to folder). This moves your terminal's current location into the folder you just created.

#### Understanding Folder Navigation
When working with the command line, you're always "inside" a specific folder (called your "current directory"). Here are the key navigation concepts:

- **`.`** (single dot) = Current folder
- **`..`** (double dot) = Parent folder (one level up)
- **`./`** = Inside the current folder
- **`../`** = Go up one level, then into that folder

**Navigation examples**:
- `cd ..` - Go up one level (to the parent folder)
- `cd ../other-folder` - Go up one level, then into "other-folder"
- `cd ./subfolder` - Go into "subfolder" (inside current folder)
- `cd ~` - Go to your home directory (Mac/Linux)
- `cd` - Go to your home directory (Windows)

### 2. Create a New .NET Console Application
When your terminal is in the project folder, run:
```bash
dotnet new console
```

**What this command does**: `dotnet new console` tells the .NET SDK to create a new console application project in the current folder. The `console` part specifies we want a command-line program (as opposed to a web app or other types). This command automatically creates:
- `Program.cs` - The main C# source code file with a basic "Hello World" program
- `my-first-csharp-project.csproj` - The project configuration file that tells .NET how to build your program

### 3. Open the Project in VS Code
In the terminal, run:
```bash
code .
```

**What this command does**: `code .` tells Visual Studio Code to open the current folder (remember, `.` means "current folder"). This opens your entire project folder in VS Code so you can see all the files and edit them. The `code` command only works because we installed VS Code with the "Add to PATH" option, which makes the `code` command available in the terminal.

### 4. Explore the Generated Files
You should see:
- `Program.cs` - The main C# source file
- `my-first-csharp-project.csproj` - The project configuration file

### 5. Edit the Program
1. Click on `Program.cs` to open it in the editor
2. You'll see the default "Hello World" code:
   ```csharp
   Console.WriteLine("Hello, World!");
   ```
3. Change it to something else, like:
   ```csharp
   Console.WriteLine("Hello from my first C# program!");
   ```
4. Save the file (`Ctrl+S` on Windows, `Cmd+S` on Mac)

### 6. Run the Program
In the VS Code terminal (make sure you're in the project folder), run:
```bash
dotnet run
```

**What this command does**: `dotnet run` does two things:
1. **Builds** your program - Compiles your C# code into an executable program
2. **Runs** your program - Immediately executes the compiled program

This is the command you'll use most often during development because it lets you quickly test your code changes. You should see your message printed to the terminal.

### 7. Build the Program (Optional)
To check if your code compiles without running it:
```bash
dotnet build
```

**What this command does**: `dotnet build` compiles your C# code to check for errors, but doesn't run the program. This is useful when you want to:
- Check if your code has any syntax errors or compilation problems
- Prepare your program for distribution without running it
- Verify everything compiles correctly before committing your changes

The difference between `dotnet build` and `dotnet run`:
- `dotnet build` = Compile only (check for errors)
- `dotnet run` = Compile + Run (build and execute immediately)

## Using Visual Studio Code Terminal

### Opening the Terminal
- **Menu**: View > Terminal
- **Keyboard Shortcut**: 
  - Windows: `Ctrl+`` (backtick)
  - Mac: `Cmd+`` (backtick)

### Terminal Tips
- The terminal opens in your current project folder
- You can have multiple terminal tabs open
- **Stop a running program**: Use `Ctrl+C` (`Cmd+C` on Mac) - This sends an "interrupt" signal to stop whatever command is currently running
- **Repeat previous commands**: Use the up arrow key to cycle through commands you've run before
- **Clear the terminal**: Type `cls` (Windows) or `clear` (Mac) to clear all the text from your terminal screen

#### Useful Terminal Commands Summary
- **`mkdir foldername`** - Create a new folder
- **`cd foldername`** - Move into a folder  
- **`cd ..`** - Go up one level (to parent folder)
- **`ls`** (Mac) or **`dir`** (Windows) - List files and folders in current directory
- **`pwd`** (Mac) or **`cd`** (Windows) - Show current directory path

## Common Issues and Solutions

### Git Not Found
**Problem**: Terminal says `git: command not found`
**Solution**: 
- Restart VS Code completely
- On Windows, make sure you selected "Add to PATH" during Git installation
- On Mac, try installing via Homebrew

### .NET Not Found
**Problem**: Terminal says `dotnet: command not found`
**Solution**:
- Restart VS Code completely
- Verify you installed the SDK (not just Runtime)
- On Mac, you might need to restart your computer

### Permission Issues (Mac)
**Problem**: "Cannot be opened because the developer cannot be verified"
**Solution**: Go to System Preferences > Security & Privacy > General, and click "Open Anyway"

## Next Steps

Once your environment is set up:
1. You're ready to work on lab assignments
2. Practice creating and running simple C# programs
3. Learn to use Git for version control with your projects
4. Explore VS Code extensions for C# development (VS Code will likely suggest the C# extension)

## Getting Help

If you encounter issues:
1. Check the error message carefully
2. Try restarting VS Code
3. Verify each tool works individually using the verification commands
4. Ask for help in class or office hours with specific error messages
