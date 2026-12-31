# Realistic Stack Effects for Derail Valley

**1.6.1** (2026-12-31) keeps smoke under Murphy Branch roofs and directs vent steam around the S282 and S060. If you use Realistic Firing, update it to 1.38.1 too. In-game tests covered the Alarka Branch tunnel, Bryson roundhouse and both stock engines in several winds. Multiplayer, VR and modified cab layouts were not tested in game for this update.

**1.6.0** (2026-12-31) adds nighttime lighting to smoke. If you use Realistic Firing, update it to 1.38.0 too. Isolated game tests covered both smoke renderers, yard lamps, the fire door and the lighting switch. At packaging time the final build had not been tested in multiplayer or VR.

**1.5.9** (2026-12-24) reduces stutter from smoke and steam. The final package has not had a headset or live two-player session.

**1.5.8** (2026-12-23) improves wind drift, small steam leaks and smoke in fog. Isolated game runs checked fog and cylinder steam after layout changes. The final package has not had a headset or live two-player session.

**1.5.7** (2026-12-16): the exhaust starts lower in short chimneys, so the plume leaves the stack. Automated runs in clones of the game pictured the plume leaving the S282's stack in three firing states, and counted the stack's beats from each engine of three Rearranged S282 arrangements. Not run before packaging: VR, multiplayer, and this exact zip.

**1.5.6** (2026-12-12): the stack chuffs for every set of drivers on Rearranged S282's articulated, duplex and triplex engines, not only the main one. Automated runs in clones of the game turned each engine of three arrangements and counted the stack's beats on 1.5.5 and with the fix. Not run before packaging: an engine under steam, VR, multiplayer, and this exact zip.

**1.5.5** (2026-12-10): the stack smoke costs much less to draw on the graphics card with the same look; it fades out more smoothly and a thin plume's last haze clears a little sooner; plumes out of view cost less; the smoke works in single-pass VR; and two patches no longer fail under Harmony 2.4.3. The owner played the new smoke drawing in test builds, and benchmarks on two graphics cards checked it against the old. Not run before packaging: VR, and this exact zip.

**1.5.3** (2026-12-07): white steam beside dark smoke when a smoky fire is worked hard, and a stronger heat shimmer that a light haze or a steamy stack no longer hides. The owner played the plume colors and the stronger shimmer in a test build with Realistic Firing; automated runs in clones of the game captured the shimmer's new hiding against that build. Not run before packaging: VR, multiplayer, and this exact zip.

**1.5.2** (2026-12-05): the stack smoke shows again on custom locomotives whose maker scaled the stock smoke holder to nothing, such as the BR95. Automated runs in clones of the game with the BR95 1.0.0 (job 4069): on 1.30.1 its stack drew no smoke, the custom effects being made at the scale of the stock smoke holder its maker set to nothing; with the fix, Realistic Firing and Stack Effects alone each drew the full column, standing and working at 15 km/h. Not run before packaging: VR, multiplayer, and this exact zip.

**1.5.1** (2026-12-04): cheaper stack smoke: fewer particles in the column's tail, less work per particle and per pixel, and below 4K, Medium and Low drawn at full resolution with fewer particles instead of the half-resolution pass; and a fast engine's beats no longer drop a smoke surge. Automated runs in clones of the game timed an earlier build against 1.5.0 (with Realistic Firing) on the same machine (jobs 3850 and 3851): 0 to 10 % less frame time, 5 to 22 % fewer particles and 4 to 18 % less of the plume's CPU time, depending on the scene; and swept half against full resolution from 1080p to 6400x3600 on two machines (jobs 3871 and 3872) to place the 4K threshold. Not run before packaging: the 1080p presets proof of this threshold, VR, multiplayer, and this exact zip.

**1.5.0** (2026-12-03): a new stack look (a full, rolling column that swells with each beat and holds together behind a moving train), and smoke and steam kept out of the wind and under the roof in tunnels. The owner tuned and accepted the look on private builds; clones of the game checked the tunnels on earlier builds. Not run before packaging: VR, and this exact zip.

**1.4.0** (2026-12-02): smoke from both of a double stack's chimneys (the FEF-3 and the S484-840), smoke held under roundhouse roofs, and API version 4, with which a locomotive maker can place a double stack's chimneys. An automated run in a clone of the game ran an earlier build of the two stacks (job 3580). Not run in game before packaging: this exact zip, this mod alone, VR, and multiplayer.

**1.3.2** (2026-11-27): less memory allocated every frame by the plume's weather and the steam around the engine, for smoother frame times. The owner played private builds of this code with Realistic Firing on his desktop (1.26.0.1029 to 1.26.0.1042). Not run in game: this exact zip, VR, and multiplayer.

