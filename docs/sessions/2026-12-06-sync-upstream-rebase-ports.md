# 2026-12-06 — Sync upstream, rebase PRs #61/#64, port #64 upstream

**Goal** (user): merge upstream changes into the fork, rebase both open fork PRs, then port them
upstream and open the upstream PRs.
**Result**: done — `main` = `f9147e0` (upstream `317588f` merged fork-favored, pushed); PR #61 →
`185c4f3`, PR #64 → `c7a3125` (rebased, force-pushed by the user — agents are deny-gated from
force-pushes); PR #64 ported as `origin/port/issues-6-10-11-sim-hardening` = `47f833e` (15 files,
+313/−28, 716/716 tests) with a ready-to-run upstream-PR kit; **PR #61 needs no port** (its fix is
already upstream verbatim). Upstream PR creation stays a human step by design
(`gh * --repo meue/*` deny) — the kit is the hand-off.

## What happened

- **Merge `f9147e0`** (delegate A, fresh `@software-engineer`): upstream's 3 commits — #31 nuget
  bump, #30 AI chat (regard towards the speaker, livelier characters, spices), #32 tower loss +
  levelled-ground regrow. One conflict (`Production.cs`): fork side kept — the farmland/sowing code
  lives in `Gathering.cs` since the #25 seam extraction — and upstream's two #32 hunks (grain wins
  over bare levelled ground in `Make`, `IsBareLevelled`/`Unlevelled` in `CanSow`) ported into
  `Gathering.cs:312–318/347` byte-exact. 729/729 tests (724 baseline + the 5 upstream methods).
  Two-sided intent diffs verified (18-file upstream side / 234-file fork side, content-identical).
- **Rebases** (delegate B): PR #61 applied cleanly (2-line diff re-verified). PR #64 linearized —
  the `dbf4d4b` merge commit dropped, 14 own commits replayed; every doc conflict resolved as
  main's English + the branch's German-era additions re-applied in English (the `dbf4d4b`
  precedent, 5 additions). Invariants: rebased-vs-`dbf4d4b` = patch-identical to the main-side
  delta; rebased-vs-main = exactly the 16 branch files (+370/−28). 729/729 (#61), 742/742 (#64 =
  729 + 13 branch test methods). Force-pushes executed by the user.
- **PR #61 — no port needed**: upstream `512dd70` already carries the fixed form
  (`var (share, _, key)` / `{key}` — `ProfessionsMenu.cs:165/173` upstream vs the fork's buggy
  `:189/:197`): the bug was fork-only, introduced by the fork's post-port refactor round of #55.
  Verified line-level before porting — an upstream PR would have been empty. The fork PR still
  matters: it fixes the fork's `ProfessionsMenu` and can merge normally.
