# Contributing

Thanks for helping. The project is free software under the **GNU General Public License v3.0 or later**
([`LICENSE`](LICENSE)). The maintainer also offers separate commercial licences to anyone who wants to build a closed
or paid product on this code (README, "Licence, trademarks and credits"). That only works if the maintainer can
license every line, so outside contributions need the agreement below.

## Before you open a pull request
- Read [`README.md`](README.md) "Intended use and safety". Never add security keys or algorithms, airbag or
  immobilizer routines, or protocol bytes that aren't confirmed against a vehicle or a published public spec.
- Keep CI green (`.github/workflows/ci.yml`): `dotnet build ObdLink.sln` and `dotnet test tests/ObdLink.Core.Tests`.
- `docs/ENHANCED-UDS.md` and `docs/SERVICE-PROCEDURES.md` are generated from the code. Change the code, then run
  `UPDATE_DOCS=1 dotnet test tests/ObdLink.Core.Tests`.
- Add any third-party library or data to [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md), with its licence. Only
  GPL-3.0-compatible licences (for example MIT, BSD, Apache-2.0) for code.

## Contributor licence agreement
By opening a pull request you agree, for everything you submit to this repository:

1. **It's yours to give.** You wrote it, or you have the right to submit it, and it carries no third-party
   obligations beyond those you state in the pull request.
2. **Licence to the public.** It is licensed to everyone under GPL-3.0-or-later.
3. **Licence to the maintainer.** You also grant the repository owner (`wilcox101-maker`) a perpetual, worldwide,
   non-exclusive, royalty-free, irrevocable licence to use, change, sublicense and distribute it under any terms,
   including commercial licences. You keep your copyright.
4. **No warranty.** You provide it as is.

The pull request template has a checkbox for this. A pull request without it ticked can't be merged.

This agreement is a plain-language template, not legal advice. The maintainer may replace it with a reviewed
version; contributions already made stay under the version that applied when they were submitted.