**1.3.1** (2026-11-21): smoke and steam no longer hang still in the air after a boiler explosion; what was in the air drifts off and fades. Checked in a clone of the game on a test build beside Realistic Firing (job 3186). Not run in game: this exact zip, VR, and multiplayer.

**1.3.0** (2026-11-21): the plume follows the air: it swirls as it rises, bends more in the wind higher up, levels off under a calm dawn's inversion, and its steam stays white and lingers in the game's fog; new Steam visibility and Plume wind sliders, and Heat shimmer switched without a restart; without Realistic Firing, Custom Car Loader oil burners throw no cinders; and performance and bug fixes. Isolated game runs on a clone of the game, with a player's list of 26 mods, ran a build of it beside Realistic Firing 1.25.0 and alone: a lit S282 standing and running in clear air and in fog, the sliders and Heat shimmer changed live, its smoke reader set up again, the S484-840, the S2102-870 and the Santa Fe 2901's oil burner, and Realistic Firing's fires and stack measurements reaching it. Not run in game: an engine with more than one smoke reader (none of the engines tried has one), VR, and multiplayer.

**1.2.2** (2026-11-17): the settings put the most used first (smoke quality and season, then steam around the engine, heat shimmer, and custom smoke effects), with short labels and the details as tooltips, in Unity Mod Manager's window and the Comms Tablet's Settings app. The public build leaves out the plume test bed and captures and the logging switches: it logs each plume's setup, and errors. Their order, labels, and tooltips were checked by the adapter checks, and a settings file saved by 1.2.1 loaded whole. Not run in game: this exact zip, the settings window by eye, VR, and multiplayer.

**1.2.1** (2026-11-13): a hotfix: the steam around the engine follows its valve, so a blowdown cracked open blows a little and one wide open blows hard, whatever was opened first; the same for the whistle, safety valves, dynamo, and a cracked cylinder. An isolated game run opened the blowdown on a steamed S282 and FEF-3 to 10 % and 100 % in both orders, with Realistic Firing, which draws the same steam. Not run in game: this mod alone, this exact zip, VR, multiplayer, and the other sources at part opening.

**1.2.0** (2026-11-13): the chimney's exhaust let out beat by beat and attached at the stack's rim, white from the rim in damp air, and no longer in two colors on a smoky start; the engine's steam drawn behind the smoke where it is behind it; and an Auto smoke quality. The owner played private builds with the exhaust changes on the S282, with Realistic Firing. Isolated game runs on a clone of the game captured the exhaust with this mod drawing beside Realistic Firing, at High and Medium, and ran Auto stepping the smoke down and back up. Not run in game: this exact zip, this mod alone without Realistic Firing, engines other than the S282, VR, and live multiplayer.

**1.1.0** (2026-11-11): the engine's own steam drawn as the plume is, by the weather; better frame rates from the chimney smoke; and smoke and steam no longer lit by a set sun. The owner played the engine steam on the S282 in game, with Realistic Firing, in three private previews, and isolated game runs on a clone of the game captured it, at dusk among them. The frame-rate work was timed in game against Realistic Firing 1.17.9's plume on the code before it joined the engine steam; the joined build was checked by its builds and tests. Not run in game: this mod alone without Realistic Firing, engines other than the S282, the steam in a tunnel, VR, and live multiplayer.

**1.0.3** (2026-11-01): faint smoke and steam complete their fade. Verification is offline: model tests, adapter checks, builds and package checks. This fix has not been run in game, in VR or in live multiplayer.

**Realistic Firing's stack effects, for the stock locomotives.** This is
the same chimney smoke and steam as Realistic Firing, built from the same
code, as a mod of its own. It reads the game's own firebox, so it works on
the stock S282 and S060 (and Custom Car Loader steam engines) without
Realistic Firing or its firing simulation: a puff on every exhaust beat,
thrown up by the blast and rising as a buoyant plume that spreads, thins,
and drifts with the wind, its color taken from the fire and its white
steam from the weather.

