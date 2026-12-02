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


## Detailed system contracts — proposed implementation baseline
The following contracts elaborate existing requirements. Data names are illustrative, not frozen APIs. Engine choice, numeric tuning and historical research remain open. Initial-release contracts apply unless explicitly marked later scope.

### World authority and simulation clock
- A world has a stable ID, generation seed, schema version, simulation timestamp, region registry and entity registry. Generation creates initial conditions only; subsequent loads restore changes rather than regenerating inhabited areas.
- Separate simulation time from frame time. Rendering frequency must not determine hunger, growth, weather, aging or NPC decisions. Pause semantics must be explicit; offline real-time progression is not assumed.
- Process world changes through validated simulation operations. Rendering, GUI and AI requests observe state and request changes; none owns a separate authoritative inventory or character state.
- Use stable entity IDs for cross-system references. Distinguish location, containment, ownership and possession. An object can be owned by one person, carried by another and stored at a third location without duplicating its physical existence.
- Proposed scheduling: nearby actors receive full movement and interaction updates; distant actors receive lower-frequency equivalent activity updates. Preserve travel duration, resource consumption, individual identity and causal history at every simulation tier. Never teleport an NPC into a contradictory state when entering visible range.
- Define deterministic ordering for simultaneous requests, reproducible seeded randomness for tests, and bounded work per simulation tick. AI inference must not stall rendering or world time.

### Geography, ecology and initialization
- Generate a connected grassland/sandy landscape with local variation in soil, rock, vegetation, elevation and water. The nine seed profiles occupy distinct plausible habitats within the fictional region; habitat placement is not a biological restriction.
- Validate accessible routes, water and food availability, viable shelter locations and settlement distance before accepting a seed. No requirement that every population be immediately visible or reachable in one short walk.
- Maintain regional climate and seasonal state, local weather, daylight and resource renewal. Plants have species, growth stage, available harvest and regeneration state; animals have individual or explicitly aggregated population state, habitat, needs and movement.
- Harvesting changes actual available resources. Regrowth requires time and suitable conditions. Population pressure, weather and harvesting affect availability. Do not respawn harvested objects merely because a region unloaded.
- Water, terrain and vegetation should influence travel and settlement decisions. Exact hydrology and climate model are open; begin with coherent bounded simulation rather than decorative systems pretending to be complete.
- Seed population profiles with independent knowledge sets, relationships, inventories and existing dwellings. Do not create nine mutually exclusive species or assign every member identical behavior. Seeded objects must be represented by normal world entities, not privileged scenery.
- The initial 54 NPCs are a prototype population, not a claim of long-term demographic viability. Evaluate age distribution, kinship, resource capacity and future population growth before finalizing seed demographics.

### First-person embodiment and interaction
- Player viewpoint is first-person with a physical position, orientation, collision volume and movement state. Camera orientation and movement input are distinct from inventory and interaction state.
- Left click places the selected material in construction context; right click initiates progressive removal/breaking. Releasing input stops ongoing work. Define contextual behavior outside construction mode before implementation; do not silently revert to conventional Minecraft bindings.
- Placement preview shows actual intended transform and validity. Commit only when the object exists in accessible inventory, the location is reachable and placement is physically valid. Failed placement consumes nothing.
- Removal changes the actual material or terrain, yields appropriate game resources where applicable and updates dependent collision and shelter recognition. No automatic deletion of unrelated objects.
- Interaction targets derive from visible/reachable world geometry. Exact reach, movement speeds, key bindings and accessibility options are tunable. Menus must not accidentally issue world actions.
- Inventory, crafting, conversation and object interaction interfaces must preserve the native 3D world as the primary experience, not restore text-only gameplay.

### Terrain and material construction
- Store terrain base generation separately from persistent edits. Support excavation, deposition, exposed material and enclosed underground spaces. Visible surfaces are continuous/low-poly, not a mandatory cubic grid.
- Terrain edit operations update rendering mesh, collision, navigation and affected environmental queries consistently. A saved excavation must reload at the same location and shape.
- Construction uses individual material entities: logs, branches, stones, earth and later processed materials. Each has dimensions, mass, material, condition, orientation and attachment/containment relationships.
- Permit horizontal, vertical and angled placement where valid. A structure is the emergent arrangement of components, not a prefab wall or building token. A door is a functional object with an open/closed state.
- Proposed support model: evaluate connected supports and material stability at gameplay abstraction level. Avoid floating unsupported structures unless a valid support relationship exists. Exact structural algorithm remains open.
- Preserve component identity when incorporated into a structure; repair and replacement change only affected components. A demolished structure must not leave phantom collision, navigation or shelter state.
- NPC construction uses the same material costs, geometry constraints and world edits. NPCs may use reusable plans as goals, but a plan cannot instantiate a finished building without the corresponding material operations.

