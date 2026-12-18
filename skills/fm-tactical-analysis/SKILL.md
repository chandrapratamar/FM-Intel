---
name: fm-tactical-analysis
description: Review, build, or change Football Manager 27 tactics using the football-manager MCP tools. Use for squad fit, match preparation, and tactical reviews, or for live match and halftime advice, Tactical Tweaks, touchline shouts, and substitutions.
---

# FM tactical analysis

Use the game's data to recommend concrete changes. For tactics outside a live match, follow the review and setup
workflow below. For a match in progress, use the live workflow first, including at halftime. A request for advice
permits read-only checks. Send a game change only after the user authorizes that specific action, and use the tool's
dry run and built-in confirmation flow.

## Live match and halftime

1. Call `get_live_match` first. Read the clock, score, xG, shots on target, chances, ratings, condition, bookings,
   staff feedback, and the unused bench. For urgent advice, give the user the immediate decision and one or two
   actions. Use the score and chance quality together. A team behind on the score may already be creating enough.
   Use the match's player IDs and current availability. If there is no live match, check `get_matches` or `get_match`
   when relevant. Use `get_tactic_options` if you need the current shape or instructions and the full tactic read fails.
2. Choose the tool for the requested action:

   | Action | Read first | Dry-run arguments |
   | --- | --- | --- |
   | Activate a team Tactical Tweak | `get_available_tactical_tweaks`. Use a team row with `canApply: true`. | `apply_tactical_tweak({tweakId, apply: false})` |
   | Remove a team Tactical Tweak | `get_active_tactical_tweaks`. Check it is active and has no pending removal. | `remove_tactical_tweak({tweakId, apply: false})` |
   | Send a team or individual shout | `get_available_shouts`. Check `enabled`, `pending`, the shout's availability and scope, and individual target eligibility. | `apply_shout({shoutId, apply: false})` for the team. Include `playerId` for an individual. |
   | Make a substitution | `get_live_match`. Check the outgoing player is on the pitch and the incoming player is an unused substitute. | `make_substitution({playerOutId, playerInId, apply: false})` |

   Use the exact `tweakId` and numeric `shoutId` from the game. Individual tweak rows are informational; the tweak
   write tools support team tweaks. If FM has not loaded individual shout options, ask the user to open **Shouts →
   Individuals** and select only the intended player, leaving the shout unsent. `set_tactic` is for outside a live
   match. If the requested in-match instruction is not exposed as a Tactical Tweak, explain how to change it in FM.
3. Show the specific plan if approval is still needed. Once the user has agreed and the dry run passes, call the same
   tool with `apply: true`. Honor the declared scope, including any request for the user to perform game actions
   themselves. If the MCP client does not surface confirmation or the action is unavailable, give concise manual
   steps. A missing tool, stale state, rejection, or cooldown calls for a fresh read or manual instructions. Keep
   the normal confirmation path in place.
4. Verify the outcome before declaring success:

   - **Tweak:** Re-read the active list. Activation is verified when the tweak is active without a pending activation.
     Removal is verified when the tweak clears the active list and the removal is no longer pending.
   - **Shout:** Check the live queue and any reported delivery. A cleared queue alone gives no recipient evidence.
     When a trusted read exposes processed-shout counts, compare before and after for the intended player or team.
   - **Substitution:** Check `get_live_match` for the incoming player's `minuteOn` and the outgoing player's
     `minuteOff` or `hasLeft`. A change shown in the tactics panel may still be pending until a stoppage.

   `Queued` means FM is waiting to process the action. `Dispatched` or `Unverified` requires readback before a success
   claim. Avoid resending while status is uncertain. When play is paused, ask the user to resume briefly or report
   what the game shows. If waiting for confirmation or a stoppage, state what is still pending.

## 1. Gather

1. Outside a live match, call `get_tactics` first. It covers the three slots with the game's effectiveness assessment, and the
   active tactic in full: formations, mentality, style, team instructions, and each lineup slot's player, position,
   role and role rating in both phases.
2. Call `get_matches`, always. It gives the season's record and every match with the shape the team lined up in, so
   results can be tied to the tactic actually used. Match each shape to a slot by its formation (the slots use
   different shapes). Open a few matches with `get_match` when a pattern needs explaining, e.g. the draws, or the
   games a tactic was used in. The game keeps no record of tactical changes made during a match (its
   `lineupRearranged` only says the shape changed or players swapped), and a change made during a match doesn't stay
   in the slot. Before reading a match's numbers as the tactic's, ask the user whether they changed anything during
   it: a low pressing count may be their choice, not the plan failing.
