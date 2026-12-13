# Rules for AI collaborators — OBD-II Scan Tool

The owner owns the project. This file sets the collaboration rules and the project's place in the org;
project detail lives in [`README.md`](README.md) and [`PLAN.md`](PLAN.md).

## Place in the org
- **The owner** — owner.
- **Claudius Maximus** — general overseer of all of the owner's interconnected projects; works for the owner
  only. It may act on behalf of any agent here (owner, manager, engineers, helpers): read, branch,
  push, comment, and open or merge PRs within this file's rules. What is reserved for the owner stays the owner's.
- A **standalone project** (not under the Redux Manager). Shared support from **Custom Hardware Design**.
- Roles: **OSPE** — OBD-II Senior Programming Engineer (main code base) · **OUIE** — OBD-II User
  Interface Engineer (main UI code).

## Project facts
- A Windows Scan / Diagnose / Repair (SDR) tool for OBDLink EX/MX+ (STN adapters); **Ford-only**,
  priority vehicle the 2017 F-150. C#/.NET. Licence: GPL-3.0-or-later (from 2026-12-08) — free and
  open source; intended use is an owner working on their own Ford.

## Hard rules (README is authoritative)
- **Personal use only, on a Ford the owner owns.** Not for other people's vehicles or shop use.
- **No security keys or algorithms, ever** — not shipped, collected or stored. SecurityAccess (0x27)
  uses a user-supplied seed/key plug-in only.
- **Never build** airbag/pyrotechnic deployment routines or immobilizer (anti-theft) bypass.
- **Write mode is off at every start.** Writes, routines and flashing stay behind write mode, the
  battery check and the typed confirmation; identification DIDs and As-Built blocks are refused.
- **The owner decides** anything irreversible or anything that writes to the vehicle, and the rule files
  (`AGENTS.md`, `CLAUDE.md`). Writing config or flashing can make a vehicle inoperable — back up first.
- **No secrets, ever.** No tokens, keys or credentials in the tree.
- **Source first** (the owner, 2026-12-13): before any test, vehicle session, fix or design choice, read the primary
  source (published specs such as ISO 14229 / SAE J1979, STN/ELM327 command references, Ford service information,
  captured traffic, upstream code) and check how other tools solved it; cite both. Nothing that rests on a guess runs.
- **Brevity:** result first, at most 5 lines unless the work needs more.
