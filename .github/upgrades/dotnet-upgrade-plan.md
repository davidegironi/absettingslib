# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade ABSettingsClient\ABSettingsClient.csproj.
4. Upgrade ABSettingsClient.Test\ABSettingsClient.Test.csproj.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Project upgrade details

#### ABSettingsClient\ABSettingsClient.csproj modifications

Project properties changes:
- Current target frameworks are `net472;netcoreapp3.1;net8.0`, matching the requested target frameworks.
- The analysis recommends `net472;netcoreapp3.1;net8.0;net8.0`; this repeats `net8.0`. Review/correct this recommendation before execution to retain the requested unique framework list.

#### ABSettingsClient.Test\ABSettingsClient.Test.csproj modifications

Project properties changes:
- Current target frameworks are `net472;netcoreapp3.1;net8.0`, matching the requested target frameworks.
- The analysis recommends `net472;netcoreapp3.1;net8.0;net8.0`; this repeats `net8.0`. Review/correct this recommendation before execution to retain the requested unique framework list.