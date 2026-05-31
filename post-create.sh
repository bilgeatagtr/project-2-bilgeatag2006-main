#!/bin/bash

# remove unwanted VSCode extension(s)
sudo code --uninstall-extension eamodio.gitlens

# change default git config to ignore chmod changes and symbolic links
git config core.fileMode false

# change pull to alway rebase to eliminate common git error
git config pull.rebase true

# set up first-run-notice
cp .devcontainer/first-run-notice.txt /workspaces/.codespaces/shared/first-run-notice.txt

# set up dircolors and aliases for consistent terminal experience
cp .devcontainer/.dircolors ~
cp .devcontainer/.bash_aliases ~

# Verify .NET CLI is available and show version
echo "Verifying .NET CLI installation..."
dotnet --version

# Check if any .NET projects exist and restore packages
if find . -name "*.csproj" -o -name "*.sln" | grep -q .; then
    echo "Found .NET projects, running dotnet restore..."
    dotnet restore
else
    echo "No .NET projects found yet. dotnet restore will run automatically when projects are created."
fi

# Display .NET info
echo ".NET SDK version:"
dotnet --info