3. Call `get_role_fit` only for the positions the first pass flags (step 2). Use one call per position and phase,
   with the base code (`DC` for a DCL slot). Don't call it for every position by reflex.
4. Call `get_team` for the opponent when the question is about a coming match (how they play home or away, their
   shapes and regular starters), or about a result against them.
5. Call `get_squad` with `includeStats: true` when finishing or creativity is in question (xG overperformance, xG per
   shot, key passes), and with `includeAttributes: true` when a point hinges on attributes, such as pace behind a high
   line, stamina for heavy pressing, or a role's key attributes. Never set `includeHidden` unless the user has
   explicitly agreed in this conversation.

## 2. Read the data

**Scales**
- Effectiveness scores run 0-100.
- Role ratings run 0-20. These are the game's stars, so 20 = five stars and each star is 4 points.
- A value like "15-17" is a range: the game's knowledge is incomplete.

**Rough reading of role ratings**

| Rating | Meaning |
|---|---|
| 17+ | Excellent fit |
| 15-16 | Good |
| 13-14 | Workable |
| 12 or less | A real weakness |

Compare against the squad, not in absolute terms: a 15 is the best available if nobody rates higher.

Role ratings are a blunt measure. They don't see a player's standout quality, such as a passer who makes a chance
every game from a role he rates 14 in. Before advising that a player be dropped or moved, check his match numbers (key
passes, chances created, xA) and ask the user what they see in him.

**Results**
- xG measures the chances, goals the finishing. Goals well below xG over several matches point to finishing; low xG
  with plenty of possession points to chance creation (shots from poor positions, low xG per shot).
- Possession says who had the ball, not who was better. A low share away from home means the opponent was allowed
  the ball, which is a choice of the tactic as much as of the opponent.
- A few matches are a small sample. Say so when a pattern rests on three or four games.

**Effectiveness parts**
- **Player ability** is role suitability (familiarity) plus capability (quality).
- **Player buy-in** is mostly about the manager, not the tactic. Report it, but don't fix the tactic for it.
- **Tactical understanding** breaks down by area, plus complexity and comprehension. Understanding grows through
  match exposure and training.

**Inactive slots**
- They are rated with the current eleven moved in by slot index, which is what switching would do. A player can look
  misplaced there, e.g. a winger landing in a DM slot.
- Judge a slot's potential by its shape and roles, and by who in the squad could fill them.
- Don't judge it by the effectiveness of today's eleven alone.

**Keys, labels and position codes**
- Settings and roles come as keys, the game's English identifiers whatever language it runs in (`CentreForward`,
  `Positive`, `4231DMWide`), next to the game's labels in its display language. Keys are what `set_tactic` takes.
- Positions in the active lineup use English codes: DCL/DCR are the left/right of a central pair.
- Advice and inactive slots' position labels are in the game's language. In French, for example: GB = GK, DD/DG =
  DR/DL, DC(D/G) = DC(R/L), MDC(D/G) = DM(R/L), MD/MG = MR/ML, MC(D/G) = MC(R/L), MOD/MOG/MOC = AMR/AML/AMC,
  BTC(D/G) = ST(R/L). D = droite (right), G = gauche (left).
- Answer in the user's language, quoting the game's role names as the game writes them.
- Formation keys don't always match the shape the game shows (`343DMWide` is labelled 5-2-3): go by the label.

**Team instructions** are keyed by the game's identifiers (`Tempo`: `MuchHigherTempo`, `DefensiveLineBehaviour`:
`DropOff`, ...). Translate them into plain football terms.

## 3. Analyse

Work through these in order and keep notes. Only the conclusions go into the report.

1. **Which slot is strongest, and why.** Compare overall effectiveness and its parts across the slots. Say what drives
   the gaps (role suitability, capability, understanding) and the game's recommended styles.
2. **Squad fit in the active tactic.** For each lineup slot, in each phase:
   - Is the player's rating in the chosen role low compared with the squad? Flag 13 or below.
   - Does the same player rate 2+ higher in another role at that position (`roleOptions`)? That's an easy fix.
   - Does someone else in the squad rate 2+ higher there? Confirm with `get_role_fit`, and check that player isn't
     needed elsewhere.
   - Is a player out of their natural area, such as a DM playing on the wing?
