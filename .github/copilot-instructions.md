<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->
- [x] Verify that the copilot-instructions.md file in the .github directory is created.

- [x] Clarify Project Requirements
	Project Type: .NET MCP Server
	Language: C#
	Framework: .NET 8.0
	Purpose: Monitor git changes and provide funny deployment messages using shouldideploy.today API
	Features: 
	- Check git status for uncommitted changes
	- Call shouldideploy.today API with timezone support
	- Provide funny deployment advice based on current date/time

- [x] Scaffold the Project

- [x] Customize the Project

- [ ] Install Required Extensions

- [x] Compile the Project

- [ ] Create and Run Task

- [ ] Launch the Project

- [x] Ensure Documentation is Complete

## Project Summary

This is a Model Context Protocol (MCP) server that provides deployment decision assistance by:
1. Evaluating the current date and time based on timezone
2. Applying the same logic as shouldideploy.today but entirely offline
3. Providing humorous deployment recommendations in Spanish

## Key Components

- **DeploymentAdviseTool.cs**: Local implementation of deployment decision logic with Spanish messages
- **Program.cs**: MCP server setup with stdio transport

## Tools Exposed

1. `GetDeploymentAdvice` - Get funny deployment advice in Spanish based on date/time (works offline)

## Logic Implementation

The tool evaluates:
- **Day of week**: Fridays are not recommended
- **Time of day**: After 4 PM is risky
- **Weekends**: Go home!
- **Holidays**: Christmas Eve, Christmas, New Year
- **Special days**: Friday the 13th

All messages are in Spanish and inspired by the original [baires/shouldideploy](https://github.com/baires/shouldideploy) repository.

## Building and Running

```bash
# Build
dotnet build ShouldIDeployMCP.csproj

# Run
dotnet run --project ShouldIDeployMCP.csproj
```

## Configuration for MCP Clients

See README.md for detailed configuration instructions for Claude Desktop and VS Code.
