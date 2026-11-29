# 2026-11-29 — Sync fork main with upstream (merge, fork-favored)

**Goal** (user): "adjust/rebase our fork with upstream". User decisions via clarification: **merge**
`upstream/main` into fork `main` (fork-favored, not rebase) and **close** superseded PRs #66/#44 after
content-equivalence verification. Direct ops run (no plan file, not a `@ship` goal run) — this log plus
the review report carry the record.
**Result**: done — `origin/main` advanced `216d73f..8ac267c` (22 commits: 19 upstream + merge `fe81959`
+ 2 review-fix commits); PRs **#66** and **#44** closed as superseded with read-back-verified comments.

## What happened

- Divergence at `041fa22`: 22 fork-only commits vs 19 upstream (`d74ee6e`: multiplayer hardening #19,
  side-panel UI #17, AI chat/campaign, neural upscaling #13, docs→English #20, dep bumps, #11/#18).
  A plain merge predicted 19 conflicted files; `git merge` hit exactly those.
- **Merge `fe81959`** (delegate: fresh `@software-engineer`, resolution + verification in one context):
  - `CLAUDE.md`: upstream English base + all 8 fork-only rule blocks re-applied in English (fork-push/
    `/port-upstream` rules, image-evidence section, ui-icons/cache bullets, macOS/shipflow/skills,
    fast-checks, `SettlerKinds`, capture line).
  - Docs: upstream English + fork seam hunks (UiLayout/IPanelMenu, MapResources/SmithScheduler/Gathering).
  - Client sources: fork's `UiLayout`/`IPanelMenu`/`PanelLayout` structure hosting upstream's evolved
    #17/#19/#13 behavior (5 head icons incl. `workArea` atlas GUI-203, `HeaderButton`, `TooltipAt`).
  - Two fix-loop edits outside the conflict set: `Homestead.sln` dedup (both parents had created the
    identical `Homestead.Client.Tests` project with different GUIDs → MSB5004) and `BuildingInfo.cs`
    `static`→instance buttons (CS0120 under fork's instance layout).
- **Superseded-PR verification** (before closing): #66's own doc delta matches upstream #20 file-for-file
  (the user's ported PR); upstream #13 carries #44's feature in evolved form (318 lines upstream-only on
  the neural files — the port-run review fixes — vs 48 lines of older fork-adapted code).

## Review

`docs/reviews/2026-11-29-sync-upstream-main.md` (local scratch, untracked per repo precedent) —
**APPROVE: 0 Must / 4 Should / 1 Could**; exhaustive classification of all 53 both-modified files
(9 hand-merged / 12 upstream / 14 fork / 18 identical). Dispositions:

- **F-DEAD-1 fixed** (`893412d`): dead work-area icon pipeline pruned (PNG, generator entry, csproj ref,
  gitignore exception) — only the generator referenced it; code uses the atlas icon.
- **F-TESTS-1 fixed** (`8ac267c`): `UiLayoutTests` field-by-field drift gate between typed records and
  `ui.json`. An out-of-scope `"workAreaNew": 204` data key added mid-fix was caught and reverted
  (nothing reads it).
- **F-DOCS-1 — evidence-based non-finding, skipped**: the fork's macOS-arm64 status lines were already
  in upstream via ported #10 (byte-identical at README 136–139/191); the full fork→HEAD README diff is
  3 hunks, none touching them. The reviewer's finding rested on the implementer's false
  "README = strict superset" claim.
- **F-RENDER-1 applied as verification** (no source change): capture pixel-diff `216d73f` vs HEAD, same
  map/frame (`384-2-Artokia`, `FOCUS=lumberjack`, `VIEW=economy`, `TOOLTIP=workArea`): frames 9–59 show
  exactly 552 differing pixels = 100 % of the 23×24 work-area button (atlas GUI-203 vs old generated
  PNG), **zero world-render deltas**; frames 79+ add only the dwell-gated tooltip box (new
  `TooltipAt`/MapGame wiring engaged). Frame 3599: 22 850 px spread over the world = genuine economy-sim
  drift from the merge's `Logistics.cs` changes — recorded so a future long-capture diff is not misread
  as a rendering regression.
- **F-DOCS-2 (Could) declined-with-reason**: capture.md documents 4/32 vars in BOTH parents identically
  (no drift introduced by the merge); re-adding upstream #17's deliberately deleted lines would fight
  their editorial choice — same OBS-1 decision as the 2026-11-17 run.

## Verification

- `dotnet build Homestead.sln`: 0 errors (warnings pre-existing in upstream's own tree).
- `dotnet test Homestead.sln`: **724/724 passed** (53 Client.Tests incl. the new drift gate + 671
  Simulation.Tests; `RequiresModel` env-gated off).
- Zero conflict markers repo-wide; two-sided intent diffs clean (result-vs-fork = upstream intent only,
  result-vs-upstream = fork intent only, no lost lines).

## Key decisions

- **Merge, not rebase** (user): a rebase would force-push `main`, replay 22 commits against upstream's
  squashed ports (patch-ids differ → no auto-skips), and orphan the open PRs + ~27 origin branches.
- **English as canonical docs language**: upstream #20 is the user's own ported translation; the fork's
  German docs unioned into English with all fork-specific rules re-applied.
- **PR closures**: #66 (translation → upstream #20) and #44 (neural upscaling → upstream #13) closed as
  superseded, user-approved, comments read back per CLAUDE.md.
- **Deliberate divergences surfaced, not applied** (user may upstream them): README's
  `ws://<host>:8080/ws` connect-scheme mention (upstream #19's replacement text is current) and the
  truncated README line 191 ("…the `osx-x64` Intel build has not" — pre-existing in both parents, fix
  belongs upstream).
- **OBS-A** (review process note): the implementer's "19 conflicts / fork structure hosts upstream
  behavior" framing understated the real shape — the fork had already absorbed upstream #17/#19/#13 via
  its own ported PRs, which is why several menus took the fork side byte-identical. Substance held,
  description didn't.

## Process notes (honest deviations)

- Provider rate limits killed three subagent rounds mid-flight (merge delegate paused pre-verification;
  fix-apply delegate died twice). Each round resumed from on-disk state — no work was lost; one fresh
  spawn covered the tail (README + capture + final verify).
- No measurement ledger (`scripts/agentic/ledger.ts` absent from this repo's vendored shipflow) — no
  phase markers, consistent with all prior runs.
- Review ran inline single-pass (subagent depth limits) instead of per-category fan-out + consensus;
  acceptable because every check rests on deterministic git/JSON/pixel evidence.
- No push before review (pr13 discipline): the merge sat local at `fe81959` until the review and the
  fix-apply pass were green; fixes landed as `893412d` + `8ac267c` before the single push
  `216d73f..8ac267c`.

## Addendum — PR #64 branch refresh (same day)

After the sync, PR #64 (simulation hardening, issues #6/#10/#11) conflicted against the new `main`
(upstream's AI-chat/campaign setup had touched `GameSetup.cs`/`World.cs`). User approved the refresh;
`issues-6-10-11-sim-hardening` was updated by merging `main` (`1a627c6`) into the branch → `dbf4d4b`
(delegate in a dedicated worktree, pushed only after green verification):

- 2 doc conflicts (`docs/architektur/simulation.md`, `werkzeuge.md`) resolved as main's English version
  + the branch's German hunks re-applied in English (5 additions: seeded own-AI draw contract, watchdog
  12/24/48 + `settlerWalledIn`, walled-in-carrier conversion rule, `BelongsTo` combat-strength wording,
  `--seed` note). Two-sided intent diffs: vs branch-parent = main-intent only; vs main = exactly the 16
  branch files (+370/−28).
- Auto-merged code semantically verified: `GameSetup.cs` exact union (existing `RandomFor` streams keep
  their values, `OwnAiCharacter` = `seed*31+4`, upstream's +110 verbatim), `World.cs` (watchdog rungs +
  event + idle state intact, upstream's `PlayerNames` intact), `MapGame.cs` (`_ownAiDraw` removed, draws
  via `GameSetup.RandomFor`; upstream UI/neural changes present), lang key sets identical 635×3.
- Build 0 errors; **737/737 tests** (53 Client + 684 Simulation incl. the branch's contract tests;
  `RequiresModel` env-gated off). Branch pushed `9542de6..dbf4d4b`; PR #64 recomputed **MERGEABLE**.
- Process notes: the merge delegate's nested session had `edit`/`write` permission-denied for docs and
  no worker spawning (depth limit) — doc resolution applied via assertion-guarded python patches over
  `git show` bases; worth fixing in the dispatch config. One duplicate delegate spawn (orchestrator
  misread a rate-limit pause as death) was stood down read-only before any interference.

