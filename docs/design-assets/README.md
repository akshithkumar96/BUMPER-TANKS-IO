# Bumper Tanks IO visual concepts

These six PNGs are concept references for the proposed Figma refresh. Use them as visual references when creating editable Figma frames and components; they are not production UI assets.

| File | Screen | Intended canvas |
|---|---|---|
| `bumper-tanks-home-menu-concept-v2.png` | Desktop/WebGL home and archetype selection | 16:9 landscape |
| `bumper-tanks-mobile-home-concept-v1.png` | Portrait mobile home and archetype selection | 9:16 portrait |
| `bumper-tanks-matchmaking-concept-v1.png` | Queue progress and AI backfill state | 16:9 landscape |
| `bumper-tanks-match-hud-concept-v1.png` | Active sudden-death HUD and touch controls | 16:9 landscape |
| `bumper-tanks-results-concept-v1.png` | Placement, earned coins, optional reward, rematch | 16:9 landscape |
| `bumper-tanks-garage-concept-v1.png` | Cosmetic categories, equipped item, price and equip action | 16:9 landscape |

## Proposed Figma organization

1. Create a `Bumper Tanks IO — Refresh` page and place each PNG on a clearly named reference section.
2. Build editable color/type/spacing tokens and shared buttons, chips, archetype tiles, status indicators, and panels.
3. Rebuild the screens as editable frames at desktop `1440×900`, portrait mobile `390×844`, and gameplay landscape mobile `844×390`.
4. Connect the home → matchmaking → active match → results → rematch path, plus garage entry/equip and matchmaking cancel.
5. Add connection recovery, consent, loading, empty, and error variants called out in the design plan.

The Figma canvas is not included in this repository. Direct edits require the Figma connector and target design file to be available in the active session.