3. **Coherence.**
   - Do the in- and out-of-possession shapes and roles balance? Look at who gives width, who creates, who runs in
     behind, and who covers when full-backs push on.
   - Do the team instructions fit the mentality, the style and the players? Examples: a high line or high line of
     engagement needs pace at the back; heavy pressing needs stamina and work rate; direct passing needs a target or
     runners.
   - Watch for instructions that pull against each other. A common one is a deep defensive line (or dropping off)
     with a high line of engagement and a hard press: the front presses high while the back sits deep, and the gap
     between the lines grows.
4. **Results by tactic.** Using `get_matches`, group the matches by the shape played. For each tactic, how did it do,
   home and away, and against which kind of opponent? Look at xG for and against and possession, as well as results.
5. **Understanding and complexity.**
   - Low-understanding areas are training priorities.
   - High complexity with low comprehension argues for simplifying instructions.
6. **Alternatives.** Use the other slots, the game's recommended styles, and how each tactic actually did, to judge
   whether the user should switch, adapt, or keep the current tactic for now.

Separate what the game says (scores, ratings, advice) from your own reasoning, and never invent attributes or ratings.

## 4. Report

Keep it tight. Use this structure:

1. **Verdict.** Two or three sentences: which tactic suits this squad best and the single biggest issue.
2. **Slots at a glance.** A small table: slot, overall, player ability, role suitability, tactical understanding, its
   record this season (matches, W-D-L, xG for and against), one line on its character.
3. **Main issues**, ranked, three to five. Each one cites the evidence: players, ratings, scores.
4. **Suggested changes**, each concrete and doable in the game: "Move X to Y", "Change Z's in-possession role from A to
   B (16 vs 14)", "Swap instruction ...", "Focus training on ...". Lead with the high-impact, low-risk ones.
5. **Watch out.** Uncertain data (ranges), hidden information you didn't use, and anything only the user can judge
   (e.g. a player's mood or a planned signing).

Offer to dig into a specific slot, position or player next, or to set the changes up in the game. Don't run more
tools unprompted once the report is delivered.

## 5. Set a tactic up in the game

When the user asks for a tactic to be built or changed in the game:

1. **Pick the slot.** Use slot 2 unless the user names another. If slot 2 holds no tactic, or one the user keeps for
   themselves, ask which slot to use. Writing a slot makes it the one the team plays, and it stays active.
2. **Scout the opponent first** with `get_team` when the tactic is for a match. Read how they play at the venue in
   question (`homeStyle` or `awayStyle`):
   - Their possession and PPDA say whether they'll sit off or press. A low block calls for patience and width; a high
     press calls for a way through or over it.
   - What their opponents manage against them (`against`) shows where they're weak, e.g. many crosses conceded.
   - Their shapes and regular starters show who you'll face where.
   Don't pick a plan for its own sake: a possession game built to break deep blocks fails against a side that sits
   off and counters (one such away game: 53% of the ball, 10 of 14 shots from distance, 0.8 xG against 3.5).
   **Build on what already works.** Check each slot's defensive record in `get_matches` (goals and xG against per
   shape) and keep the structure that protects the back line; adapt the attacking parts to the opponent rather than
   designing a new tactic. A redesign that conceded 6 in 2 matches replaced a setup that had conceded 3 in 10.
3. **Gather what you need.** `get_tactics` for the current state, `get_tactic_options` for the keys (styles,
   mentalities, each phase's formations, team instructions, player instruction groups), `get_role_fit` for the roles a
   position offers and who suits them, and `get_squad` for player ids and attributes. Choose players on ability and
   role fit; condition recovers between matches.
4. **Dry run.** Call `set_tactic` without `apply`. It checks every key, and every role against the player's role table
   at the position, and returns the planned steps. A 400 lists what's wrong. A step marked Unchanged is already in the
   tactic, often because the role sets it (playmaker roles take more risks): tell the user rather than present it as a
   change.
5. **Show the plan** in plain football terms (shape in each phase, XI with roles and ratings, mentality, instructions),
   with the effects worth knowing:
   - A new style resets the mentality and every team instruction to the style's own.
   - A formation change reshuffles players across slots and resets roles: give the full lineup in the same call.
   - Bringing players in changes the team's selection, which every slot shares.
6. **Apply** with `apply: true` once the user agrees. Each step comes back Done, Failed, Skipped or Unchanged; the
   first failure stops the rest. Fix the cause and send only what's left.
7. **Check** with `get_tactics` (the game's effectiveness rating of the new slot is a useful verdict), and ask the user
   to confirm on screen.

Lineup rules: to change who plays, list all eleven, each with a position in both phases; otherwise list only the
players to change. Player instructions replace a phase's whole list, except groups the role or position locks (a
defensive midfielder always holds position), which keep their option. Leave out instructions a role already gives.
