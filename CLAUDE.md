# DeathRecap

Shows a player a recap of their death once they enter spectator. The wording depends on the kind of death (player, SCP, zombie, teamkill, environment, custom reason, unknown), with optional detail lines (distance, hit location, killer health, damage dealt, damage breakdown by source, survival time, location, kills that life, score against the killer). Current version: **v2.3.0** (SCP:SL 15.0, EXILED 10).

See `../CLAUDE.md` for shared plugin conventions and the `AutoUpdate` module design.

## Structure

- `Plugin.cs`, `Config.cs`, `Translation.cs`
- `API/` — the public API other plugins use (`CustomTeam`, `CustomTeams`). It's a contract: don't rename or change the signatures of anything public in it without a major version. Additions are fine.
- `Modules/Recap.cs` — tracking (damage per attacker and per cause, distances, life timers, kills) and showing the recap
- `Modules/DeathClassifier.cs` — sorts a death into a `DeathCategory`
- `Modules/DeathContext.cs` — the data one recap is built from
- `Modules/RecapFormatter.cs` — builds the text from a `DeathContext` using `Translation` templates and `Config` toggles
- `Modules/RoleDisplay.cs` — role names, including custom roles
- `Modules/CauseNames.cs` — readable names for `DamageType`. The translation's damage names are keyed by string and matched by the longest prefix: EXILED 10 renamed and split many damage types, and one unknown enum key makes EXILED reset a server's whole translation file, so never key them by the enum again.
- `Modules/DeathDetails.cs` — hit location and death location
- `Modules/AutoUpdate.cs` — shared module, see `../CLAUDE.md`

## Public API (v2.1.0+)

Same shape as RoundMoments' `CustomTeam` (name, membership check, settable `Color` and `Allies`), without the wipe parts; SCP999 and AnomalyFactions register with both. `CustomTeams.AreEnemies` decides `DeathCategory.TeamKill` before the zombie/SCP/player split: no custom team on either side means `HitboxIdentity.IsEnemy` on role-at-hit; the same team means teammates; otherwise each side is its team's `Allies` (or its role's faction) and they're enemies unless both are the same non-null faction. `Recap.OnPlayerDying` records the victim's team (`DyingTeams`), since the owning plugin may drop them by `Died`; the killer's team only counts while `IsSameLife`. The killer's name and health color use the team's `Color`. A team can also name its attacks: `AttackName` (given the victim, a phrase like "a tendril", or null) replaces the cause name from the damage type, for teams whose attacks share one (SCP035, whose powers use the game's own death texts). The membership check is wrapped in try/catch.

## Design rules

- **Must work on a vanilla server.** Nothing may assume a specific custom-role plugin; extras degrade to the base role name silently.
- Everything shown is a `Translation` entry with a default, and every optional line has a `Config` toggle. New entries get defaults automatically; existing translation entries are never overwritten by EXILED, so don't change the meaning of an existing placeholder.
- The 2.0.0 rewrite dropped the old single `RecapText` entry; servers that customized it lose that wording, nothing breaks.

## Known history / gotchas

- `DeathClassifier.GetCause` recognises the Tesla gate by the game's own `TeslaDamageHandler`: EXILED 10.0.0-beta1 reports it as `DamageType.Unknown`.
- The score line counts kills both ways between the player and their killer this round (`KillsBetween`). EXILED never overwrites `recap_layout`, so servers updating to 2.3.0 have to add `score` themselves; say so in the release notes.
- Names in the damage breakdown carry their own color tags, so nothing may measure or cut that text.
- The recap display is a MEC coroutine (`Timing.RunCoroutine` in `RecapLoop`), not `async void`/`Task.Delay`. `StopRecap`/`OnLeft`/`ResetState` kill it cleanly, and `UnregisterEvents` calls `ResetState`.
- Damage is the drop in health + Hume Shield + artificial health (`TotalHealth`), not `Health` alone. `HealthBeforeHit` is cleared on every `Hurting` and consumed on `Hurt`, so a stale snapshot can't be reused. Hits with no attacker are recorded per `DamageType` in `DamageTakenByCause`.
- Event order: `Hurt` fires right after `ApplyDamage` and before death, so the killing blow is counted. `KillPlayer` sets the role to Spectator (firing `Spawned`) BEFORE `Died` fires, so anything about the victim's position must be captured on `Dying` (`OnPlayerDying` does this for the death location).
- `ev.DamageHandler` on `Died`/`Hurt` is always EXILED's `CustomDamageHandler` wrapper. Use `ev.DamageHandler.Type` (a `DamageType`) and `ev.DamageHandler.Is<T>(out T)` for the game's own handler types (`FirearmDamageHandler`, `CustomReasonDamageHandler`); `BaseIs<T>` is only for EXILED's wrapper types. The `Hitbox` field lives on the game's `StandardDamageHandler`.
- Custom role names: `Player.UniqueRole` first, then UCR via reflection (`SummonedCustomRole.TryGet(ReferenceHub, out ...)` - same shape in the LabAPI builds and the last EXILED build v9.3.0), then the custom-info heuristic (custom info non-empty AND the Role flag missing from `InfoArea`, last line - exact for SER's `CRole`, off by default), then the base role. Every attempt is logged under `Debug` as `Killer role:`.
- Life timers only start if none exists (so escaping doesn't reset survival time) and are removed on death or leave. Kills that life only count non-teamkills.
- Config values are clamped when the recap starts (padding to >= 0, text size to >= 1) so bad values can't throw.
- Damage is clamped so a lethal hit can't count more than the health the victim had left (`Math.Max(0f, TotalHealth)`). Without it, overkill inflated "damage taken" past the victim's max health.
- Some scripted kills (e.g. the admin `explode` command on a dummy) call `KillPlayer` on someone who is already dead, firing `Died` a second time. `OnPlayerDied` ignores deaths whose `TargetOldRole` is already Spectator/Overwatch/None, otherwise the second event replaces the real recap.
- The recap is a header line plus rows from `Config.RecapLayout` (each entry lists segment keys like `hit, distance, killer_health`); `RecapFormatter.BuildSegment` returns null for a segment that's switched off or has no data, and empty rows are dropped. Nine separate lines ran off the bottom of the screen, so the default groups details several to a line, joined by `Translation.DetailSeparator`.
- The killer is judged by their role *when the damage was dealt* (`ev.DamageHandler.AttackerFootprint.Role`, guarded by `IsSet` since an unset Footprint's role is `Scp173`), not their current role - otherwise a grenade that lands after its thrower died reads as "Teamkilled by X (Spectator)". `DeathClassifier.IsSameLife` compares the Footprint's `LifeIdentifier` with the killer's current life; if they've died or respawned since, the recap shows the base role name at the time of the hit and skips their health (custom role plugins only know the current role).
- Names are colored by role only (`role.GetColor()`), using the role at the time of the hit so the name matches the role shown next to it. Badge/rank colors were dropped on purpose in v2.0.1.
- `OnSpawned` clears the respawning player from other players' `DamageDealtTo` and `LastKnownDistance` (those describe the killer's current life), but NOT from `DamageTakenFrom` - damage someone took from a player's previous life is still damage taken this life.
- Pocket Dimension deaths (decay or a wrong exit) have no attacker in the game, so they show as environmental ("You died to the pocket dimension") - kept that way on purpose; SCP-106's earlier hits still appear by name in the breakdown.