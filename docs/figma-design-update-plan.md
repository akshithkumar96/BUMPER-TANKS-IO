# Bumper Tanks IO — Figma Design Update Plan

**Status:** Design concept drafted; Figma canvas update remains pending access  
**Scope:** Visual design refresh and Figma handoff; gameplay rules remain unchanged.

## Design intent

Make Bumper Tanks IO feel like a readable, high-energy arcade arena game. The player should understand the next action at a glance, see the tank and arena as the stars, and move from launch to a match with very little friction. Keep the playful bumper identity, but give gameplay UI more restraint than menus so it does not compete with combat.

The GDD's 90-second match, eight-player arena, three distinct archetypes, drag-and-release shooting, shrinking safe zone, gems, power-ups, and quick bot-fill queue remain the design anchors. This is a visual and interaction presentation update; it does not change balance, monetization rules, service behavior, or match structure.

## Proposed Figma file structure

1. **Cover & design principles** — product goals, platform targets, core design rules.
2. **Foundations** — color, type, spacing, corner and elevation tokens; readable gameplay states; icon and button rules.
3. **Components** — primary/secondary actions, archetype cards, coin and status chips, timers, health, ability control, modal, toast, and state variants.
4. **Player journey** — connected prototype from home to match, results, and rematch.
5. **Responsive screens** — desktop/WebGL and portrait mobile frames, with layouts and safe areas specified separately.
6. **Interaction and state inventory** — matchmaking, connection recovery, loading/empty/error/success, consent choice, and reward verification.

## Screens to design

| Screen | Desktop/WebGL | Mobile | Key decisions |
|---|---:|---:|---|
| Home / hangar | 1440×900 | 390×844 | Put the tank preview and **Play** first; make selected archetype obvious; keep coins, garage, leaderboard, and privacy choice easy to find without crowding the play action. |
| Archetype selection | 1440×900 | 390×844 | Compare Speedy Bumper, Heavy Dozer, and Ricochet Spinner by role, speed, mass, weapon, and ability; selection must be clear and persistent. |
| Matchmaking | 1440×900 | 390×844 | Show queue progress, cancel/back path, and when bot-fill begins; avoid implying a full human lobby when bots filled slots. |
| Active match HUD | 1440×900 | 844×390 landscape plus 390×844 portrait exploration | Protect arena visibility; prioritize health, phase/time, gems/eliminations, ability cooldown, and connection/retry status; map steering and aim/fire affordances to touch. |
| Sudden death | 1440×900 | 844×390 landscape | Strongly call out shrinking safe zone and doubled gem value while keeping immediate combat information legible. |
| Match results | 1440×900 | 390×844 | Explain placement/reward, show the verified 2× offer only when available, make Play Again primary, and expose a clear exit. |
| Garage / cosmetics | 1440×900 | 390×844 | Preview equipped paint/trail/flag/sound; distinguish owned, equipped, and purchasable items and show price and balance before purchase. |
| Scores / leaderboard | 1440×900 | 390×844 | Make loading, empty, and retry/error states part of the same design. |

## Visual direction proposal

- **Tone:** toy-like mechanical sport, punchy and friendly; avoid a military or realistic combat feel.
- **Hierarchy:** tank and play/match action first; match-critical information second; progression and service details third.
- **Palette:** deep ink/navy arena chrome, warm off-white text surfaces where needed, and distinct cyan, amber, and magenta archetype accents. Reserve red for danger and shrinking-boundary warnings. Validate contrast before finalizing values.
- **Shape language:** sturdy rounded-rectangle controls and compact scoreboard geometry; limited pill chips for status. Keep cards flat enough that gameplay is not buried under nested panels.
- **Typography:** condensed display face for short arcade headings and a highly legible neutral sans for control labels, timers, and mobile HUD values. Choose exact fonts after checking Unity/WebGL availability and licensing.
- **Motion:** short, purposeful feedback for tank selection, queue transitions, impact, phase warnings, and reward confirmation; include reduced-motion variants.
- **Accessibility:** do not use color alone for archetype or state; provide readable labels, strong focus states, large touch targets, safe-area padding, and contrast-tested critical HUD text.

## Prototype flow

`Home → Select archetype → Play → Matchmaking → Active match → Sudden death → Results → Play Again`

Include side paths for garage purchase/equip, leaderboard retry, matchmaking cancel, and online retry. Include a first-run telemetry choice without making consent block play. Rewarded-video states must distinguish offer, pending verification, success, and failure/retry.

## Delivery and review gates

1. Open the existing Figma file and inspect its current pages/components before editing. Preserve useful existing work and establish a `Bumper Tanks IO — Refresh` page or clearly named refresh section.
2. Build foundations and reusable components before arranging screens; use component variants for selection, disabled, loading, and errors.
3. Complete desktop and mobile frames, then connect the primary prototype path and recovery side paths.
4. Review at the listed viewport sizes for hierarchy, text fit, safe areas, touch-target size, and accessibility states.
5. Present the Figma link and a concise summary of changed pages, key design choices, and remaining implementation questions.

## Execution status and Figma access

The user authorized proceeding without another approval request. The desktop home-menu concept was refined once to reduce navigation glow and visual noise. Matching portrait home, matchmaking, sudden-death HUD, results, and garage concepts were created in the same toy-arena art direction. The PNG references are saved under `docs/design-assets/`:

- `bumper-tanks-home-menu-concept-v2.png`
- `bumper-tanks-mobile-home-concept-v1.png`
- `bumper-tanks-matchmaking-concept-v1.png`
- `bumper-tanks-match-hud-concept-v1.png`
- `bumper-tanks-results-concept-v1.png`
- `bumper-tanks-garage-concept-v1.png`

The Figma canvas itself has not been edited. The Figma connector appears in the plugin directory but is not installed, its design tools are not exposed in this session, and desktop-control initialization failed. Once the connector and target file are reachable, import these PNGs as references and build the page structure, editable components, responsive frames, and prototype described above. These are visual concepts, not production UI assets or a substitute for editable Figma components.
