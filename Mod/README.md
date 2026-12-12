# Colonist Work Optimizer

A preview-first RimWorld mod for 1.6 (Unity) and 1.7 (Waylith). The original
Windows Forms application remains in the repository.

## Build and install

Install the .NET 10 SDK, then run from the repository root:

```powershell
dotnet build "Mod\Source\ColonistWorkOptimizer.csproj" -c Release -p:RimWorldVersion=1.6
dotnet build "Mod\Source\ColonistWorkOptimizer.csproj" -c Release -p:RimWorldVersion=1.7
```

The build restores the publisher-permitted `Krafs.Rimworld.Ref` reference
assemblies. It writes the mod assemblies to the corresponding version folders.
Copy the `Mod` directory to the game's `Mods` directory, then enable Colonist
Work Optimizer in the in-game mod list. Build the matching game version before
copying; both builds are only necessary to distribute support for both versions.

Run the independent recommendation tests with:

```powershell
dotnet run --project "Mod\Tests\Optimizer.Tests.csproj"
```

## Using the mod

Open the **optimizer** tab and generate a preview. Each analyzed colonist has a
card with qualified archetypes and suggested priority changes, including
priorities that would be enabled from zero. Hover over an archetype or priority
for an explanation. The icons reuse game textures; unknown modded work uses a
relevant skill icon when available and a generic icon otherwise.

Archetypes are descriptive and do not change recommendations. They follow the
original application's passion-adjusted threshold of 10, with specialist titles
for colonists within two points of the colony's best work score, or within 90%
of its best combat or social skill score. Colonists can have multiple titles or
none. Fishing and management titles require their work types to be loaded.

Enable manual priorities in the Work tab before applying. Applying requires a
fresh preview: changes to the colony's workers, capabilities, skills, passions,
or priorities require generating it again. The mod never applies recommendations
automatically.

The mod discovers visible work types and their relevant skills from the loaded
game definitions, including modded work such as fishing or management when
those definitions are present. For each skilled work type it favors the most
capable colonist using skill level and passion. It recommends priority 1 for
cleaning and hauling, preferring less-specialized colonists and separate workers
when possible. Existing higher priorities are not lowered.

These are heuristics, not guarantees: other priority-1 work can take precedence,
and the mod does not measure dirt, work backlog, travel, or actual time spent.
It does not train a machine-learning model. Consider the preview in the context
of the colony before applying it.

When Fluffy's Work Tab is active, previews remain available but applying is
disabled because setting a work-type priority can overwrite its detailed
priorities and schedules. Other Work Tab forks are not explicitly detected.
Compatibility with specific mods and actual gameplay should be tested in-game.