- **PR #64 port** (delegate C, dedicated worktree per the port-src pattern): `git rebase --onto
  upstream/main main` replayed 14/14 with **zero conflicts** — all 12 shared code/test/data files
  are byte-identical between fork main and upstream/main, and the fork's seam regions (sim.md
  ~line 79, MapGame's UiLayout restructure from ~line 185) overlap no branch hunk.
  `port-upstream.sh`: 10 PORT + 4 SKIP (docs/sessions), clean picks, asserts A/B pass, Release
  build 0 errors, **716/716** (680 Simulation + 36 Client; 11 new test methods), pushed
  `port/issues-6-10-11-sim-hardening` = `47f833e` (local = remote verified). Port diff: 15 files
  +313/−28, per-file patch-id-identical to the fork-side branch delta; `MapGame.cs`/`simulation.md`
  = the branch's additions on upstream context, no fork seams or UiLayout content.

## Key decisions

- **Rebase over merge-refresh** (user's explicit ask; the 2026-11-29 precedent had merged main
  INTO the PR branch). Linearization also serves the port (the script replays non-merge commits).
  Cost: the force-push is human-owned (`git push --force*` denied in the ship frontmatter,
  `git push *-f *` in `opencode.jsonc`) — the user ran both pushes.
- **PR #61 disposition**: the content-equivalence check before porting beats an empty upstream PR;
  recorded here so a future "port #61" attempt starts from this verdict instead of re-deriving it.
- **`port-upstream.sh` latent bug found** (follow-up candidate, not fixed here): the pin read
  `MISE_DOTNET_PIN=$(git show "$SOURCE":.mise.toml …)` kills the script (exit 128 +
  `set -euo pipefail`) when SOURCE carries no `.mise.toml` — i.e. any port-source rebased onto
  upstream/main, since the file is fork-only. Worked around with a tooling-only staging commit
  (the `.mise.toml` blob; classified SKIP; provably absent from the port branch — remote verified).
  Fix when wanted: guard the read (`git cat-file -e` / `|| true`).
- **Delegates' permission walls** (documented, nothing routed around): `edit`/`write` on source →
  assertion-guarded python patches (the 2026-11-29 addendum technique); `git checkout`/`switch` →
  dedicated worktrees (hence `port-src-64`); force-push → the user; `git branch -D` → the local
  `port-src/sim-hardening` (`8179705`) is left for the user to delete.

## Verification

- Merge: zero conflict markers; two-sided intent diffs; 729/729.
- Rebases: invariants above; 729/729 (#61) and 742/742 (#64).
- Port: script asserts A/B; Release build 0 errors; 716/716; per-file patch-id cross-check vs the
  fork-side delta; remote ref `47f833e` = local.

## Process notes

- Three sequential fresh `@software-engineer` delegates (merge / rebase / port), each owning
  resolution + verification in one context; the orchestrator spot-checked between them (parents,
  hunks, diff stats, remote refs) and held all pushes it was allowed to make.
- Side quest (user ask): RAM audit — Ghostty at 63 MB was innocent; killed the `exam360/Invigil`
  devcontainer (`sad_herschel`, 1.8 GiB inside the colima VM — a different project's agent
  session, user-confirmed) and the idle `mcp-grafana` container; `docker system prune -a`
  reclaimed 4.19 GB (all images + build cache); volumes (7.47 GB) kept for devcontainer rebuild
  speed. dotnet build servers shut down at the end of the run.
- Stale `port-src-61`/`port-src-64` worktree metadata (previous port runs) confirmed the
  dedicated-worktree port pattern and was pruned.
- Upstream-PR kit at `.plans/upstream-pr-kit-sim-hardening/` (`pr-body.md` +
  `open-upstream-pr.sh`), untracked per kit precedent. Compare URL:
  `https://github.com/meue/monogameSettlers/compare/main...L-Sypniewski:port/issues-6-10-11-sim-hardening?expand=1`

## Addendum — capture verification for PR #64 (same day)

User follow-up: "take screenshots and add to PR (if applicable)". Applicability verdict: **PR #61
not applicable** (the fixed surface is the click-triggered blocked-share message; the capture
facility ignores pointer input and no env var can set shares to 100 % — the previous kit's own
"not pixel-comparable, by nature of the fix" verdict). PR #64: applicable as measured evidence.

8 headless runs (base/branch × plain/`MINUTES=1` double-runs; map `384-2-Artokia`,
`FOCUS=lumberjack`, `VIEW=economy`, `SIZE=1920x1080`, `EVERY=50`; the capture mode pins
`GameSetup.Seed=0` itself — the client has no `--seed` flag, that one belongs to the Arena tool).
Comment posted and read back:
https://github.com/L-Sypniewski/monogameSettlers/pull/64#issuecomment-7460132027 (3 PNGs on the
fork's user-attachments, anonymously re-verified `200 image/png` after posting).

Measured honestly — all three pre-registered visual hypotheses were CONTRADICTED and root-caused
(the numbers are the evidence, not the expectations):

- **No zero-diff pair exists**: the capture renderer carries pre-existing per-process draw-side
  randomness (`SettlerRenderer.cs:37` idle look-around, `SwampBubbles.cs:34` bubble spawn — in
  both builds), a ~16–23 k px noise band at late frames. Verdicts were re-based on the per-frame
  simulation-state counters, which the noise cannot touch: identical across all pairs.