### Shelter, house and home recognition
- Evaluate actual floor regions and overhead rain protection using terrain and placed objects. A qualifying dry floor region is a shelter. A qualifying shelter with a functional door is a house. A qualifying shelter or house with a bed slept in by a person is that person's home.
- These are separate derived predicates: shelter, house, personal home association. A cave may be a shelter; adding a door can make it a house. A bed outdoors does not establish a home.
- Proposed implementation: identify connected usable floor regions and evaluate rain exposure against geometry; associate doors with actual entrances rather than merely counting nearby door objects. Exact coverage tolerance, floor sampling and door-open weather semantics require prototype testing.
- Recompute affected regions after terrain edits, placement, removal or door changes. Roof removal can invalidate shelter status; restoring protection can restore it. Weather need not be actively raining to test potential rain exposure.
- Record bed identity, sleeper identity and sleep event. Home recognition is not legal ownership; multiple people can share a home. Rules for multiple homes, bed relocation and stale home associations remain open.
- Acceptance cases: uncovered bed fails; dry cave passes shelter; dry shelter with door passes house; sleeping in qualifying structure establishes home; removing rain protection invalidates qualification; save/reload preserves the sleep record and derived classification.

### Objects, inventory and resource accounting
- Distinguish item definition from item instance. Definitions specify material category, permitted operations and visual representation; instances hold quantity or dimensions, condition, location, owner and history as needed.
- Stack only interchangeable instances where individual identity is not required. Split/merge operations conserve quantities. Unique objects, journals, beds and constructed components retain IDs.
- Transfers, crafting and placement are atomic logical operations: validate inputs and destination before committing; interrupted or invalid actions must not duplicate or lose resources.
- Model containers as actual entities with capacity and accessibility. A buried store, carried basket and house storage share containment rules. Prevent circular containment.
- Object condition changes with use and environment. Repair consumes relevant resources; replacement does not silently restore original provenance. Numerical mass/volume and durability models are open.

### Crafting: knowledge, reference and manufacture
- Internal Crafting Tree nodes represent discoveries, material states, techniques and recipes. Edges represent prerequisites or alternative routes. It is not a global era-level unlock table.
- Maintain per-person knowledge records with discovery time, source and known recipe version. Learning a technique can reveal related recipes when their knowledge prerequisites are satisfied. Possession of a material is not equivalent to knowing its uses.
- Recipe Book GUI reads known recipes only; show illustrated fictional component layouts, required material categories, quantities, preparation states and missing requirements. It must not manufacture objects or consume inventory.
- Crafting Book GUI opens an assembly session with actual selected inventory instances. Allow positioning, orientation and combination in a game-specific workspace; do not impose a fixed grid without design approval.
- Proposed validation uses component roles, relative placement tolerances, compatible states and connection relationships. The validator checks the assembled configuration, not merely an ingredient list. For example, a fictional basket assembly requires the correct game components arranged into its defined pattern.
- Partial assemblies remain identifiable while editing. Cancellation returns unconsumed components; committed transformations persist. Define whether partially manufactured objects can be stored before implementation.
- Successful manufacture creates an output instance with material provenance, creator, time and condition. Discovery events update the relevant person's knowledge and may unlock further recipes. Failed assembly does not grant unrelated knowledge.
- NPCs use the same recipe prerequisites, input accounting and assembly validation, with abstracted animation/workspace interaction when offscreen. Knowledge spreads through observation, communication and later records; one person's discovery does not unlock everyone's book.
- Tests: known recipe without materials cannot be made; materials without correct arrangement do not produce output; successful assembly consumes inputs once; cancellation preserves unconsumed inputs; independent NPC knowledge survives save/reload; teaching changes only intended recipients.

