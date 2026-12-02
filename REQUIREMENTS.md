# Life Sim RPG — rebuild requirements

## Vision
Native first-person 3D open-world life simulation. No predetermined storyline, chosen protagonist, or mandatory civilization progression. Every person lives an independent life. Preserve useful C# menu/world separation and JSON persistence concepts from the original project; retire the fixed 547 BCE scenario, predetermined age/class defaults and text-only gameplay; retain age and meaningful individual classification systems. Existing saves must not be silently overwritten.

## Initial release
- Begin in prehistory with established humans, fire, language and basic tools; exact date and region remain open. Research historically plausible transitional grassland and sandy terrain, flora, fauna and architecture.
- Spawn independently in wilderness, with a small NPC settlement at a meaningful walking distance, not adjacent to spawn. Earthen/mud-brick houses with historically plausible geometry, roofs and entrances. Basic interiors initially; furnishings in later updates.
- First-person movement, camera, collision, terrain, time and weather. No mandatory scripted introduction.
- Default left mouse places material; right mouse breaks/removes material. Hold to break progressively. Separate interaction binding to be decided.
- Build with individual physical logs, branches, stones, earth and other materials, not prefab walls. Terrain supports digging, caves and underground storage; smooth visible surfaces, not Minecraft cubes. Support arbitrary structures, including log houses and later monumental architecture.
- Shelter classification: floor protected from rain. House: qualifying shelter with a door. Personal home: qualifying shelter or house containing a bed the person has slept in. Reevaluate when construction changes. Shared rules for player and NPCs.
- Persistent world, terrain changes, material placement, character identity and NPC state.

## NPC architecture
One shared NPC core establishes NPC identity and universal capabilities: movement, perception, memory, communication, physical interactions and era-appropriate systems. Individual NPC modules implement distinct personal behavior, goals, occupations, reasoning and identity; do not copy the shared core. Individual persistent memories remain separate from code. A new mechanic (e.g. future stock market) is added once to shared capabilities; each individual decides whether/how to use it based on knowledge and personal behavior. No automatic omniscience. Lightweight offline AI, shared local inference where useful, individual context and deterministic routine simulation. NPCs live independently and can discover, communicate and build without player intervention.

## Art and assets
Cohesive textured 3D style, approximately early-2000s through 2010-era fidelity. Consistency takes priority over polygon count. Standardize materials, texture density, scale, lighting, animation and character proportions. Source historically appropriate licensed assets, adapt to common style, create procedural/custom assets when needed. Track origin, license, modifications and physical properties. No unlicensed redistribution. Engine and asset formats not yet finalized.

## Expansion
Organic, asynchronous technological discovery and cultural change: food storage/preservation, agriculture, settlements, trade, ancient civilizations, medieval, industrial, modern and future systems. Later furniture and interiors, family lineages, institutions, economics and stock markets. Objects and structures persist across eras. No globally synchronized unlocks. NPCs and player share mechanics.

## Acceptance milestones
1. Replace old scenario with versioned persistent simulation foundation; retain legacy saves untouched.
2. Select C#-compatible 3D engine and build first-person terrain prototype with collision and input.
3. Implement editable terrain and material-level placement/removal with save/reload.
4. Implement rain/door/bed home classification and tests.
5. Add historically grounded settlement and individual NPC modules, persistent memories and offline behavior.
6. Integrate coherent licensed assets and validate performance, save continuity and independent NPC activity.

This is a requirements baseline, not a claim that the features are implemented.

## Human identity, inheritance and generations
- Every player and NPC has a persistent unique identity, birth date, advancing age, ancestry and family relationships.
- Separate stable inherited biological traits (genetic ancestry, pigmentation, natural hair/eye color, genetic predispositions) from changing physical state and learned/social characteristics.
- Offspring inherit a combination of parental biological traits with variation; each child has a distinct identity, developmental history, personality, memory and behavior. Do not copy parental memories or learned skills as genetic traits.
- Culture, language, occupation, community membership and social status are acquired or changed through life, not genetically determined. Classification must not impose ancestry-based ability rankings.
- Preserve parent/child links and trait data across saves and generations. Use age-appropriate life stages and abstract family/offspring simulation.
- Exact genetics model, initial player age selection and classification fields remain to be designed.
