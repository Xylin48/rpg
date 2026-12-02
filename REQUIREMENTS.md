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

## Recovered original design (August 10 and October 1, 2026)
These requirements preserve the original life simulation vision while superseding the text-only interface. The Odyssey II: Mankind Has Evolved was a working codename, not a claim of inspiration from Ancestors or a final title. Original design shorthand: Elder Scrolls exploration plus AltLife life simulation.

### World and agency
- No designated protagonist: every player or AI inhabitant is the central character of their own perspective.
- Ecology, civilization, survival, mythology, geopolitics and environmental change interact in a persistent world that continues independently of the player.
- Harvesting removes or changes actual resource entities; crafting consumes inputs and produces persistent outputs. Track resource quantities and object identity.
- Knowledge and discoveries depend on available items, world state and individual experience. Teach historical problem-solving through experimentation, not mandatory tutorials or a predetermined global technology tree.
- Communities may develop different technologies and cultures at different times. Knowledge can spread through observation, conversation and physical records.

### Life, death and historical continuity
- Character death can lead to continuation through the family line; preserve ancestry, prior lives and generated ancestor legacies.
- Physical journals and other written records are discoverable world objects. Other inhabitants can read, learn from and react to them when their literacy and language knowledge permit.
- Preserve earlier concept of selectable historical starting eras (examples discussed: 567 BCE, 700 AD, 2026) as a future feature. Initial release begins in prehistory; exact dates are not finalized. Historical starts must be consistent with the simulated world state.
- Shared persistent history includes encounters, discoveries, structures, social events and later social posts witnessed by inhabitants. Social posts are era-appropriate, not a prehistoric feature.

### Future player-derived AI and shared worlds
- Original proposal: import AI entities modeled on real players' playstyles, appearances/skins and uploaded worlds. Preserve as future scope, not initial-release dependency.
- Imported entities remain independent inhabitants, not designated protagonists. Use authorized data and explicit opt-in for player-derived profiles and world sharing.
- Shared-world and online-like encounters are future design scope; exact networking, synchronization and import architecture remain undecided. Initial NPC simulation must work offline.

## Additional current design details
- Starting settlement is discoverable through exploration, not an obligatory tutorial. NPC houses use the same material-level construction model as player structures; basic interiors first, furnishings later.
- Terrain should permit arbitrary excavation and construction; smooth voxel or equivalent editable terrain is a candidate, not a selected implementation. Logs, stones, branches and other individual objects have dimensions, orientation, material and persistent physical state.
- Food preservation is an expandable simulation system: underground storage, drying, smoking and salt preservation, with environmental and seasonal effects. Model at gameplay abstraction level.
- Building recognition is derived from actual geometry and rain protection, not a manually assigned home marker. Caves may qualify under the same rules. NPCs use the same housing rules.
- NPC core and individual behavior modules remain distinct; shared mechanics updates must not overwrite individual memories or identities.
- Preserve consistent asset style across historical periods. Later technology changes world objects, not the visual identity of the game.

## Open decisions and scope boundaries
- Exact prehistoric region/date, initial settlement size/distance, map dimensions, engine, terrain algorithm, interaction binding, genetics algorithm, classification schema and initial player age remain open.
- Legacy OMIP location overlay was part of the text-based design; its role in native first-person 3D is not confirmed.
- Original C# source and legacy saves remain unchanged until implementation/migration is undertaken.
- Requirements describe target behavior, not completed implementation. Historical research, asset sourcing, engine selection and runtime validation are still required.


## Crafting architecture
Three distinct systems cooperate:
- Internal Crafting Tree: background dependency graph of discoveries, material states, techniques and recipe prerequisites. Experimentation and successful assembly can unlock related recipes. Knowledge is individual and transferable, not globally unlocked.
- Recipe Book GUI: presents known recipes, illustrated game-specific component layouts, required materials and preparation states. It is a reference, not an automatic manufacturing interface.
- Crafting Book GUI: interactive assembly workspace. Players physically position, orient and combine game objects according to valid assembly relationships. Possessing ingredients alone does not manufacture an item. Successful assembly consumes or transforms actual inputs and creates a persistent output. NPCs use equivalent simulation rules. Keep layouts and preparation mechanics at fictional gameplay abstraction level.
- Track discovery provenance, recipe knowledge, component identity and resulting object state across saves. Exact workspace controls and layout remain open.

## Overlapping social groups
Initial group types are tribes, cultures, cities, nomads and settlers. These describe different dimensions of human organization, not mutually exclusive factions or sequential civilization levels. Individuals and groups can hold multiple memberships; a tribe may share a culture with other tribes, and a city's civic population may become nomadic while retaining its identity. Distinguish a physical settlement from its civic population.
- Tribes: kinship and social organization; cultures: shared traditions, beliefs and knowledge; cities: civic communities associated with settlements; nomads: mobile lifestyles; settlers: permanent settlement lifestyles.
- Give groups persistent identities, memberships, histories and relationships. Support group-to-group affiliation, migration, merging, splitting and changing lifestyles without erasing ancestry or cultural continuity.
- Group formation and change arise from inhabitants' behavior. Later kingdoms, nations, institutions and other organizations extend the same architecture.

## Initial prehistoric populations
The following nine gameplay population profiles coexist in the proposed initial world. Counts are a provisional first-build seed, not permanent limits or mutually exclusive person classifications.

| Population | Characteristics | Seed NPCs | Proposed environment |
|---|---|---:|---|
| Precavemen | Earlier human populations with relatively simple material technology; exact biological classification unresolved | 4 | Woodlands |
| Neanderthals | Distinct human lineage with inherited traits and independent cultural development | 6 | Rocky hills |
| Denisovans | Distinct archaic human lineage with inherited traits | 4 | Mountainous outskirts |
| Cavemen | Primarily inhabit natural caves and rock shelters | 5 | Natural caves |
| Primitive nomads | Move between temporary camps following seasonal resources | 6 | Open grasslands |
| Tribal humans | Organized communities with shared traditions and knowledge | 8 | Woodland camp |
| Early settlers | Permanent shelters and small settlements | 10 | Earthen-house settlement |
| Advanced prehistoric humans | More developed construction, crafting, storage and material-processing knowledge | 5 | Riverside community |
| Early agricultural humans | Cultivate plants and domesticate animals where those discoveries exist | 6 | Fertile plains |
| Total | Excludes player | 54 | |

- Separate biological lineage and inherited traits from technological knowledge, housing, lifestyle, culture and group affiliation. These latter classifications can overlap and change; mixed ancestry is supported. Do not impose ancestry-based intelligence or technological ceilings.
- Seed distinct individuals, resources, knowledge, traditions and community relationships; thereafter simulate independent behavior, family continuity, migration, discovery and knowledge exchange. Agricultural knowledge is local to populations that possess it, not a universal unlock.
- Player begins independently in the wilderness of an already inhabited world. Preserve the distant earthen-house settlement requirement.
- Historical coexistence of Neanderthals, Denisovans and agricultural mud-brick settlements is an alternate-history premise, not a claim of documented contemporaneity. Research plausible biology, environments and material culture; exact date, geography and precaveman lineage remain open. Extinction and later survival are emergent rather than scripted.
- Validate save/reload of overlapping memberships, individual knowledge, inherited traits and population changes. Profile offline simulation performance with the proposed 54 NPCs; adjust seed counts only as needed and document changes.