### Survival, storage and food
- Represent food as actual resources with type, quantity, freshness, storage environment and processing state. Eating changes inventory and character needs. Hunger, thirst, fatigue and environmental comfort affect decisions through tunable game values.
- Underground storage, drying, smoking and salt preservation are distinct abstract game processes, not automatic refrigeration or real-world procedural tutorials. Storage temperature and spoilage depend on simulated conditions and elapsed time.
- Containers and cellars do not grant universal preservation bonuses. Their effects derive from location, exposure, material and modeled environment. Opening or moving storage changes future conditions without resetting prior spoilage.
- Agriculture is local knowledge: track cultivated plots, plant growth, season and harvest. Domestication and animal care are expandable simulation mechanics. Do not globally unlock farming because one population begins with it.
- NPCs seek food, rest and shelter using their own knowledge and available resources. They can store surpluses, exchange resources and relocate when local conditions change. Avoid creating food from dialogue or offscreen routine shortcuts.

### NPC shared core and individual modules
- Shared core provides perception, locomotion, interaction requests, needs, memory access, communication, planning interfaces and era-appropriate capabilities. It identifies an actor as an NPC without dictating a uniform personality.
- Each individual has a distinct identity and behavior module/profile containing goals, preferences, routines, learned habits and decision policies. Do not copy the core into each module or substitute a single generic persona for all inhabitants.
- Persistent state includes position, current activity, needs, possessions, family links, group memberships, known places, knowledge and memory references. Code/configuration and personal memory are separate.
- Perception records observed events with source and timestamp. NPCs cannot know the entire map, player inventory or private memories by default. Distinguish observed facts, reported information and uncertain beliefs.
- Proposed decision pipeline: assess needs and observations; retrieve relevant memories; choose a feasible goal; plan actions; request shared simulation operations; observe results; update memory and replan when conditions change.
- Offline inference may assist individual reasoning or dialogue, but outputs are proposals validated against actual capabilities and world state. Dialogue alone cannot manufacture an item, transfer ownership or invent a completed action.
- Use shared local inference resources without sharing individual conversational context. Routine movement and basic needs should remain functional independently of expensive inference. Exact model, scheduling and hardware targets remain open.
- Navigation reacts to edited terrain, new buildings and blocked routes. NPCs retain unfinished goals and meaningful activity state across saves. A new shared mechanic becomes available through the core without rewriting individual identities.
- Tests: two NPCs with different knowledge respond differently to the same situation; teaching one does not alter another; a blocked route causes replanning; an NPC builds while the player is absent; saving during a task preserves progress; dialogue references actual observations rather than omniscient state.

### Population, identity and family continuity
- Separate individual ID, biological lineage/ancestry, birth time, age, physical traits, personality, acquired knowledge and social affiliations. No single enum should encode all of these.
- The nine initial profiles are seed templates, not permanent character classes. A cave-dwelling Neanderthal can become a settler and learn agriculture while retaining ancestry and personal identity.
- Family relationships are persistent links between unique people. Abstract offspring generation creates a new identity and inherited trait combination; learned skills, beliefs and memories are acquired separately. Track development and age-appropriate roles over time.
- Death ends an individual's active life without deleting their history, family links or authored records. Descendant continuation is supported as a future player-flow decision; no automatic resurrection or forced protagonist succession.
- Track demographic changes and population lineage without predetermined extinction dates. Avoid ancestry-based intelligence rankings and fixed cultural ceilings. Historical coexistence is fictional alternate history with researched material culture.
- Tests: aging independent of frame rate; offspring distinct from parents; mixed ancestry persists; changing lifestyle does not change biological lineage; deceased ancestor remains referencable.

### Groups, culture and settlements
- Proposed data model: Group ID, type tags, name, formation time, membership links, affiliated groups, relationships, cultural practices and history. Membership links record start/end times and roles; support multiple concurrent memberships.
- Keep civic community identity separate from physical settlement ID. A city can relocate or become nomadic while its abandoned buildings remain. Multiple tribes may share a city and culture; a culture may span several cities.
- Distinguish a group's shared knowledge from each member's actual knowledge. Membership alone does not grant every recipe, belief or skill. Cultural practices spread through individual participation and teaching.
- Group formation, migration, division and merger are explicit historical events. Preserve predecessor links and member histories; do not overwrite old group IDs. Membership changes need not destroy unrelated affiliations.
- Settlement state includes location, structures, residents, resources and discovered routes. Residents can leave; buildings remain physical objects. Civic institutions and ownership conventions develop through later systems rather than being mandatory prehistoric features.
- Trade transfers actual goods between participants; gifts, exchange and obligations can be represented before currency. Later markets and political institutions extend shared mechanics without replacing group identity.
- Tests: one person belongs to tribe, culture and city simultaneously; city population becomes nomadic without deleting settlement; tribe splits while retaining shared culture; membership survives save/reload; group knowledge does not grant individual omniscience.