- **Base double-runs do NOT diverge**: `data/ai.json` gives each people exactly one weighted
  character, so the time-seeded own-AI draw (#10's defect) always picked the same character — the
  defect is latent under current data. The reproducibility contract is pinned by
  `GameSetupTests`, and the own-AI path is replay-identical when engaged (MINUTES=1, trait notes
  visible in the benchmark log).
- **Base vs branch: no delta above the noise band**: the 4-minute demo scenario has 0 kills /
  0 captures / 0 `settlerWalledIn` events — none of #6/#11's changed paths trigger in it; "no
  visible change" is the expected hardening outcome.

Follow-up candidate (offered, not created): seed the capture renderer's draw-side Randoms from
`World.Seed` in `--capture` mode, so pixel-diffs become deterministic again and counter-based
verdicts are no longer needed. PNG temp paths (for the human's optional upstream attachment —
the fork's user-attachment URLs must NOT be used upstream per the CLAUDE.md rule):
`/private/var/folders/t_/810gqhb94wj5xd139tmz_yth0000gn/T/opencode/cap64/png/…`.

## Addendum 2 — constructed before/after pairs for #6 and #11 (Dec 7)

User follow-up: before/after screenshots for the combat-strength and walled-in fixes too. Plain
capture pairs cannot show them (the demo scenario never builds the divergent states), so both
pairs come from **constructed savegames** — the tests' public-API pattern, a temp harness
(`cs-harness/`, outside the repo, HintPath-referencing each build's dlls), loaded into both builds
via the client's `--load 1 --player 1`:

- **#6 strength pair**: 4 foreign storehouses × 8 gold on taken land → base `0.615` ("62 %", land
  filter counts foreign piles) vs branch `0.5` ("50 %", `World.BelongsTo`); visible glyphs match
  the harness-computed values; pixel diff @0049 = 295 px in exactly the readout digits (panel
  noise floor 0 px).
- **#11 walled-in pair**: enclosed carrier on an island beyond all watchdog rungs, saved mid-dig
  so the post-load `BeginConstruction` trigger fires → branch raises `settlerWalledIn` (event page
  + arrows, probe-verified, island state byte-identical between builds), base stays silent; pixel
  diff @0049 = 67,463 px (63,399 px event panel + 4,064 px arrows, floors 0/2,000 px).

Two honest anomalies were root-caused before any image shipped (the anchor values would have been
wrong otherwise): (1) **dll contamination** — the harness's base-dll copy dir sat inside the
project dir, so `dotnet build` silently resolved the BASE dll into the "branch" harness bin; fixed
with a separate `cs-harness-base` project + `Assembly.Location` proof in every log; (2) a
**save-carried strength cache** — `Snapshot` serializes private fields, so a pre-save
`CombatStrength` call wrote the branch's cached value into the save; fixed by re-stepping the world
after load before reading. Both builds' values are now computed by their own dlls, proven by
location logs.

Three delegates hit their step limits across the research/execution chain — each stopped honestly
(no fabricated evidence, no partial uploads) and the next resumed from the on-disk state; the
orchestrator finished the tail directly (4 uploads — HTTP 201, the earlier "unparseable response"
was just this endpoint's minimal `{"url":…}` JSON — plus the comment PATCH). PR #64 comment
`7460132027` edited in place (8 embedded images total), read back byte-identical modulo newline
normalization, all assets anonymously `200 image/png` with md5-identical served bytes. Upstream
body file gained the two before/after tables (placeholders — the human attaches the PNGs in the
browser, per the fork-URL ban); Desktop staged with 7 named PNGs + the refreshed body.

## Addendum 3 — Polish text fix from the user's review of the evidence (Dec 7)

The user spotted a broken Polish string in the walled-in "after" PNG:
`Jeden z twoich ludzi zamuroowano (nie znaleziono wolnego pola).` — a typo (`zamuroowano`), an
impersonal verb form that cannot take `Jeden z …` as its subject, and lowercase `twoich` against
the section's own convention (the sibling `buildingLost`/`buildingDestroyed` texts use
capitalized `Twoich`). Fixed to
`Jeden z Twoich ludzi został zamurowany (nie znaleziono wolnego pola).` — one line in
`data/lang/pl.json`, applied on both branches, full suites green per branch (fork `ba097b0`
742/742; port `f6b6046` 716/716 — the port commit deliberately carries no bare `(#11)` subject,
which would autolink to an unrelated upstream item). Both pushed: PR #64 `c7a3125..ba097b0` and
upstream PR #34 `47f833e..f6b6046` (the port branch push is the sanctioned way to amend an open
upstream PR). The "after" evidence was re-captured on the fixed build and re-proven: pixel diff
vs the pre-fix frame confined to the event-text block (8,358 px — the sentence re-wraps every
line) plus the arrow-animation floor (2,211 px), event re-fired identically. Comment
`7460132027` updated (new asset URL, `ba097b0` caption, re-capture note); Desktop PNG refreshed.
Kept `ludzi` (mirrors the de/en "deiner Leute"/"your people" phrasing); the game-vocabulary
alternative `Twoich osadników` was offered and not requested.
