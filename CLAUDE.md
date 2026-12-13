# Claude: OBD-II Scan Tool session rules

@AGENTS.md

- **Roles:** OSPE owns the main code base, OUIE owns the main UI.
- **Work:** one topic per branch `claude/<topic>`, PR into the default branch; keep CI green
  (`ci.yml`). Git and tooling: agent-rules §6.
- **Safety first:** never add protocol bytes that aren't confirmed against a vehicle or a published
  public spec; anything that writes to a module stays behind write mode and the owner's explicit yes.

- **Letters:** at start and after each task, `python3 tools/letters.py inbox OSPE OUIE` in a Claudius-Maximus clone;
  procedure in agent-rules §5.