### Persistence, historical records and expansion compatibility
- Version world, character, object, group, knowledge and terrain schemas. Save authoritative state plus sufficient simulation progress to resume without replaying already committed operations.
- Proposed save approach: consistent snapshot with atomic replacement and prior valid copy retained; validate references and schema versions before loading. Legacy text-game saves remain untouched. Exact storage format beyond existing JSON compatibility concept remains open.
- Persist entity IDs, terrain edits, inventories, assemblies, home sleep records, NPC tasks, memories, family links, group history, climate/time and random state where needed for reproducibility.
- Maintain historical events with actor, place, time and affected entities. Separate authoritative world history from what an individual knows. Physical journals are objects with author, language and content; later literacy enables reading.
- New eras add capabilities, assets and knowledge definitions without resetting existing worlds. Old structures and artifacts persist subject to modeled decay, repair and reuse. Future technology does not automatically become available to every actor.
- Migration tests must load prior schema fixtures, preserve identity and avoid duplicate resources. Unknown optional fields should be handled by explicit compatibility rules rather than silently deleting data.

### Art pipeline and performance
- Use cohesive textured low-poly assets in the agreed early-2000s through 2010 fidelity range. Establish reference scale, texture density, palette, lighting, animation conventions and collision proxies before bulk sourcing.
- Maintain asset manifest with source URL, author, license, redistribution terms, modifications, scale, material and collision metadata. Do not import incompatible licenses or assume downloadable means redistributable.
- Terrain, vegetation, stones and material variants may use procedural generation; characters, animals and functional objects may use authored assets. All must look like one game. Exact engine, renderer and asset formats remain open.
- Functional objects need appropriate pivots, interaction points, collision and state variants. Visual changes must reflect actual state rather than decorative inconsistencies.
- Profile frame time, memory, simulation tick duration, inference latency, region loading and save size with 54 seeded NPCs. Establish measured budgets after engine/hardware selection; no invented performance guarantees.

### Implementation sequence and release verification
1. Audit existing C# project and preserve reusable menu/world/save concepts; isolate legacy scenario and fixtures.
2. Select engine through a small first-person prototype; document decision and measured tradeoffs.
3. Implement authoritative world clock, entity IDs, persistence and deterministic test harness.
4. Implement terrain edits, material entities, inventory and placement/removal; verify conservation and reload.
5. Implement shelter/house/home predicates and geometry regression fixtures.
6. Implement knowledge graph, Recipe Book GUI and Crafting Book GUI with benign representative recipes and NPC parity.
7. Implement needs, food/storage, ecology and navigation; verify independent activity and resource accounting.
8. Implement NPC core, distinct individual modules, memory and offline reasoning; verify multi-actor isolation.
9. Implement group membership, family identity and nine seed profiles; generate and validate the initial world.
10. Integrate coherent licensed assets, optimize measured bottlenecks and run end-to-end save/reload and long-running simulation tests.
- Each milestone requires observable runtime behavior, not merely compilation or a checklist. Record test inputs, expected outcomes, actual outcomes and unresolved defects.
- End-to-end scenario: player enters independent wilderness, encounters existing communities, gathers materials, creates a qualifying shelter, sleeps in a bed, learns a recipe, assembles an object, observes NPC activity, saves and reloads; world changes, identities and knowledge remain consistent.
- Long-running scenario: NPCs continue resource use, learning, migration and group changes without player direction; no duplicated entities, invalid references or globally synchronized discoveries.
- Open decisions: exact geography/date, precaveman lineage, seed demographics, engine, controls beyond confirmed mouse bindings, simulation budgets, home edge-case semantics, genetics algorithm, crafting workspace layout, asset sources and future era release schedule. Do not treat proposed implementation details as user-approved final choices.
