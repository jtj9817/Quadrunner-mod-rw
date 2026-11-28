<div align="center">

![Quadrunner: stable-dispatched sci-fi robodogs for RimWorld 1.6](docs/banner.png)

**Robot dogs that run your colony's chores: Quadrunners haul, clean, supply construction and carry riders; Medirunners rescue the downed and fight fires; Combatdogs defend the colony across four upgrade tiers.**

[![RimWorld 1.6](https://img.shields.io/badge/RimWorld-1.6-f5a623?style=flat-square)](https://rimworldgame.com/)
[![Version 0.2.0](https://img.shields.io/badge/Version-0.2.0-blue?style=flat-square)](https://github.com/jtj9817/Quadrunner-mod-rw/releases/tag/v0.2.0)
[![No DLC required](https://img.shields.io/badge/DLC-None%20Required-2ea44f?style=flat-square)](#requirements-and-load-order)
[![Requires Harmony](https://img.shields.io/badge/Requires-Harmony-7c3aed?style=flat-square)](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
[![License: MIT](https://img.shields.io/badge/License-MIT-lightgrey?style=flat-square)](LICENSE)

[Features](#features) · [Demos](#demos) · [Costs](#research-crafting-and-costs) · [Requirements](#requirements-and-load-order) · [Installation](#installation) · [Compatibility](#compatibility-and-known-issues) · [Development](#development) · [License](#credits-and-license)

</div>

---

![Two Quadrunners leave their stable on their own: steel goes to a blueprint and frame, gold to the stockpile, and the dirt gets cleaned](docs/demos/haul-and-clean.gif)

## Hearthline Robotics

*"A good dog for a bad world."*

Hearthline supplies remote settlements with locally serviceable utility, rescue and security robodogs. Its armed range is marketed as "settlement assurance". You build one **Quadrunner stable**, assemble dogs at its bills, and from then on they find work, charge and repair themselves. The stable's information card, every dog model, the field consumables and the built-in weapons each have their own flavor text, followed by practical instructions.

## Features

| | Model | Role | What it does |
| --- | --- | --- | --- |
| <img src="Textures/Quadrunner/Pawns/Quadrunner/Quadrunner_east.png" width="40" alt="Quadrunner"> | **Quadrunner** | Utility | Surveys the revealed map when idle and reports work within 15 cells to a shared network. Hauls to storage, delivers construction materials, cleans Home, carries a colonist as a mount (ridden move speed 7 vs. 4.8 base) and brings powered-down dogs home. Its integrated water hose washes Home-area patches of four or more blood/firefoam or animal-filth tiles in bands about 11 cells wide and 7 deep. |
| <img src="Textures/Quadrunner/Pawns/Medirunner/Medirunner_east.png" width="40" alt="Medirunner"> | **Medirunner** | Rescue & firefighting | Carries downed colonists, guests, prisoners and colony animals to suitable beds, worst bleeding first, also during raids. Its foam sprayer then fights Home-area fires from fire to fire (2% battery per burst), and it stays on alert through thunderstorms. A stable's **Dispatch Rescuedogs** button retries waiting rescues at once. |
| <img src="Textures/Quadrunner/Pawns/Combatdog/Combatdog_east.png" width="40" alt="Combatdog Tier 1"> | **Combatdog, Tier 1** | Melee defense | Answers attack pings and raids with two 13-damage claws. Follows patrol waypoints, or takes direct orders when drafted. |
| <img src="Textures/Quadrunner/Pawns/CombatdogTwo/CombatdogTwo_east.png" width="40" alt="Combatdog Tier 2"> | **Combatdog, Tier 2** | Rifleman | Built-in assault rifle or LMG, chosen in **Overview**. |
| <img src="Textures/Quadrunner/Pawns/CombatdogThree/CombatdogThree_east.png" width="40" alt="Combatdog Tier 3"> | **Combatdog, Tier 3** | Pack leader | 1.5× base chassis speed and a rifle or LMG, plus an automatic tear gas launcher. Leads nearby mixed-tier packs that focus one enemy, then retarget when it falls. |
| <img src="Textures/Quadrunner/Pawns/CombatdogFour/CombatdogFour_east.png" width="40" alt="Combatdog Tier 4"> | **Combatdog, Tier 4** | Heavy assault | 1.75× base chassis speed and a fixed arsenal: paired charge rifles at range, paired chain shotguns up close, an automatic smoke launcher and an automatic tear gas launcher. |
| <img src="Textures/Quadrunner/Buildings/Stable_south.png" width="40" alt="Quadrunner stable"> | **Quadrunner stable** | Home base | 15 shared docking slots, assembly/rebuild/upgrade bills, an **Overview** tab with each dog's battery, health and activity, and live dock lights. Docked dogs charge and repair while it has power. |
| <img src="Textures/Quadrunner/Items/Battery.png" width="40" alt="Robodog battery"> <img src="Textures/Quadrunner/Items/RepairKit.png" width="40" alt="Robodog repair kit"> | **Battery & repair kit** | Field service | Colonists bring a battery to a powered-down dog (full charge) or a repair kit to one below 70% health (injuries removed; missing parts stay missing). |

**Batteries and charging.** Every model travels about **3,500 cells** on a full charge. Dogs seek a charger at **10%** and power down at **0%**; a working Quadrunner drains twice as fast during raids. Besides the powered stable, dogs charge in safe, roofed indoor rooms with a power conduit on a network that has stored battery energy. Spots near wind turbines are skipped (6 cells by default, 0–15 in mod settings).

**Coordination.** A surviving stable coordinates every robodog on its map; without one, the newest active dog takes over. Work goes to the nearest available dog by travel cost. When hostiles appear, normal work stops, cargo is dropped safely and workers dock while Combatdogs deploy (twice as fast while out) and Medirunners keep rescuing. Afterwards, Quadrunners and Medirunners recover downed Combatdogs and their wrecks first. Peacetime paths avoid known traps.

**Rebuilding.** Wrecks rebuild at the stable. A Combatdog wreck rebuilds automatically without colonist labor once **50 steel and 25 plasteel** are delivered into the 3×3 area around the stable's interaction cell; it keeps its name, tier and weapon choices. Other wrecks use their **Rebuild** bills.

## Demos

Recorded from the mod's built-in test scenarios using [`tools/record-demo.sh`](tools/record-demo.sh), in an isolated test instance with the UI hidden. Clips marked "1.5×" or "2.5×" play faster than recorded (the test instance renders in software, so even normal speed records slower than real time).

### Hauling, construction and cleaning

Two Quadrunners supply a blueprint and frame with steel, carry gold to the stockpile and clean the dirt, then survey further out and haul what they discover (1.5×).

![Two Quadrunners hauling steel to construction, gold to a stockpile and cleaning dirt next to their stable](docs/demos/haul-and-clean.gif)

### Riding

A colonist mounts a Quadrunner and rides to a destination, dismounting on arrival (2.5×).

![A colonist riding a Quadrunner across open ground and dismounting at the destination](docs/demos/riding.gif)

### Carry home

A healthy Quadrunner fetches a powered-down dog from the field and carries it back to the stable to charge (1.5×).

![A Quadrunner walking out to a powered-down dog, picking it up and carrying it into the stable](docs/demos/carry-home.gif)

### Water hose

The Quadrunner's hose washes a large blood patch in wide bands instead of tile by tile (2.5×).

![A Quadrunner spraying a wide blood patch clean in broad bands](docs/demos/hose-spray.gif)

### Rescue

A Medirunner, tail siren flashing, ducks under a downed colonist, flips them onto its back and runs them to bed (2.5×).

![A Medirunner with a flashing tail siren flipping a downed colonist onto its back and carrying them to a bed](docs/demos/medirunner-rescue.gif)

### Triage

Three colonists are down during a raid, bleeding at different rates; one Medirunner brings the fastest-bleeding to bed first (1.5×).

![One Medirunner carrying three downed colonists to bed one after another](docs/demos/triage.gif)

### Firefighting

Medirunners foam Home-area fires one after another without returning to the stable between them (1.5×).

![Medirunners spraying foam on a series of fires](docs/demos/firefighting.gif)

### Combat animation

A Tier 4 fires braced against its recoil while a Tier 1 pounces on a raider and bites (2.5×).

![A Tier 4 Combatdog firing at a distant raider while a Tier 1 Combatdog lunges at a nearby one](docs/demos/combat-animation.gif)

### Tier 4 arsenal

A Tier 4 engages raiders with its paired charge rifles at range, then its paired chain shotguns up close (1.5×).

![A Tier 4 Combatdog shooting raiders with charge rifles, then chain shotguns](docs/demos/tier-4-arsenal.gif)

### Tear gas and smoke

Four Tier 4s facing a hostile group: tear gas lands on the enemy and smoke on the approach, with at most three dogs popping smoke per window (2.5×).

![Four Tier 4 Combatdogs launching tear gas at a hostile group and smoke between them](docs/demos/tear-gas-smoke.gif)

### Automatic rebuild

A Combatdog wreck waits at the stable for its delivered steel and plasteel, then the stable rebuilds it with no colonist involved (1.5×).

![A Combatdog wreck beside the stable being rebuilt into a working Combatdog](docs/demos/auto-rebuild.gif)

## Research, crafting and costs

Everything unlocks with **Microelectronics**. Build the **Quadrunner stable** from the **Misc** tab (150 steel, 4 components; 4,000 work; 3×2; needs 200 W). Colonists work its bills under **Crafting**.

| Bill | Ingredients | Work |
| --- | --- | ---: |
| Assemble Quadrunner | 80 steel, 30 plasteel, 1 advanced component | 3,000 |
| Assemble Medirunner | 80 steel, 50 plasteel, 2 advanced components | 3,500 |
| Assemble Combatdog | 100 steel, 50 plasteel, 2 advanced components | 4,000 |
| Upgrade Combatdog to Tier 2 | 100 steel, 75 plasteel, 2 advanced components | 3,000 |
| Upgrade Combatdog to Tier 3 | 150 steel, 100 plasteel, 3 advanced components | 4,000 |
| Upgrade Combatdog to Tier 4 | 200 steel, 150 plasteel, 4 advanced components | 5,000 |
| Rebuild Quadrunner | wreck, 40 steel, 15 plasteel | 1,500 |
| Rebuild Medirunner | wreck, 40 steel, 25 plasteel | 1,750 |
| Rebuild Combatdog (any tier) | wreck, 50 steel, 25 plasteel | 2,000 |
| Make robodog battery | 20 steel, 1 component | 800 |
| Make robodog repair kit | 30 steel, 10 plasteel | 800 |

Upgrades are ordered from the stable's **Overview** tab.

### Combatdog tiers

| Tier | Health scale | Armor (sharp / blunt) | Move speed | Weapons |
| --- | ---: | ---: | ---: | --- |
| 1 | 1.6 | 30% / 15% | 4.8 | Two claws (13 dmg), head (7 dmg) |
| 2 | 2.0 | 40% / 20% | 4.8 | Assault rifle *or* LMG |
| 3 | 2.0 | 70% / 40% | 7.2 | Assault rifle *or* LMG; tear gas launcher |
| 4 | 2.5 | 100% / 60% | 8.4 | Paired charge rifles; paired chain shotguns; smoke launcher; tear gas launcher |

Quadrunners and Medirunners have a 1.2 health scale and 20% / 10% armor. Every model has 100% heat armor, full toxic resistance, zero psychic sensitivity and zero flammability. Combatdogs move twice as fast while deployed.

| Built-in weapon | Projectile damage | Burst | Range |
| --- | --- | ---: | ---: |
| Assault rifle | 11 | 3 | 30.9 |
| LMG | 12 | 6 | 25.9 |
| Charge rifles (paired) | 16, 35% armor penetration | 3 | 27.9 |
| Chain shotguns (paired) | 18, 14% armor penetration | 3 | 20.9 |
| Smoke launcher | smoke, radius 2.4 | 1 | 23.9 |
| Tear gas launcher | tear gas cloud, radius 3.9 | 1 | 19.9 |
| Foam sprayer (Medirunner) | firefoam | 41 | 14.9 |

Tear gas blinds organic pawns standing in the cloud, colonists included; robodogs are machines and unaffected. The smoke and tear gas launchers fire every 15 seconds at most. When three or more Tier 4s stand within 15 cells of each other, at most three of them pop smoke per 15-second window; tear gas is never capped. Built-in guns never drop as loot.

## Requirements and load order

- RimWorld **1.6**
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) ([GitHub](https://github.com/pardeike/HarmonyRimWorld/releases/latest))
- No DLC required.

Load order: **Harmony → Core → Quadrunner**.

## Installation

Quadrunner is not on the Steam Workshop. Download the packaged mod from [GitHub Releases](https://github.com/jtj9817/Quadrunner-mod-rw/releases), extract the `Quadrunner` folder into RimWorld's `Mods/` directory, enable **Harmony**, **Core** and **Quadrunner** in that order, and restart the game.

A source checkout or GitHub's "Source code" ZIP is **not** a playable package: compiled assemblies are not tracked in Git. To build one yourself, see [Development](#development).

## Compatibility and known issues

- Tested with Core and Harmony only. DLC-enabled configurations and other mod combinations have not been verified.
- Nine gameplay Harmony patches (plus one that only changes the map of a dev quicktest) reach vanilla code without a virtual hook: robodog path costs around traps, rescue/bed eligibility, kidnapping, construction, dynamic components, player control, and rider/animation draw positions. Mods that patch the same methods may conflict.
- The saved-game package ID is `josh9817.quadrunner`; it stays fixed so existing saves keep loading.
- This is a personal mod with public source. Issues, pull requests and discussions are disabled, and no support is offered.

### Removing Quadrunner from a save

**Do not simply disable the mod on a save that contains its dogs or buildings.** Instead:

1. With the colony loaded and Quadrunner still enabled, open **Options → Mod settings → Quadrunner** and choose **Prepare save for removing Quadrunner...**.
2. It writes a backup, `QR_before_removal_<timestamp>`, then removes all Quadrunner content (riders, patients and cargo are released first; nothing is refunded) and writes a cleaned save, `QR_removed_<timestamp>`.
3. **Quit without saving again**, disable Quadrunner, restart and load the cleaned save. The changed-mod-list warning is expected.

If preparation reports a failure, keep the mod enabled and reload the backup. An independent check loaded a cleaned save with no Quadrunner assembly present, ticked 600, saved, reloaded and ticked another 600 with zero new errors. That check last ran on 2026-10-29 against package build `19a6150` ([test log](docs/test-runs.md)). It has **not** been re-run for v0.2.0.

## Development

The mod is built and tested by the scripts in [`tools/`](tools/) (registered in [AGENTS.md](AGENTS.md#tools)): `tools/build.sh` lints the Defs and builds the assembly into `1.6/Assemblies`, and `tools/package.sh` produces the installable `dist/Quadrunner` folder from a clean committed tree. Requirements: the .NET SDK, Python 3, and RimWorld 1.6 with Harmony at the paths in `tools/env.sh`; the test tools also need Xvfb, xdotool, ImageMagick and ffmpeg, and texture export needs Inkscape.

Every feature is proven by a scenario in `Source/Quadrunner/Scenarios*.cs`. `tools/autotest.py run "<scenario names>"` builds, runs those scenarios in an isolated RimWorld instance on a private virtual display (its own profile, never the player's) and diffs its error log against a vanilla baseline. Results are logged in [docs/test-runs.md](docs/test-runs.md). In Dev mode, the same scenarios are under **Debug actions → Quadrunner**; they change colony state, so use a disposable map.

Original SVG sources are in [`Art/`](Art/); `tools/export-textures.sh` exports the PNG textures, and the banner comes from [`Art/Docs/banner.svg`](Art/Docs/banner.svg).

- Design snapshot: [docs/design.md](docs/design.md)
- Changelog: [docs/CHANGELOG.md](docs/CHANGELOG.md)
- Plans and decisions: [docs/plans/](docs/plans/)

## Credits and license

Code, artwork and textures by **jtj9817**; all art is original. Uses [Harmony](https://github.com/pardeike/Harmony) by Andreas Pardeike. RimWorld is © Ludeon Studios; this mod is not affiliated with Ludeon.

Released under the [MIT License](LICENSE).
