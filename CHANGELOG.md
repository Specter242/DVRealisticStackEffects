# Changelog

## 1.6.1 (2026-12-31)

- Smoke and steam follow Murphy Branch tunnel arches and stay under roundhouse roofs.
- Steam flows around the boiler and cab of the S282 and S060.

## 1.6.0 (2026-12-31)

- Nearby yard lights and the glow from an open fire door light the underside of the smoke at night. You can turn this off in settings.

## 1.5.9 (2026-12-24)

- Less stutter from smoke and steam, most of all with several steam engines about.

## 1.5.8 (2026-12-23)

- Light smoke and dynamo steam trail downwind. Small valve leaks form a continuous wisp.
- Smoke fades into valley fog with distance.
- Cylinder steam follows the active wheel arrangement when you change a Rearranged S282 layout.

## 1.5.7 (2026-12-16)

- The exhaust starts lower in short chimneys, so the plume leaves the
  stack.

## 1.5.6 (2026-12-12)

- Rearranged S282: the stack chuffs for every set of drivers on the
  articulated, duplex, and triplex engines, not only the main one.

## 1.5.5 (2026-12-10)

- The stack smoke costs much less to draw on the graphics card, for
  higher frame rates with the same look.
- Stack smoke fades out more smoothly, and a thin plume's last haze
  clears a little sooner.
- Plumes out of view cost less, for a slightly higher frame rate.
- Fixed the stack smoke in single-pass VR.
- Fixed two patches failing to load with Harmony 2.4.3.

## 1.5.3 (2026-12-07)

- When a smoky fire is worked hard, the stack shows white steam beside
  its dark smoke before they mix.
- The heat shimmer over the stack is a little stronger, and it stays with
  a light haze or a steamy stack; only thick, billowing smoke hides it.

## 1.5.2 (2026-12-05)

- Fixed the stack smoke not showing on some custom locomotives, such as
  the BR95.

## 1.5.1 (2026-12-04)

- The stack smoke costs less to draw, for higher frame rates with the same
  look. Below 4K, Medium and Low draw the smoke at full resolution with
  fewer particles, which is faster there.
- Fixed a fast engine's beats sometimes dropping a smoke surge.

## 1.5.0 (2026-12-03)

- **A new stack look:** the smoke leaves the chimney as a full, rolling
  column that swells with each beat and holds together behind a moving
  train; coal smoke billows as the steam does.
- The weather's wind no longer blows smoke or steam about inside tunnels,
  and smoke no longer rises through a tunnel's roof.

## 1.4.0 (2026-12-02)

- **Double stacks:** the FEF-3 and the S484-840 smoke from both chimneys.
  Locomotive makers can place a double stack's chimneys where the model has
  one smoke emitter (API version 4; see API.md).
- Smoke gathers under a roundhouse's roof and spreads out beneath it.

## 1.3.2 (2026-11-27)

- Smoother frame times: less memory churned every frame.

## 1.3.1 (2026-11-21)

- Bug fixes.

## 1.3.0 (2026-11-21)

- **The plume follows the air.** It swirls as it rises, bends more in the
  wind higher up, levels off under a calm dawn's inversion, and in the
  game's fog its steam stays white and lingers.
- **New settings:** Steam visibility and Plume wind sliders; Heat shimmer
  now turns on and off without a restart.
- Without Realistic Firing, Custom Car Loader oil burners no longer throw
  cinders.
- Performance improvements and bug fixes.

## 1.2.2 (2026-11-17)

- The settings are tidier: smoke quality and season first, then steam
  around the engine, heat shimmer, and custom smoke effects, with short
  names and the details as tooltips (point at each one's **?**).

## 1.2.1 (2026-11-13)

- Fixed: steam around the engine follows its valve. A blowdown cracked open
  blows a little and one wide open blows hard, whatever you opened first;
  the same for the whistle, safety valves, dynamo, and a cracked cylinder.

## 1.2.0 (2026-11-13)

- **The chimney's exhaust looks more like the real thing.** Each beat's
  steam leaves as a burst that dies away, where it left all at once: at
  slow, hard beats the plume starts at the stack's rim, not some metres
  over it. In damp air its steam is white from the rim up, and a smoky
  start no longer comes out of the stack in two colors.
- **New: Auto smoke quality.** Smoke quality has a fourth choice. Auto
  draws the smoke at High and lowers it only while the game runs under 45
  frames a second with smoke in the air and the lower quality helps, then
  raises it again when the game runs well. High is still the default.
- The steam around the engine is drawn behind the chimney's smoke where
  it is behind it, where it showed in front of the smoke from every side.

## 1.1.0 (2026-11-11)

- **New: steam around the engine.** The dynamo, cylinder cocks, safety
  valves, whistle, glands, and small leaks now steam like the chimney's
  plume, by the weather: long white trails on a frosty day, little or
  nothing on a hot one. It needs Custom smoke effects; turn it off with
  Steam around the engine in the settings (restart required). With
  Realistic Firing 1.18.0, its booster and injector-overflow steam are
  drawn too.
- **Better frame rates.** The chimney smoke now costs about half as much
  for the engine you are on and far less for engines out of view or far
  away, and no longer gets heavier when the frame rate falls under 60.
- Smoke and steam no longer stay lit by the sun after it has set.

## 1.0.3 (2026-11-01)

- Faint smoke and steam fade out instead of disappearing at the cutoff.

## 1.0.2

- **Fixed:** the white steam faded away on a warm day, most of all with the
  regulator eased. A summer afternoon now keeps a short white at the stack,
  and easing the regulator no longer takes it away.
- **Fixed:** an engine could pile up duplicate chimney effects over time,
  thickening the smoke and slowing the game down.
- **Heat shimmer:** now drawn before the smoke, so it no longer roughens the
  plume's edges, and it shares TurboTurbo's: with both mods installed, the
  plumes no longer get holes.

## 1.0.1

- **Mod list:** Unity Mod Manager's home page link now opens the Nexus page.
- **Fixed:** when the train slowed or stopped, the smoke it had left behind
  drew back in and hung in the air along the line, and smoke left below the
  stack, past a crest, was carried along with the train.
- **Smoke quality:** Medium and Low now also drop the faintest smoke at the
  plume's far end, the biggest cost on a slower graphics card.

## 1.0.0

- **First release:** Realistic Firing's chimney smoke and steam on every
  steam locomotive, on its own. A puff on every exhaust beat, a buoyant
  plume that spreads and drifts with the wind, smoke colored by the fire,
  white steam that follows the weather and DV Seasons, heat shimmer,
  cinders, and smoke held under tunnel roofs.
- **A fresh shovelful smokes out** on the game's own firebox: dark for a
  few seconds, then clearing, sooner on a hard-worked fire.
- **Works with Realistic Firing 1.16.0 or newer**, which feeds it the
  realistic fire.
