# Third-party notices

The project's own code, docs and art are under the GNU General Public License v3.0 or later ([`LICENSE`](LICENSE)).
This file lists what is **not** the project's own work, under which terms it is used, and who to credit.

## Libraries shipped in the release builds
The Windows builds are self-contained, so they include the .NET runtime and these NuGet packages. All licences
below are compatible with GPL-3.0.

| Component | Licence | Source |
|---|---|---|
| .NET runtime and base libraries | MIT | https://github.com/dotnet/runtime |
| System.IO.Ports, System.Management | MIT | https://github.com/dotnet/runtime |
| Serilog, Serilog.Sinks.Console, Serilog.Sinks.File | Apache-2.0 | https://github.com/serilog |

Test-only packages (not shipped): xunit and xunit.runner.visualstudio (Apache-2.0), Microsoft.NET.Test.Sdk (MIT).

## Community reference data
These files were published by their authors on public forums and shared documents **without a stated licence**.
They are included as factual reference data, with credit, to help owners configure their own vehicles. The project's
GPL does not relicense them: their authors keep their rights. If you are an author and want an entry changed or
removed, open an issue and it will be done.

| Path | Source and credit |
|---|---|
| `community-db/f150-asbuilt/` | Livnitup / f150forum "FORScan 2015-2020 F150s" As-Built spreadsheet (Common tab revised 10/29/22) |
| `community-db/f150-2021plus-asbuilt/` | Livnitup, "FORScan - 2021-26 F150" spreadsheet (f150forum / f150gen14) |
| `community-db/f150-2009-2014-asbuilt/` | jdunk54nl, f150forum thread "FORScan applications"; module table credited to EpicCowlick |
| `community-db/livnitup-forscan-tutorial/` | Livnitup, "FORScan Tutorial" (Google Doc, updated 6/14/26) |
| `community-db/ford-module-acronyms/` | "FORScan Programming Modules Acronyms-Abbreviations" community list (updated May-20-2019) |
| `docs/GUIDE.md` (parts) | Adapted from Livnitup's "FORScan Tutorial" (credit in the guide) |
| `docs/ford-data-parameters/` | A Ford data-parameter list supplied by the maintainer, 2026-11-16. Original publisher not recorded yet; treated as reference data, not GPL |

Each folder's own `README.md` has the exact source link and date.

## Trademarks
OBDLink, Ford, F-150, FORScan, UCDS, SYNC and other product names are trademarks of their respective owners. They
are used only to say what this tool works with or is compared to. The project is not affiliated with or endorsed by
any of them, and no third-party logo appears in the code, docs or art.

## Project art
The app icon (`assets/icons/`), the dashboard backgrounds (`assets/backgrounds/`, generated, see `PROVENANCE.txt`),
the README banner and social preview (`docs/assets/`, original pixel art, no fonts) and the screenshots
(`docs/screenshots/`) are the project's own work, under GPL-3.0-or-later.