![The stock S282 slogging up a grade at a frosty dawn](https://raw.githubusercontent.com/Specter242/DVRealisticStackEffects/main/images/realistic-stack-effects-promo.jpg)

## Install

Requires Unity Mod Manager 0.28.2 or newer. Tested on Derail Valley Build 99.

1. In Unity Mod Manager, open the Mods tab and install this zip, or
   extract the `RealisticStackEffects` folder into the game's `Mods` folder.
2. Start the game. The settings are in Unity Mod Manager's window
   (Ctrl+F10).

## What you see

- **A puff on every beat**, timed to the cylinders. Working hard, the
  puffs are thrown high in a narrow jet before they slow and billow;
  drifting, the stack goes quiet.
- **A plume that rises on its own heat**, hundreds of feet in still air,
  bent over by the wind and by the train's speed, swirling and spreading
  and thinning as it ages, and levelling off under a calm dawn's
  inversion. Under a tunnel's roof it spreads along the roof instead.
- **Smoke colored by the fire.** A well-drawn fire shows a faint haze; a
  fire short of air smokes gray; a fresh shovelful smokes out dark for a
  few seconds, then clears. With plenty of air the stack runs clear.
- **Steam that follows the weather.** Little white on a hot, dry
  afternoon; big, lingering plumes on a damp dawn, in the rain, in the
  game's fog, or in winter. With DV Seasons running, its season's
  temperature is used.
- **Heat shimmer** over a clean stack, and **cinders** on hard beats.
- **Steam around the engine:** the dynamo's, the cylinder cocks', the
  safety valves', the whistle's, the glands', and small leaks' steam,
  drawn as the plume is and by the same weather: long white trails on a
  frosty day, little or nothing on a hot, dry one.

## Engines

Every steam locomotive with the game's own chimney smoke, fired the
game's own way: the S282 and S060, and Custom Car Loader steam engines.
Each reads its own firebox:
how much smoke it makes, its heat, the air through it, and the coal
landing on it. Without Realistic Firing, a Custom Car Loader oil burner
throws no cinders.

Locomotive and mod authors:
[API.md](https://github.com/Specter242/DVRealisticStackEffects/blob/main/API.md)
explains chimney dimensions and how to feed the plume from your own mod.

## With Realistic Firing

With Realistic Firing 1.16.0 or newer installed too, this mod draws the
smoke on every engine, and Realistic Firing feeds it the realistic fire:
its soot and smoke-out zone by zone, a stoker's lost fines and a shaken
grate's cinders, an oil burner's haze, a melted fusible plug's steam, and
wet steam from cold cylinders. Its smoke settings then give way to this
mod's. With an older Realistic Firing, this mod stays off and Realistic
Firing draws the smoke as before, until it is updated.

## Settings

Each setting's details show when you point at its **?**.

- **Smoke quality** changes live. High keeps full detail. At 1080p and
  1440p, Medium uses half as many smoke particles and Low uses a quarter.
  At 8 million pixels or more (about 4K), both can draw at half resolution.
  When they do, Medium keeps all the particles and Low keeps half. VR and
  forward rendering always use the full-resolution settings. **Auto** starts
  at High and lowers the quality only while the game runs under 45 frames a
  second with smoke in the air and the lower quality helps. It raises the
  quality again when the frame rate recovers.
- **Season** for the steam's air, when DV Seasons isn't running.
- **Steam visibility** (0.5×–2.0×, default 1.0×): scales how strongly the
  chimney's exhaust steam shows in the air, live; 1.0× follows the
  weather, while steam around the engine continues to follow the weather
  directly.
- **Plume wind** (0×–2.0×, default 1.0×): scales how strongly the
  weather's wind drifts the plume, live; 1.0× is normal, 0× is still air.
- **Heat shimmer**: shimmer above a clean stack, toggled live (needs
  custom smoke effects).
- **Firebox and yard lighting on smoke** lets nearby lamps and the open
  fire door light the underside of the plume from dusk to dawn. It starts
  on and can be switched off while playing. Requires custom smoke effects.
- **Steam around the engine** (restart required): off, the game's own
  puffs stay.
- **Custom smoke effects** (restart required): off, the plume drives the
  game's own smoke particles.

## Multiplayer

Draws only, so each player can run it or not; nobody else needs it. On a
guest it reads the host's engines; a guest's own shovelfuls smoke out,
another player's show in the fire's smoke.

## Building from source

Build with the .NET 10 SDK against your own installed game's assemblies:

```sh
dotnet build RealisticStackEffects.slnx -c Release -p:DvInstallDir="/path/to/Derail Valley"
dotnet test tests/RealisticStackEffects.Core.Tests -c Release
scripts/check-adapter.sh    # the stock firebox read as the game works it out (needs Mono)
scripts/build-fx.sh         # the effects bundle (Unity 2019.4.40f1, Python 3 with NumPy and Pillow)
scripts/check-assets.sh     # the bundle across Unity's scene and asset cleanup
scripts/package.sh          # test, build, and zip a release into dist/
```

`src/RealisticStackEffects.Shared` is the plume's source, shared with
Realistic Firing, which builds its own copy; `src/RealisticStackEffects`
is this mod, with its contract for other mods' fires
(`RealisticStackEffects.Api.StackSources`).

## License

MIT; see LICENSE. Source: https://github.com/Specter242/DVRealisticStackEffects
