# GitHub Copilot Instructions for XVI-MECHFRAME (Continued)

## Mod Overview and Purpose
XVI-MECHFRAME (Continued) is an update to the andery233xjs mod, adding a new kind of manned mechanical combat armor to RimWorld. This mechframe dominates the battlefield with its unique weapon and skillset, providing protection to your colony. The mod introduces several features such as automatic assembly, electric fuel, survivability, weaponry, and intelligent combat capabilities.

## Key Features and Systems
- **Assembly System**: Mechframes are constructed automatically via assembly bays connected to an assembly nexus.
- **Fuel System**: Mechframes run on electricity, which can be charged at the assembly bay or replenished by replacing rechargeable batteries.
- **Survivability**: Mechframes are protected by a regenerating shield and non-regenerating armor panels that need repair when damaged.
- **Weaponry**: Each mechframe model has a heavy weapon equipped automatically.
- **Skill Set**: Mechframes have special capabilities that can impact the battlefield.
- **Intelligent Combat**: Mechframe pilots can fight autonomously if assisted combat is toggled on.
- **Modular Upgrades**: Additional abilities can be added through certain upgrades.

## Coding Patterns and Conventions
- **Harmony Patching**: The mod extensively uses Harmony for patching RimWorld's core code to integrate new features and behaviors.
- **XML Definitions**: XML files are used to define various aspects of the mod, such as damage definitions, incidents, and job definitions.
- **C# Code**: C# files contain the implementation of new features, including patches, utility functions, and custom behavior.

## XML Integration
The mod uses XML definitions to integrate new elements into RimWorld. Key XML files include:
- `DamageDef.xml`: Defines new damage types.
- `DataLibrary.xml`: Contains data definitions for the mechframe.
- `Incidents.xml`: Defines new incidents and letters related to the mechframe.
- `JobDefAntiMParmor.xml`: Defines job definitions for mechframe-specific tasks.
- `JobDefs.xml`: Contains general job definitions.

## Harmony Patching
Harmony patching is a crucial part of the mod, allowing it to extend and modify existing RimWorld behavior. Key patches include:
- `CompSuppressable_AddSuppression.cs`: Modifies the suppression system for mechframes.
- `BackCompatibility_FactionManagerPostLoadInit.cs`: Ensures backward compatibility with existing factions.
- `Game_ExposeSmallComponents.cs`: Exposes small components for serialization.
- `Building_WorkTable_UsableForBillsAfterFueling.cs`: Allows work tables to be used for bills after fueling.
- `GenLeaving_DoLeavingsFor.cs`: Modifies resource dropping behavior.

## Suggestions for Copilot
- **XML Generation**: Assist in creating new XML definitions for additional mechframe features or upgrades.
- **Patch Implementation**: Help in implementing new Harmony patches for additional behaviors or fixes.
- **Feature Development**: Suggest and assist in the development of new features, such as additional mechframe models or combat skills.
- **Code Refactoring**: Propose improvements to existing C# code for better readability and performance.

## Additional Information
- **Compatibility**: The mod is mid-save compatible and requires the brrainz.harmony dependency.
- **Development Team**: The mod was developed by a team including a project lead, programmer, artists, and translators.
- **Feedback and Support**: For best support, use the Discord channel for error reporting. Always provide logs using the Log Uploader.

By following these guidelines and utilizing GitHub Copilot, contributors can effectively enhance and maintain the XVI-MECHFRAME (Continued) mod.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

