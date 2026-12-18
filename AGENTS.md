# Working on MCPFM

Instructions for AI coding assistants (and anyone else) changing this repository. The README describes the project,
how to run it and how to contribute; this file holds the rules a change must follow.

## Build and test

- `dotnet build MCPFM.slnx` builds everything; the plugin needs the game with BepInEx (`-p:SkipDeploy=true` only builds
  it).
- `dotnet test tests/FootballManager.Tests` runs the tests. Add tests for logic that runs without the game.
- A change to the plugin, or to how a tool reaches the game, can only be checked in the game: say in the pull request
  what you tried, on which game version and in which display language.

## Follow the code around you

Clean Architecture per layer (Api, Application, Domain, Infrastructure), Mapster for every mapping, one type per file,
braces on every `if`, `Result` errors from the services, and comments that say what the game does and why.

## The game speaks the user's language: never base logic on its text

Football Manager runs in the user's display language, and so does every text it gives: names, labels, notes,
placeholders, even position codes. "No data to show" is "Aucune donnée disponible" in a French game, and an inactive
tactic slot's DCL is labelled DCG. Code that compares the game's text works in one language and breaks in all others.

- Pass the game's text through to the user, as it is: it's what they read on their screens.
- Decide with what doesn't change with the language: the game's keys and enum names (`InjuredNotInTraining`), property
  paths, ids, numbers and structure. A summary row is the one that adds up the others, not the one called "Total".
- Match keys whole: a part of a key also matches keys it wasn't meant for.
- When the game gives only text for something, look for a property that pairs it with a value (the plugin's `/schema`
  and `/catalog` list what a record holds), or let the game translate. Never keep a table of translations.
- In the pull request, say which game texts the code reads and why it still works in another language. Test it in a
  game that isn't in English if you can.
