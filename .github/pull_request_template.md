## Summary

<!-- What it adds or fixes, and the issue it closes ("Closes #…"). -->

## Testing

<!-- The `dotnet test` result, and what you tried in the game: which game version, and in which display language. -->

## Checklist

- [ ] `dotnet test tests/FootballManager.Tests` passes, with tests for new logic that runs without the game.
- [ ] Works whatever language the game runs in: no logic compares the game's text (names, labels, notes, placeholders,
      position codes). If the code reads any of it, the Testing section says which and why it still works in another
      language.
- [ ] Follows the code around it: Mapster for every mapping, one type per file, braces on every `if`, comments that
      say what the game does and why.
