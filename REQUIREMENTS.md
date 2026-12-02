# Life Sim RPG — rebuild requirements

## Vision
Native first-person 3D open-world life simulation. No predetermined storyline, chosen protagonist, or mandatory civilization progression. Every person lives an independent life. Preserve useful C# menu/world separation and JSON persistence concepts from the original project; retire the fixed 547 BCE scenario, predetermined age/class defaults and text-only gameplay; retain age and meaningful individual classification systems. Existing saves must not be silently overwritten.

## Initial release
- Begin in prehistory with established humans, fire, language and basic tools; exact date and region remain open. Research historically plausible transitional grassland and sandy terrain, flora, fauna and architecture.
- Spawn independently in wilderness, with a small NPC settlement at a meaningful walking distance, not adjacent to spawn. Earthen/mud-brick houses with historically plausible geometry, roofs and entrances. Basic interiors initially; furnishings in later updates.
- First-person movement, camera, collision, terrain, time and weather. No mandatory scripted introduction.
- Default left mouse places material; right mouse breaks/removes material. Hold to break progressively. Separate interaction binding to be decided.
- Build with individual physical logs, branches, stones, earth and other materials, not prefab walls. Terrain supports digging, caves and underground storage; smooth visible surfaces, not Minecraft cubes. Support arbitrary structures, including log houses and later monumental architecture.
- Shelter classification: floor protected from direct rainfall; indirect drips do not automatically disqualify it. House: qualifying shelter with a door. Personal home: qualifying shelter or house containing a bed the person has slept in. Reevaluate when construction changes. Shared rules for player and NPCs.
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
The following nine gameplay population profiles coexist in the proposed initial world. Counts are the approved first-build seed, not permanent limits or mutually exclusive person classifications.

| Population | Characteristics | Seed NPCs | Proposed environment |
|---|---|---:|---|
| Precavemen | Earlier human populations with relatively simple material technology; exact biological classification unresolved | 1 | Woodlands |
| Neanderthals | Distinct human lineage with inherited traits and independent cultural development | 1 | Rocky hills |
| Denisovans | Distinct archaic human lineage with inherited traits | 1 | Mountainous outskirts |
| Cavemen | Primarily inhabit natural caves and rock shelters | 1 | Natural caves |
| Primitive nomads | Move between temporary camps following seasonal resources | 1 | Open grasslands |
| Tribal humans | Organized communities with shared traditions and knowledge | 1 | Woodland camp |
| Early settlers | Permanent shelters and small settlements | 1 | Earthen-house settlement |
| Advanced prehistoric humans | More developed construction, crafting, storage and material-processing knowledge | 1 | Riverside community |
| Early agricultural humans | Cultivate plants and domesticate animals where those discoveries exist | 1 | Fertile plains |
| Total | Excludes player | 9 | |

- Separate biological lineage and inherited traits from technological knowledge, housing, lifestyle, culture and group affiliation. These latter classifications can overlap and change; mixed ancestry is supported. Do not impose ancestry-based intelligence or technological ceilings.
- Seed distinct individuals, resources, knowledge, traditions and community relationships; thereafter simulate independent behavior, family continuity, migration, discovery and knowledge exchange. Agricultural knowledge is local to populations that possess it, not a universal unlock.
- Player begins independently in the wilderness of an already inhabited world. Preserve the distant earthen-house settlement requirement.
- Historical coexistence of Neanderthals, Denisovans and agricultural mud-brick settlements is an alternate-history premise, not a claim of documented contemporaneity. Research plausible biology, environments and material culture; exact date, geography and precaveman lineage remain open. Extinction and later survival are emergent rather than scripted.
- Validate save/reload of overlapping memberships, individual knowledge, inherited traits and population changes. Profile offline simulation performance with the proposed 9 NPCs; adjust seed counts only as needed and document changes.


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
- The initial 9 NPCs are a prototype population, not a claim of long-term demographic viability. Evaluate age distribution, kinship, resource capacity and future population growth before finalizing seed demographics.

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
- Evaluate actual floor regions and overhead rain protection using terrain and placed objects. A usable floor region protected from direct rainfall is a shelter, even if intercepted rain subsequently drips through porous materials. A qualifying shelter with a functional door is a house. A qualifying shelter or house with a bed slept in by a person is that person's home.
- These are separate derived predicates: shelter, house, personal home association. A cave may be a shelter; adding a door can make it a house. A bed outdoors does not establish a home.
- Proposed implementation: identify connected usable floor regions and evaluate rain exposure against geometry; associate doors with actual entrances rather than merely counting nearby door objects. Exact coverage tolerance, floor sampling and door-open weather semantics require prototype testing.
- Recompute affected regions after terrain edits, placement, removal or door changes. Roof removal can invalidate shelter status; restoring protection can restore it. Weather need not be actively raining to test potential rain exposure.
- Record bed identity, sleeper identity and sleep event. Home recognition is not legal ownership; multiple people can share a home. Rules for multiple homes, bed relocation and stale home associations remain open.
- Acceptance cases: uncovered bed fails; covered cave passes shelter; qualifying covered shelter with door passes house; sleeping in qualifying structure establishes home; removing rain protection invalidates qualification; save/reload preserves the sleep record and derived classification.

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
- Profile frame time, memory, simulation tick duration, inference latency, region loading and save size with 9 seeded NPCs. Establish measured budgets after engine/hardware selection; no invented performance guarantees.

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


## Detailed behavioral and historical simulation — second specification pass
These are proposed technical elaborations of the established vision, not implemented features. Initial release prioritizes prehistoric behavior; later-era examples define compatibility requirements, not immediate scope.

### Individual memory and continuity
- Each person owns a persistent memory store keyed by individual identity, not display name, species, group or current scene. A renamed person retains memories. Two people with identical names never share a memory store.
- Distinguish episodic memories (experienced events), semantic knowledge (learned facts), procedural knowledge (known game actions), spatial knowledge (remembered locations) and social knowledge (relationships and reported information). These may reference the same event but serve different retrieval purposes.
- Proposed memory record: stable ID, subject, simulation time, acquisition method, referenced entities, observation location, confidence, summary, related records and last retrieval time. The actual world event remains authoritative; the person's recollection may be incomplete.
- A person remembers a witnessed resource location as it existed when observed. If a tree is removed later, the memory remains historical until a new observation updates the person's belief. Do not automatically synchronize private memories with current world state.
- Communication creates recipient-specific records with provenance. A rumor is not a confirmed world event. Conflicting reports may coexist; subsequent observation can resolve uncertainty without erasing earlier experience.
- Retrieval should prioritize relevance, recency, personal significance and current goals. Preserve durable identity, family relationships, learned techniques and important life events when compressing routine observations. Compression must not silently discard an unfinished conversation or task.
- Keep a person's memory separate from the shared inference model and behavior code. Context construction must include only information that person is entitled to know. A response generated by one NPC must never become another NPC's private recollection without a simulated transmission event.
- Record conversations as ordered exchanges with participants, time, place and utterance IDs. Preserve speaker attribution and unfinished exchanges across save/load. A follow-up must use the relevant prior exchange, not start an unrelated generic conversation.
- NPCs may remember promises, gifts, assistance, disagreements and shared work. A promise is a remembered commitment, not a guarantee of future behavior. Fulfillment or abandonment is a separate event.
- Memory retention policy and maximum inference context remain open. Archive routine history when needed; do not solve performance by resetting personal identity or granting omniscience.
- Verification: identical names remain isolated; two NPCs witnessing different events recall different histories; old location memory remains stale until revisited; conversation follow-up survives save/load; reported information retains source; archived memories can be retrieved without inventing details.

### Perception, spatial knowledge and travel
- Represent sight, hearing and direct interaction as distinct observation channels. Visibility depends on geometry, distance, lighting and actor orientation at a tunable gameplay level. Hearing conveys an event or utterance without automatically revealing everything about its source.
- NPCs do not perceive through solid terrain or closed opaque structures merely because objects are loaded. A hidden storage container remains unknown unless discovered or described.
- Maintain remembered places, landmarks, routes and resource sites. A route is a sequence of known traversable connections, not access to a complete world map.
- Distinguish destination selection from navigation execution. A person can want to visit an unfamiliar settlement but require directions, exploration or guidance before reaching it.
- Navigation updates when terrain or structures change. A known route can become blocked; actors may investigate alternatives, return or seek help. Failed travel must not produce a false arrival event.
- Proposed travel records include origin, intended destination, departure time, route progress, carried possessions and actual arrival. Offscreen travel obeys the same elapsed-time and accessibility rules as visible travel.
- Seasonal migration is a sequence of actual movements and temporary stays. Groups can split during travel, reunite later or change destinations. Membership does not teleport individuals to a group center.
- Player map functionality, if introduced, should distinguish explored information from undiscovered terrain. Exact interface and map availability by era remain open.

### Language, dialogue and teaching
- Language is learned social knowledge, not inherited biology. Seed languages or mutually intelligible speech communities according to the fictional starting world. Do not assign communication ability from ancestry alone.
- Track language identity, speaker familiarity and comprehension. A person can learn additional languages through repeated exposure and interaction. Exact linguistic simulation depth is open; begin with meaningful comprehension differences rather than a full constructed-language generator.
- Player-facing English or localized text may represent translated dialogue where comprehension permits. This is a presentation convention, not a claim that prehistoric people historically spoke modern English.
- Dialogue must reflect individual vocabulary, knowledge, current circumstances, relationship and goals. Avoid making all inhabitants use identical generic assistant phrasing.
- Conversations may include requests, offers, questions, descriptions, stories, directions and instruction. Distinguish speaking about an action from actually performing it. An NPC saying they gave an object does not transfer it without a valid world transaction.
- Teaching requires a knowledgeable source, recipient, communicable subject and an opportunity to learn. Demonstration can expose observable techniques; verbal explanation may transmit conceptual knowledge. Recipe unlocks still follow the Internal Crafting Tree prerequisites.
- Track learning progress separately from mastery. A person may know that a technique exists without being able to execute it successfully. Exact skill progression is proposed, not a confirmed numerical system.
- Later writing introduces durable records, literacy and translation. A record can outlive its author and reach a different culture. Reading an unknown language must not grant full knowledge automatically.
- Tests: conversation with an uninformed person cannot reveal private world facts; teaching updates only recipients; misunderstanding can be represented without corrupting authoritative state; a written record remains after its author dies.

### Relationships, households and individual agency
- Relationships are directional records between people. Familiarity, trust, affection, obligations and remembered interactions may differ between participants. Avoid a single universal reputation score as the sole model of social life.
- A person may belong to a household, family, tribe, culture and settlement simultaneously. Household membership describes shared living arrangements and is distinct from ancestry and legal ownership.
- Shared home recognition still requires the existing rain/door/bed rules. Household membership does not create a home automatically. People may share resources by agreement without losing individual identity.
- Goals arise from needs, preferences, obligations, knowledge and opportunities. A person may decline a request, change occupation, leave a community or pursue a different routine. No NPC exists solely to provide player quests.
- Requests and agreements should be represented as persistent commitments with participants, expected action, status and relevant resources. Completion requires actual action; cancellation and failure remain distinguishable.
- Age-appropriate development changes available roles and independence over time. Family care and generational continuity use abstract simulation, without explicit intimate mechanics.
- Social status emerges from recognized behavior, relationships and local customs. Leadership is a role within a group, not universal control over every member's actions.
- Tests: asymmetric relationships remain asymmetric; household membership does not alter ancestry; shared storage respects ownership rules; a commitment survives reload; an NPC can refuse a feasible request based on individual priorities.

### Culture, tradition and mythology
- A culture has persistent identity, history, language associations, shared practices, stories, values and material traditions. These are acquired and transmitted socially. Biological ancestry does not determine culture.
- Individual participation varies. A member may know only some traditions, disagree with a custom or adopt practices from another culture. Group-level descriptions summarize observed or recorded practices rather than overwrite every member.
- Traditions can arise from repeated activities, teaching, remembered events and collective adoption. Proposed representation: practice ID, origin/provenance, participants, transmission history and contextual conditions.
- Stories and myths are cultural records with variants. Distinguish a narrated belief from authoritative world history. A natural event may inspire several interpretations; the simulation must not treat a belief as a confirmed physical event solely because it is repeated.
- Oral history can persist across generations through actual transmission. Later physical records preserve specific versions. Cultural borrowing, divergence and loss are possible without forced global convergence.
- Cultural identity can persist after relocation, political merger or settlement destruction. A new civic affiliation does not erase earlier traditions. Group splitting preserves historical links.
- Material culture includes locally known styles, decorative patterns, construction habits and object preferences. Visual variation must remain within the agreed cohesive art direction.
- Tests: two cultures interpret one event differently; a story changes through transmission while its source remains traceable; migration preserves cultural identity; an individual learns a foreign practice without changing biological lineage.

### Economy, ownership and exchange
- Prehistoric economy begins with physical resources, labor, gifts, shared storage and exchange; currency is not mandatory. Avoid imposing modern prices, banks or stock markets on initial populations.
- Distinguish possession, ownership claims, access permissions and actual location. Ownership conventions may differ by community; the engine records claims and transactions without assuming every claim is socially accepted.
- An exchange proposal lists participants, offered instances or quantities, requested items and status. Validate availability, consent and capacity at completion. Transfer all agreed items consistently or leave the exchange uncommitted.
- Gifts and shared consumption use explicit transfer events. A person's memory of an exchange is separate from the authoritative transaction. Repeated dialogue cannot duplicate a completed transfer.
- Resource value can emerge from local scarcity, utility, effort, knowledge and individual preferences. A food surplus may have different perceived value in two settlements. No universal price table is required for initial barter.
- Occupations and specialization emerge from repeated work and learned skills. A person may perform several roles, change roles seasonally or teach another person. Labels describe behavior rather than granting exclusive permissions.
- Later economic layers may introduce standardized units, currency, shops, contracts, wages, banking and stock markets. Each adds shared capabilities and persistent records without replacing existing physical inventory or individual decision systems.
- Future financial systems must distinguish balances, physical cash, assets, obligations and ownership; exact accounting and institutions require separate design before implementation.
- Tests: barter conserves goods; rejected offer changes nothing; interrupted transaction cannot duplicate items; different communities value goods differently; future currency support does not invalidate older barter records.

### Animal ecology and domestication
- Animal entities or explicitly aggregated populations have species, habitat, movement, needs, life stage and population state. Individual animals that interact with people retain identity where relevant.
- Behavior should reflect species-appropriate routines, resource availability, seasonal changes and environmental disturbances. Animals do not exist solely as player-facing resource dispensers.
- Vegetation and animal populations interact through abstract ecological relationships. Resource depletion and habitat modification affect future availability; avoid unlimited respawn tied to region loading.
- Distinguish wild, habituated, individually tamed and domesticated population states. Domestication is a long-term population process, not a single interaction that changes every animal of a species.
- Human knowledge of animal care is local and learned. Initial agricultural communities may have appropriate seeded knowledge; other groups can acquire it through discovery or transmission.
- Animal ownership or association, location and care history remain persistent. Moving an animal between communities changes its actual location and relationships, not merely an inventory count.
- Exact species roster, historical distribution and ecological parameters require research once geography is selected. No specific real-world dangerous animal-handling procedures are part of this specification.
- Tests: animals persist after region unload; local resource depletion affects habitat use; one associated animal does not domesticate its entire species; animal movement and ownership remain consistent after reload.

### Agriculture, land use and environmental history
- Cultivated land is a persistent terrain-associated region with soil properties, crop identity, growth state and caretaker history. Planting consumes actual seed resources; harvest produces actual outputs.
- Growth depends on simulation time and modeled environmental conditions. Crop maturity must not depend on rendering or player proximity. Failed crops remain possible under unsuitable conditions.
- Distinguish wild plant collection from cultivation and later domesticated varieties. Knowledge of cultivation does not automatically grant every crop or farming technique.
- Land use changes through actual activity: clearing, planting, construction, abandonment and regrowth. Record historical changes without forcing every region to follow one development path.
- Storage and surplus can support specialization, trade and settlement growth. They are enabling conditions, not automatic triggers that spawn a city or force political hierarchy.
- Water access, soil suitability, seasonal resources and travel costs influence settlement choices. Exact agricultural and hydrological parameters remain tunable game abstractions.
- Tests: planted resources are consumed once; offscreen growth matches elapsed time; abandoned plots remain identifiable; local agricultural knowledge can spread without global unlocks.

### Historical progression and future-era compatibility
- Calendar time and technological development are independent dimensions. An era label describes a historical start or observed state, not a universal permission switch.
- Technology definitions specify knowledge prerequisites, material dependencies, infrastructure and available actions. Discovery requires relevant conditions; use requires actual resources and capability.
- Communities develop asynchronously. A technologically advanced settlement can coexist with mobile hunter-gatherers; neither automatically loses identity or gains the other's knowledge.
- Later institutions emerge through explicit simulation events and relationships. A city is not automatically a kingdom; a trade network is not automatically a market economy. Future political systems must preserve group membership and individual agency.
- Preserve artifacts, buildings, records and family histories across updates. New assets and mechanics must not retroactively replace old objects or rewrite past events. Decay, repair, reuse and abandonment occur through simulation.
- Selectable historical starts are future world initialization profiles with coherent preexisting histories, populations, infrastructure and knowledge. They are not merely date changes applied to the prehistoric map.
- Future technology may introduce new transportation, communication, manufacturing and institutions through the same entity, knowledge and transaction architecture. No requirement to implement every era before the first prehistoric release.
- The nine starting populations are a fictional coexistence scenario. Research actual anthropology separately; distinguish documented evidence, plausible extrapolation and alternate-history choices in the design record.
- Tests: one community learns a technique while another remains unaware; an old structure survives a technology update; a migrated save retains ancestry and historical records; adding a future mechanic does not grant it to prehistoric actors without prerequisites.

### Cross-system scenario specifications
A. Independent discovery and transmission: NPC A learns a fictional crafting technique through valid assembly. Its Recipe Book knowledge changes; NPC B remains unaware until observation or teaching. B later makes an object from its own resources. Save/reload preserves both discovery sources and both outputs.
B. Settlement relocation: a community experiences reduced local resources, evaluates known alternatives and relocates through actual travel. Its civic identity and cultural affiliations persist; original houses and stored objects remain unless moved or changed. Individual members may choose different destinations.
C. Home and household: two people sleep in beds within a qualifying shelter. Both acquire home associations without transferring ownership automatically. A roof modification invalidates rain protection, causing recognition to update; restoration and subsequent sleep follow the existing rules.
D. Exchange and memory: two people agree to exchange goods. A successful transaction changes both inventories once and creates separate memories. Repeating the dialogue after reload does not repeat the transaction.
E. Generational continuity: a new individual receives distinct identity and inherited traits, develops knowledge through life and joins multiple groups. An ancestor's death preserves family links and historical records; learned skills are not inherited as genetic data.
F. Cultural divergence: a shared community splits, maintaining a common cultural origin. Later practices diverge through separate experiences. Both groups retain predecessor links, and individuals may continue cross-group relationships.
G. Offline simulation: player leaves a region while NPCs work, travel and consume resources. On return, elapsed time, material changes, locations and memories agree. No unexplained duplicate objects or completed actions appear.
H. Era extension: a later capability is installed into the shared core. Existing individual profiles and memories remain intact. Only actors meeting the knowledge and infrastructure conditions can use the new capability.

### Verification and decision register
- For each system maintain requirement identifiers, implementation references, test fixtures, expected/actual outcomes and known limitations. A documentation commit is not implementation evidence.
- Test both positive and negative cases, interrupted actions, simultaneous requests, save/reload boundaries and interactions between systems. Prefer deterministic fixtures before large stochastic runs.
- Use synthetic worlds for regression testing; do not alter existing player saves. Record seed, simulation duration, schema version and configuration for reproducibility.
- Establish performance measurements before fixing numerical limits. The 9-NPC seed is a provisional target; scaling, demographic viability and local inference costs remain unverified.
- Decisions requiring confirmation: language interface, memory retention budgets, relationship variables, household conventions, economic valuation, animal species roster, agricultural parameters, calendar representation and future-era boundaries. These proposals must not override confirmed controls, housing predicates, three crafting systems or overlapping group classifications.


## Navigation and cartography — approved minimap design
- Combine GTA-style minimap convenience, Skyrim-style directional navigation and Minecraft-style dynamic mapping of actual world changes.
- Default HUD minimap: circular, compact, directly overhead (90-degree downward view), with nominal camera height **46 feet (14.0208 m)** above the player's local ground reference. Available without a physical map.
- Carrying a crafted map in accessible inventory upgrades the HUD minimap to a rounded rectangular **3:2 width-to-height aspect ratio**, nominal camera height **57 feet (17.3736 m)**, greater coverage and increased geographical detail. Retain the same HUD corner. Removing the map restores the default mode.
- Holding the physical map or pressing the assigned map key while possessing it opens the full-screen map. Adjustable full-screen coverage is proposed; exact key, zoom limits and interaction behavior remain open.
- Both minimaps show N, NE, E, SE, S, SW, W and NW, with intermediate compass ticks, red north indicator and white player-direction marker. Use consistent north-up orientation as the current design baseline.
- Preserve the approved muted interface styling, but render detailed, low-altitude aerial imagery from actual game geometry and materials, not cartoon tree circles or generic building rectangles. Show recognizable roofs, vegetation, paths, shorelines and terrain changes in the same early-2000s through 2010 visual style as the first-person world.
- The chosen heights were selected using the interactive 1–100-foot visual prototype. They are fixed nominal HUD defaults, not a requirement to expose that prototype slider in gameplay. Orthographic coverage must be calibrated independently of camera height to reproduce the intended close-up appearance; exact projection scale remains open.
- Construction, demolition, excavation, vegetation changes and NPC settlement development update the map from authoritative world state. Proposed implementation: cached overhead rendering with dirty-region invalidation; no independent fictional map geometry.
- Physical maps are persistent craftable, transferable and inheritable objects. Proposed exploration behavior: immediate surroundings update dynamically; distant unexplored areas remain unknown. Map knowledge and later cartographic tiers require further design; do not grant NPCs omniscient spatial knowledge through the player HUD.
- Tests: no map yields circular 46-foot view; carrying a crafted map yields 3:2 57-foot view; removing it restores default; holding or map key opens full-screen with map present; all eight compass directions and heading are correct; building/removal and terrain edits appear in updated imagery; save/reload preserves map possession and relevant exploration state. Validate actual coverage and visual fidelity in the selected engine before claiming implementation complete.


## Navigation and physical cartography — approved visual direction
- Combine GTA-style minimap convenience, Skyrim-style compass navigation and Minecraft-style dynamic mapping of actual construction and terrain changes.
- Default HUD minimap is circular, with a directly downward overhead viewpoint at **46 feet (14.0208 m)** above the player's local ground reference.
- Possessing a crafted map in accessible inventory automatically upgrades the HUD minimap to a rounded **3:2 landscape rectangle**, with a directly downward viewpoint at **57 feet (17.3736 m)**. Equipping it is not required for this upgrade.
- Holding the map or pressing a dedicated map key while possessing it opens the full-screen map. Full-screen zoom is adjustable; exact limits, key and input semantics remain open.
- Both HUD modes show N, NE, E, SE, S, SW, W and NW, with intermediate compass ticks, red north indicator and white player heading marker. Retain consistent HUD placement and north-up orientation.
- User approved the interactive altitude prototype's balance between stylized and satellite-like imagery: muted olive vegetation, beige earth, subdued blue water, natural brown construction materials, textured surfaces, recognizable roofs and shadows, restrained borders and readable compass typography. Preserve this visual direction.
- Crucial distinction: prototype artwork is a visual reference only. The actual game must render the real in-game world objects, terrain and geometry from overhead, not substitute cartoon icons, generic house rectangles, tree symbols or a separately illustrated landscape. Maintain the same cohesive 2000–2010-era game asset style.
- Construction, demolition, excavation, vegetation changes and NPC settlement growth update the map from authoritative world state. Individual visible material objects should appear at their actual locations and scale, subject to resolution and occlusion. No phantom structures or independently invented map geometry.
- Proposed implementation: orthographic overhead render with cached regions and invalidation after world edits. Camera altitude alone does not determine orthographic coverage; calibrate projection extent against the approved interactive preview. The prototype slider range of 1–100 feet was for selecting defaults, not a requirement for adjustable HUD altitude in the released game.
- Physical maps are persistent craftable, transferable and inheritable items. Proposed later cartography tiers may improve coverage and detail. Keep basic navigation available without a map. Proposed exploration policy: immediate surroundings update dynamically while distant unexplored areas remain unknown; exact discovery and shared-map semantics remain open.
- Acceptance tests: no map yields circular 46-foot mode; adding a crafted map yields rounded 3:2 57-foot mode without equipping; removing the last accessible map restores default mode; holding map or using map key opens full-screen view; all eight directions remain legible; player heading follows actual orientation; visible placed logs, roofs, terrain edits and removed objects agree with world geometry; save/reload preserves map ownership and discovered information. Verify projection and visual fidelity against the approved prototype before finalizing UI scale.


### Navigation scale controls — subsequent design revision
- Supersedes the earlier statement that adjustable HUD altitude was not required. The approved 46-foot circular and 57-foot rectangular views remain reset/default reference settings, not fixed zoom limits.
- Provide adjustable minimap scale/coverage during normal gameplay. Proposed default bindings: Page Up zooms in and Page Down zooms out; both are rebindable. A modifier plus mouse wheel is an alternative binding, not a required default. Avoid conflicts with inventory scrolling.
- Full-screen map includes a continuous scale slider and a checkbox labeled exactly "Keep for minimap". When unchecked, adjusting the slider affects only the full-screen map. When checked, slider changes also apply to the active minimap's scale, including after closing the full-screen map.
- Preserve circular and rounded 3:2 HUD shapes and their established visual direction. Treat map coverage/zoom as distinct from HUD pixel dimensions; independent HUD resizing remains an open option. Use consistent world-space projection scale semantics across views rather than copying raw pixel dimensions.
- Proposed persistence: retain separate preferred circular and crafted-map scales, full-screen scale and checkbox preference; restore the relevant mode when map possession changes. Provide reset to approved defaults. Exact zoom bounds, increments, direction and persistence scope remain tunable.
- Acceptance: keyboard adjusts map coverage without opening the full-screen view; slider changes full-screen coverage; unchecked checkbox leaves minimap unchanged; checked checkbox synchronizes scale; closing full-screen preserves synchronized scale; reset restores 46/57-foot reference views; all eight compass directions remain readable and actual world geometry remains authoritative at every scale.


## Third technical specification pass — player experience and subsystem integration
All newly proposed defaults below are subject to review. Confirmed design decisions in earlier sections take precedence; this pass elaborates them rather than selecting an engine or implementing gameplay.

### Character creation and world entry
- Separate creating a world, creating a person in that world, and resuming an existing person. World identity must not depend on the character's display name. Two characters with the same name must remain distinct.
- Preserve the original menu/world separation as an architectural concept. Proposed entry flow: main menu, new or existing world selection, character creation if needed, world initialization, first-person spawn. Do not restore the original fixed historical storyline.
- Character creation should support name, appearance and relevant identity attributes; exact selectable age, ancestry, starting knowledge, biological trait controls and randomization options remain open. Do not assume the player must be Homo sapiens or that every lineage is selectable until discussed.
- A new character's knowledge and possessions must be explicit initialization data. Do not give the player every recipe or all NPC knowledge by default. Starting equipment, clothing and initial needs remain decisions.
- Distinguish a new world from a new person entering an existing world. Creating another person must not regenerate settlements, reset weather or erase historical events.
- Spawn in an independently inhabited wilderness, with the earthen-house settlement at a meaningful distance. No mandatory quest marker, scripted tutorial or forced membership. Validate that the spawn is traversable and not inside solid geometry.
- Proposed save selection shows world name, character name, simulation date and last save time. Loading restores the actual saved location and activity rather than replaying initialization.
- Tests: duplicate names remain separate; new character does not reset existing world; loading restores exact identity and location; legacy text saves are not overwritten; initial population generation runs once.

### Input and interaction contexts
- Maintain a central input mapping with separate actions for movement, camera, material placement, progressive breaking, object interaction, inventory, Recipe Book GUI, Crafting Book GUI and map controls.
- Confirmed default: left mouse places material; right mouse breaks/removes progressively in construction context. Page Up/Page Down are proposed default map zoom bindings. Other bindings remain open.
- Define context ownership explicitly: first-person world, inventory, assembly workspace, recipe reference, dialogue, full-screen map and pause/settings. A click on a GUI must not also place or remove a world object.
- Proposed interaction query returns target entity, hit location, surface orientation, distance, available actions and reason for unavailable actions. Use the same world state for visual highlight and actual validation.
- Continuous actions retain progress only according to the relevant operation's rules. Releasing input, losing reach, moving the target or opening a conflicting interface must have defined outcomes. Do not commit a completed operation twice on input release.
- Accessibility proposals: rebindable actions, sensitivity, invert look, readable text scaling, optional hold/toggle alternatives and color-independent compass cues. Avoid requiring a mouse wheel for essential navigation.
- Tests: remapped controls persist; opening inventory during placement does not consume a material; repeated key events cannot duplicate a committed action; map zoom does not change inventory selection.

### Inventory and physical handling
- Distinguish carried inventory, equipped/held objects, nearby world objects and containers. Each view references the same underlying entity registry. Moving an object between views changes its actual location or containment.
- Proposed inventory interface displays recognizable asset previews, quantity where stackable, condition, material and available actions. Exact grid/list layout, carrying limits and quick-access slots require discussion.
- Objects have dimensions and mass even when represented compactly in UI. Carrying rules must be consistent with physical world placement; exact abstraction for large logs and bulky materials is open.
- Pickup requires accessible object, available carrying capacity under the selected rules and successful transfer. Dropping creates or restores its physical world presence at a valid location, not a duplicate instance.
- A held object can be used, inspected, placed or returned to inventory according to its capabilities. Holding a physical map opens the agreed full-screen view; map possession alone enables the upgraded minimap.
- Containers preserve their contents when moved, stored or transferred. Nested access rules must distinguish accessible inventory from inaccessible storage. Define whether a map inside a carried closed container qualifies before implementation.
- Proposed inventory transactions reserve inputs during assembly, prevent simultaneous consumption by another action and release reservations on cancellation. Save/load must preserve or safely resolve pending operations without loss.
- Tests: pickup/drop round trip preserves identity; transfer between containers conserves quantity; a carried map upgrades HUD; dropping the last qualifying map restores circular HUD; reserved crafting materials cannot be spent twice.

### Material processing and object manufacture
- Define material properties separately from finished item definitions. A branch, processed wooden component and assembled household object are different states or instances linked by transformation provenance.
- Material processing is an actual game action with prerequisites, duration, input state and output state. Keep representations fictional and abstract where appropriate; no real-world hazardous construction tutorials.
- The Internal Crafting Tree records discoveries and dependencies. The Recipe Book GUI communicates known layouts and requirements. The Crafting Book GUI performs interactive physical assembly. These remain three separate systems.
- Proposed recipe definition includes stable recipe ID, version, component roles, acceptable material states, relative arrangement constraints, output definition, knowledge prerequisites and required workspace capability if any.
- A recipe may accept alternative materials only when explicitly defined. Substitutions can change resulting condition or appearance; do not silently accept every object with a similar name.
- The assembly workspace must distinguish selected, positioned, connected and committed components. Visual feedback reflects validation state without automatically completing the arrangement for the player.
- A completed object has creator, creation time, material provenance, condition and actual visual/physical representation. A recipe update must not retroactively transform existing manufactured objects.
- Repairs and disassembly are proposed related operations. They must account for actual recoverable components and changed condition; avoid infinite resource loops from repeatedly assembling and disassembling.
- NPC manufacturing uses equivalent prerequisites and accounting, even when the interactive workspace is abstracted offscreen. NPCs cannot bypass material preparation merely because they are not visible.
- Tests: recipe reference consumes nothing; invalid arrangement does not manufacture; valid arrangement commits once; interrupted assembly preserves inputs; alternative material follows defined rules; old crafted objects survive recipe version changes.

### World generation pipeline and regional continuity
- Proposed generation stages: world seed and bounds; terrain/elevation; climate and water; soil and vegetation; animal habitats; resource distribution; navigable regions; population and settlement placement; initial historical state; validation.
- Generation stages should have reproducible seeds and version identifiers. Changes to a future generator must not regenerate already persisted terrain or settlements in an existing save.
- The starting region combines grass and sand with plausible transitional habitats. The exact region, date, map size, finite/infinite boundaries and terrain scale remain open. The nine populations are an alternate-history seed, not a historical census.
- Establish connected routes and distinguish traversable slopes, water, caves and barriers. Population placement must account for resource access and existing shelters, without forcing a single settlement pattern.
- Proposed regional streaming loads detailed geometry near active actors while preserving authoritative state elsewhere. A region may unload visually without ceasing to exist or losing NPC activity.
- Record terrain edits as persistent changes associated with stable world coordinates. Neighboring region boundaries must agree after edits; avoid seams, duplicated resources or mismatched collision.
- A settlement generated at initialization consists of normal material entities and residents. It obeys the same shelter, inventory and ownership rules as later NPC/player construction.
- Validation should reject or repair invalid initial seeds before play: inaccessible spawn, structures intersecting terrain improperly, disconnected essential routes, missing referenced entities or impossible resource placement. Record generation diagnostics.
- Tests: same generator version and seed produce equivalent initial conditions; changed seed produces variation; unloading/reloading preserves edits; cross-region travel retains actor identity; generated buildings are editable through normal mechanics.

### Navigation renderer and cartography integration
- Confirmed default views: circular at 46 feet (14.0208 m), crafted-map rounded 3:2 at 57 feet (17.3736 m), directly overhead. Preserve all eight compass directions, intermediate ticks, red north and white player heading indicator.
- The approved prototype is the visual target for balance of texture, muted colors and readability, not the final map imagery. Render actual game assets and terrain; no separate cartoon representation of buildings, trees or materials.
- Define a common map projection service that converts world coordinates to map coordinates and back. Compass orientation, player marker and world geometry must use the same coordinate convention. North-up remains the established reference.
- Distinguish camera height, orthographic world coverage and UI pixel dimensions. Orthographic height alone does not change zoom. Calibrate default coverage against the approved prototype rather than assuming altitude uniquely determines visible area.
- Proposed rendering pipeline: render overhead scene into a map texture, cache appropriate static geometry, invalidate affected areas on world edits and update dynamic objects at measured intervals. Do not generate a second authoritative world.
- Construction and demolition publish geometry-change notifications consumed by map rendering, collision, navigation and shelter recognition. A placed object appears at its real world position subject to occlusion and resolution. Avoid showing hidden underground interiors as if visible from above.
- Page Up/Page Down adjust coverage during normal gameplay, with rebindable alternatives. Full-screen map has adjustable scale slider and exact label "Keep for minimap". Unchecked isolates full-screen scale; checked applies scale to active HUD mode. Preserve 46/57-foot defaults for reset.
- Proposed UI settings store circular and rectangular zoom preferences separately. A map acquisition or loss switches mode without discarding previous preference. Exact zoom bounds and increments remain open; the 1–100-foot prototype range is not automatically a release limit.
- Physical map item identity, ownership and recorded geographical knowledge are distinct from user interface preferences. Trading a map may transfer its recorded information, but should not overwrite the recipient's UI settings. Exact discovery, copying and map sharing mechanics require discussion.
- Proposed map knowledge distinguishes currently observed areas, previously recorded areas and unknown areas. Decide whether overhead live rendering reveals unobserved objects within local coverage; do not silently grant NPC omniscience through player HUD.
- Full-screen map may later support pan, markers and route display, but these are not approved requirements yet. Do not introduce automatic quest guidance or modern GPS features into the prehistoric design without discussion.
- Tests: projection aligns player marker with geometry; heading changes correctly; map possession switches shape; slider synchronization works in both modes; unchecked slider leaves HUD unchanged; reset restores reference coverage; terrain changes appear after cache invalidation; hidden geometry follows chosen visibility policy; settings and physical maps survive reload.

### Interface design and presentation
- Keep the visual language consistent with the agreed early-2000s through 2010 textured PC RPG aesthetic. UI should complement the world rather than resemble an unrelated modern mobile game.
- Confirmed interface components: first-person view, compass minimap, upgraded 3:2 minimap, full-screen map, Recipe Book GUI and Crafting Book GUI. Inventory, character creation, settings and conversation interfaces require layout decisions.
- Proposed HUD principles: minimize permanent clutter; expose relevant state through readable indicators; maintain consistent placement; allow text scaling and avoid conveying important information solely by color.
- Do not assume a particular health/hunger bar design, hotbar size, crosshair, dialogue wheel or inventory grid until discussed. These affect moment-to-moment play and should be prototyped before freezing requirements.
- Distinguish UI reference screens from physical objects in the world. The Recipe Book GUI may be a gameplay reference without requiring literal prehistoric literacy; whether it represents personal knowledge or a physical book remains open. Physical journals and maps retain actual object identity.
- Define pause behavior per interface. Whether single-player inventory, crafting or full-screen map pauses world time is undecided; whichever rule is chosen must apply consistently to NPCs and ongoing operations.
- Tests: interface scaling preserves compass readability; keyboard focus does not trigger world actions; switching between recipe and assembly screens retains intended context; opening/closing full-screen map preserves settings.

### Settlement development and infrastructure
- A settlement is a spatial collection of actual structures, residents, routes and resources. A civic group is a separate persistent social identity. Neither is a replacement for individual people or physical objects.
- Growth arises from residents choosing to build, repair, relocate, share resources and establish new activities. Do not spawn finished buildings from population thresholds alone.
- Proposed settlement analysis derives available shelters, occupied homes, storage capacity, accessible resources and travel connections from world state. These summaries inform decisions but do not override personal goals.
- Infrastructure such as paths, storage areas and later public buildings uses ordinary construction and resource accounting. Repeated travel may influence visible paths if a terrain-wear system is approved.
- Abandonment leaves structures, objects and historical records behind. Reoccupation can reuse existing buildings under the same housing rules. A community can migrate while retaining its civic and cultural identity.
- Later city growth, districts and institutions extend this model. Exact city recognition thresholds and governance mechanics remain open; avoid equating a city with a mandatory technology tier.
- Tests: NPC-built structure changes settlement summary; demolished storage changes capacity; migration leaves old buildings intact; new residents can reuse qualifying shelters; multiple groups coexist in one settlement.

### Software subsystem boundaries and contracts
- Proposed C# architecture separates engine adapters from simulation logic. Engine selection is not finalized. Preserve reusable original menu/world concepts without retaining fixed scenario assumptions.
- World service owns entity registry, coordinates, clock and authoritative mutation ordering. Terrain service owns generated terrain and edits. Object/inventory service owns instance identity, containment and transfers. Construction service validates placement and removal.
- Housing service derives shelter/house/home predicates from geometry and sleep records. Knowledge service owns per-person discovery state. Crafting service validates assembly and commits transformations. Map service projects authoritative geometry and manages cartographic presentation.
- NPC core owns shared behavior capabilities and scheduling; individual modules own distinct behavior policies; memory service stores individual records. Group/family services own memberships and relationships, not duplicate character identities.
- Ecology and survival services own resource renewal, food state and needs progression. Persistence service serializes consistent authoritative snapshots and validates references. UI and renderer are consumers of state, not independent sources of truth.
- Proposed cross-system event vocabulary: EntityCreated, EntityMoved, MaterialPlaced, MaterialRemoved, TerrainChanged, InventoryTransferred, AssemblyCommitted, KnowledgeLearned, SleepCompleted, HomeQualificationChanged, GroupMembershipChanged and WorldTimeAdvanced. Names are illustrative, not frozen APIs.
- Events carry stable IDs, simulation timestamp and affected entities. Subscribers must tolerate replay or duplicate notification without duplicating authoritative mutations. Define event ordering and transaction boundaries before implementation.
- Avoid circular dependencies: map does not mutate terrain; housing does not manufacture beds; NPC dialogue does not directly transfer inventory; rendering does not advance biological age. Requests go through owning services.
- Proposed test harness can run simulation without rendering or local inference, using deterministic behavior fixtures. Separate integration tests exercise actual engine, GUI and inference adapters. Neither substitute for the other.

### Integrated verification matrix and next design decisions
- Navigation/terrain: place a visible material, confirm world geometry and map agree, remove it, confirm collision/navigation/map update, save and reload.
- Navigation/inventory: acquire a map, adjust rectangular scale, open full-screen, synchronize with checkbox, drop map, adjust circular scale, reacquire map and verify mode-specific preference.
- Crafting/inventory: inspect recipe, reserve inputs, arrange incorrectly, cancel, verify conservation, assemble correctly, verify output provenance and knowledge unlock.
- NPC/construction/housing: NPC acquires materials, builds dry shelter, sleeps in bed, obtains home association; roof removal changes qualification and NPC can respond through observation.
- World generation/persistence: initialize nine profiles, leave region, advance simulation, return, verify identities, actual resource changes and no duplicate generation.
- Interface/input: open each GUI during an ongoing world action and verify documented pause/cancel behavior, no accidental placement, and correct input focus.
- Priority discussion: moment-to-moment first-person interaction and inventory (pickup, holding, carrying, hotbar, placement freedom and interaction key), followed by character creation/start conditions, survival HUD and time/pause behavior, world scale and historical geography, then detailed crafting workspace layout.
- Maintain a decision register distinguishing confirmed user decisions, proposed defaults, historical research questions and implementation choices. Do not mark an unresolved proposal as approved merely because it appears in this document.


## Fourth specification pass — physical materials and first-build scope

### Design philosophy and release scope
- Translate real-world behavior into coherent playable systems: properties before purposes, simulation before scripted outcomes, simplification without contradiction. A material can acquire a new use through its placement and interactions without requiring a separately named item for each purpose.
- First build is the actual game's foundation, not a disposable demo. Limit quantity of content while retaining extensible architecture, persistent state and functioning cross-system behavior.
- Exactly one initial NPC from each of the nine established population profiles, nine total excluding player. This supersedes the previous proposed 54-person seed. These are individual people with shared NPC core, distinct individual policies, memory and knowledge. Do not pretend nine individuals constitute demographically viable civilizations. Future population expansion uses the same architecture.
- Initial geography remains a grassy/sandy region with a small earthen-house settlement at meaningful distance. Exact allocation of nine individuals among dwellings and locations remains open; do not add unapproved background inhabitants to satisfy settlement appearance.
- First build includes actual first-person interaction, physics, material placement, contextual connections, finite inventory, basic crafting, weather and housing recognition, navigation and persistence. Advanced ecology, hydrology and manufacturing can begin with bounded approximations and expand without replacing identities or saves.

### Asset fidelity and enhancement
- Maintain cohesive low-poly geometry and textured PC RPG aesthetic within the established 2000–2010 visual reference range. User approves enhancing source textures, potentially up to 64x where useful, to achieve much clearer rendered assets such as a tree with a 720p-quality appearance.
- Texture resolution, screen resolution and polygon count are independent. Do not interpret 64x as a mandatory multiplier for every image or 720p as a required texture dimension. Choose resolution by projected screen size, source quality, material needs and measured memory budget.
- Proposed pipeline: inspect licensed source, normalize scale and orientation, enhance or regenerate surface detail, preserve UV compatibility, create appropriate mipmaps and collision representation, compare in shared lighting, record modifications and licensing. Keep original sources separate from derived assets.
- Maintain visual coherence between vegetation, characters, buildings, terrain and handheld objects. The minimap renders these same assets from above, not substitute cartoon artwork. Test distant and close views for consistency, shimmering, memory and frame cost.

### Hybrid inventory and physical possession
- Combine convenient finite Minecraft-like stored inventory with Skyrim-like weight accounting and actual physical carrying locations. Holding an object is a form of inventory possession, not an independent copy of that object.
- An item can occupy a hand, compatible storage location, container or world position. Maintain one authoritative instance and explicit location. A pickup can select a hand when the item requires physical holding; small compatible objects may enter stored inventory.
- Carrying eligibility depends on total mass, dimensions, free hands and available compatible storage. No unlimited abstract storage. Exact initial capacity, weight thresholds, pocket abstraction, hand occupancy rules and hotbar design remain open.
- Distinguish stick from branch and log as separate material classes with meaningful dimensions and handling properties. Sticks can fit regular inventory; full branches may require hand carrying or consolidation; logs use appropriate physical handling. Exact size boundaries are data-driven and not yet fixed.
- Proposed object fields: instance ID, definition ID, dimensions, mass, condition, material composition, location/parent, orientation, physical state and provenance. Storage capability describes permitted sizes and available capacity rather than merely item count.
- Bundling consolidates multiple branches into a single carryable composite while retaining their constituent identities and mass. It improves handling, not weight. Multiple bundles may be carried only when weight and storage/hand rules allow. No magical multiplication of storage.
- Containers and later transport technology extend capacity through actual capabilities. Baskets, bags, carts and vehicles remain expandable systems, not automatic first-build requirements.
- Tests: sticks fit compatible storage; oversized branch requires valid carrying location; full inventory rejects pickup without deleting world item; held item appears once in inventory; bundle preserves constituent count and mass; placing/dropping transfers rather than duplicates; save/reload preserves contents and hand state.

### Branch bundle as reusable physical material
- Confirmed shape is a roughly cylindrical bundle of branches, not a flat panel. It functions as a primitive log-like material with lower structural performance and potentially greater permeability than a solid log.
- Bundle is an ordinary physical composite, not a specialized wall, roof or floor prefab. It may be positioned horizontally, vertically or at other permitted orientations using the shared placement and connection system.
- Supported gameplay uses include carrying/storage, wall and floor assemblies, roof coverage, barriers and abstract fuel-state simulation. Use depends on actual physical placement and state, not an exclusive item category.
- Preserve the original constituent branches and their material properties through assembly, movement and disassembly. A bundle can join a larger assembly without losing its identity. Removing a bundle does not automatically separate its contents.
- Proposed properties include aggregate mass, bounds, rigidity, connection compatibility, surface coverage, permeability, condition and environmental state. Derive composite values from constituents and connections where feasible; avoid arbitrary upgrade tiers.
- Fire is an abstract simulated material state; combustible objects can change state and be consumed by the game simulation. No separate fuel-only bundle asset is required. Exact combustion model remains open.
- Tests: identical bundle definition works in inventory and construction; rotation changes geometry; connected bundle can be detached intact; disassembly conserves recoverable constituents; material degradation changes relevant properties.

### Physics engine and world authority
- Physics is required in the first playable build. World objects are not merely static scenery. Support gravity, collision, mass, friction, momentum, rotation and stable resting states. Buoyancy and structural support are required architectural capabilities; exact first-build fidelity remains open.
- Godot 4/C# with Jolt is a candidate, not a selected engine. Unity/PhysX and other appropriate engines may be evaluated. Preserve simulation logic outside engine-specific adapters where practical.
- Distinguish static terrain, independent dynamic objects, held objects, connected assemblies and sleeping physical bodies. Transitions must preserve identity, transform and appropriate velocity/state.
- Use material-specific friction and collision representations. Avoid the common game-physics behavior where rough materials slide like ice or resting structures jitter indefinitely. Contextual snapping supplements rather than replaces physics.
- Proposed fixed-step physics with bounded catch-up, stable ordering for authoritative gameplay events and interpolation for rendering. Do not promise bit-identical engine physics across hardware; persist committed transforms and connections.
- Sleep stable assemblies to reduce processing, wake when disturbed or support changes. Avoid simulating every constituent as a fully independent active rigid body when an assembly is stationary.
- Tests: unsupported objects fall; collisions respect solid surfaces; rough surfaces differ from slippery ones; held/released object transitions correctly; settled assemblies remain stable; disturbed objects wake; save/reload preserves stable state.

### Contextual snapping and structural assembly
- Confirmed intent: snapping compensates for shortcomings of simulated physical contact. It is not an automatic building blueprint, universal cubic grid, recipe completion threshold or invisible placement magnet that rescues unsupported throws.
- A player may place materials deliberately or release/throw them loosely in the virtual world. Actual trajectory, landing orientation, contact and support determine whether an object settles, connects, or falls away. A missed placement may land on the interior floor instead of becoming part of the roof.
- Proposed processing stages: ordinary dynamic motion; contact detection; candidate connection evaluation; stable settlement; persistent connection creation; assembly graph update; dependent geometry/environment updates. Candidate tolerances and stabilization timing require engine prototyping.
- Candidate connections depend on compatible materials, actual contact, local orientation, support and relative motion. Limit corrective snapping to plausible local adjustment; do not teleport a branch across an open gap or manufacture missing material.
- A loosely placed branch partially supported by an existing structure can remain in a plausible settled position through stabilization. Further compatible objects can connect to it. Coverage emerges progressively from the actual accumulated geometry, including perimeter coverage and later gap filling.
- Bundles placed next to one another can form a coherent wall, floor or other connected assembly. No dedicated wall recipe is required. The same connection logic applies regardless of intended purpose.
- Model assemblies as persistent graphs of constituent IDs and connection records. Each connection records participating objects and relative transform, with optional condition and support metadata. Assembly identity is separate from constituent identity.
- When connected components merge, preserve all constituents. When removal splits the graph, create the resulting independent assemblies without duplication. Removing one object must not erase the entire structure or leave invisible collision behind.
- Proposed compound collision or constrained bodies for stable assemblies. Rendering may batch geometry, but individual objects remain addressable for inspection, removal, repair and persistence. Assembly optimization must not flatten away material layers or gaps.
- Structural support changes may cause components to become dynamic again. Exact strength thresholds and collapse model remain open. Avoid requiring engineering-grade calculations for ordinary gameplay.
- Tests: supported loose material settles; unsupported material falls; nearby incompatible objects do not connect; no snap across an unsupported gap; different placement histories produce different geometry; connected wall acts coherently; individual removal preserves remaining objects; split/merge survives save/reload; NPC construction follows equivalent rules.

### Material layering and environmental interaction
- Materials may be added onto existing assemblies without replacing the underlying objects. A leaf covering over a branch roof remains a distinct material layer and improves simulated rain interception/permeability according to actual coverage.
- Derived assembly properties may include mass, coverage, permeability, insulation, rigidity and condition. Distinguish these properties: a coherent structural assembly is not automatically impermeable, and a waterproof surface is not automatically structurally strong.
- Proposed local surface sampling tracks coverage and gaps rather than assigning a single universal quality value to an entire building. Environmental queries use actual geometry and material properties.
- Layer additions/removals update visual geometry, collision where relevant, rain behavior, assembly mass and minimap appearance. Existing branches remain present beneath covering materials.
- Physical barriers may influence animal movement, fish movement and simulated water flow depending on geometry and permeability. These are emergent in-game uses of ordinary assemblies, not specialized prefabricated objects.
- Water should eventually have coherent depth, direction, flow and obstruction response. Begin with bounded abstract hydrology suitable for performance; exact fluid model, flood behavior and fish simulation scope remain open. No claim of real-world engineering accuracy.
- Tests: adding covering changes permeability without replacing base objects; removing covering restores underlying properties; gaps remain meaningful; physical barrier affects simulated traversal/flow according to implemented model; unrelated structures are unaffected.

### Revised shelter, house and home recognition
- Supersedes any earlier wording requiring an absolutely dry floor. The qualifying criterion is interception of direct rainfall over a usable floor region. Rain redistributed by an overhead branch assembly may drip indirectly onto the floor without automatically disqualifying shelter.
- Shelter: usable floor region with sufficient protection from direct rainfall. House: qualifying shelter with a functional door associated with its entrance. Home: qualifying shelter or house containing a bed in which the person has slept. Preserve shared player/NPC rules.
- Distinguish direct exposure, intercepted/redistributed precipitation and resulting wetness. Floor moisture is a separate environmental quality metric. A basic branch roof can qualify even when porous; leaves improve protection rather than unlock house status.
- Proposed evaluator samples potential direct rainfall against overhead geometry, identifies coherent covered regions and associates actual entrances/doors. Exact coverage threshold, treatment of wind-driven rain, gaps and open doors require tests and user review.
- No mandatory weather event is required to evaluate potential protection. Classification derives from physical state even during clear weather. Actual rainfall updates wetness and environmental conditions separately.
- Do not classify an uncovered bed or walls alone as a shelter. A large exposed opening may invalidate affected floor coverage; incidental indirect dripping alone does not. A cave can qualify through natural overhead geometry.
- Recompute only affected regions after assembly changes, terrain edits, door changes or removal of cover. Preserve historical sleep records even when current qualification is lost. Exact automatic restoration of home association after repair remains a decision.
- Quality metrics are independent from binary classification: rain interception, indirect leakage, wind exposure, thermal conditions and structural condition may affect comfort and NPC preferences without requiring arbitrary house tiers.
- Acceptance: uncovered floor fails; basic connected branch roof intercepting direct rain qualifies as shelter; adding door qualifies as house; indirect drips do not invalidate; sleeping in bed establishes home; adding leaves improves weather protection without changing classification; removing enough overhead material invalidates affected coverage; save/reload reproduces classification.

### Crafting interface reference and first-build restraint
- TerraFirmaCraft's interactive pattern-shaping concept is a gameplay reference. Implement original code, artwork and interface rather than copying proprietary assets or source without applicable permission/license review.
- Preserve Internal Crafting Tree, Recipe Book GUI and Crafting Book GUI as separate responsibilities. A reusable abstract material-shaping interface can retain partially processed items and feed the assembly system. Exact pattern dimensions and interface layout remain open.
- Keep first-build recipe/material library small and functional. Do not confuse broad architectural capability with a requirement to ship every historical manufacturing process immediately.

### Cross-system release verification
- Scenario 1: acquire small stored objects and a held branch, consolidate compatible branches, verify capacity and mass, place bundle, reconnect and remove it, reload and verify constituent identity.
- Scenario 2: release virtual materials toward a structure with different landing outcomes; supported contact can stabilize, unsupported material falls, successful connections form actual coverage without a prefab replacement.
- Scenario 3: connected branch roof qualifies under direct-rain rule, door establishes house, bed sleep establishes home, leaf layer improves permeability, roof removal updates qualification and map.
- Scenario 4: seed exactly nine NPCs with distinct identities and appropriate knowledge, verify independent actions, memory, shared physical rules and persistence. Additional population stress tests are separate from default world population.
- Scenario 5: compare enhanced assets in first-person and approved overhead minimap views; verify same actual geometry, stable collision and coherent visual style.
- All scenarios are proposed acceptance tests, not completed execution results. Engine choice, initial inventory capacity, snap tolerances, water model and exact asset budget remain open.


## Release scope clarification — first build versus mature game
This section is additive. Existing population counts and earlier requirements remain unchanged. Distinguish initial playable scope from long-term architectural capability and mature-game content. The first build is not a demo, and later expansion is not a replacement of its simulation.

### Population scope
- First build: exactly one individual of each of the nine established population profiles, excluding the player. This establishes functioning shared NPC capabilities and distinct individual behavior, identity, memory and knowledge.
- Preserve the earlier 54-person expansion proposal as a historical planning target for a subsequent populated-world milestone, not as a replacement for the nine-person first build or a final population cap. The earlier distribution was 4 precavemen, 6 Neanderthals, 4 Denisovans, 5 cavemen, 6 primitive nomads, 8 tribal humans, 10 early settlers, 5 advanced prehistoric humans and 6 early agricultural humans.
- Mature game: populations can grow, migrate, form families, establish groups and settlements, and change over generations. Exact final starting population, regional densities and simulation capacity remain undecided. No fixed maximum is established by the initial seed.
- A population profile is not a species-only classification or a hardcoded personality. Preserve the distinctions among ancestry, lifestyle, cultural membership and acquired knowledge.
- Expansion must use the same NPC core, individual behavior contracts and persistence format. Adding residents must not reset existing people or grant universal knowledge.

### Scope matrix
| System | First playable build | Mature-game target |
|---|---|---|
| World | One coherent grassy/sandy starting region, editable terrain, basic settlement | Connected diverse regions, evolving geography and long historical continuity |
| People | Nine distinct seeded NPCs, independent memory and basic activities | Generations, larger populations, complex communities and individual histories |
| Physics | Functional rigid-body motion, contact, stable assemblies and persistence | Scalable assemblies, richer environmental and material interactions |
| Construction | Small material library, contextual snapping, walls/floors/roof assemblies | Diverse architecture, infrastructure and monumental construction from materials |
| Inventory | Hands, finite compatible storage, mass and bundles | Diverse containers, clothing storage, transport and logistics |
| Crafting | Small functional discovery, reference and interactive assembly library | Extensive era-appropriate manufacturing and knowledge transmission |
| Housing | Direct-rain interception, door and sleep rules | Rich comfort, maintenance, household and environmental quality simulation |
| Weather/water | Basic coherent environmental states and bounded interactions | Expanded hydrology, climate, seasonal effects and ecological feedback |
| Navigation | Approved circular and 3:2 views, live geometry, scale controls and map item | Expanded cartography, historical maps and later technologies |
| Assets | Small cohesive enhanced low-poly library | Broad historically appropriate library with consistent visual fidelity |
| Economy | Basic possession, resource transfers and exchange | Local economies, institutions and later financial systems |
| Persistence | Save/reload authoritative entities, terrain, assemblies and individual state | Long-lived worlds, migrations, historical records and compatible expansions |

### First-build completeness criteria
- Each included mechanic must work end to end, not merely have a menu, stub or decorative representation. A limited content library is acceptable; broken identity, resource conservation or save/reload is not.
- A player can enter the world, move, interact with ordinary materials, carry compatible objects, use the basic crafting interfaces, place and remove materials, establish a qualifying shelter or house and use navigation.
- NPCs are real independent simulation participants. Each of the nine has a stable identity, meaningful starting knowledge, basic perception, activity selection and persistent memory. More complex social behavior can be expanded later.
- First-build housing, inventory and physics use the same authoritative objects. A material placed in the world is no longer simultaneously carried; a removed material updates assembly, collision, map and housing state.
- First-build navigation includes the approved 46-foot circular and 57-foot rounded 3:2 defaults, eight directions, actual overhead world imagery, physical map possession upgrade, keyboard zoom and full-screen scale synchronization.
- First-build acceptance requires observable behavior and save/reload checks. A successful compile alone does not demonstrate a functioning system.

### Expansion contracts and compatibility
- Add new material definitions and capabilities through versioned data and shared services. Avoid hardcoding the first nine people, one region or initial material list into core simulation logic.
- New content may add object properties, recipes, population profiles, institutions or environmental rules without rewriting existing identities. Use explicit migration for schema changes.
- Existing assemblies retain constituent IDs and transforms when new materials or construction capabilities are introduced. Existing objects do not become newer objects merely because technology progresses.
- Introduce new shared NPC capabilities centrally while preserving individual policies, memories and local knowledge. An economy update may enable new activities without forcing every NPC to adopt them.
- Historical progression is not a release schedule imposed on the world. Software updates introduce capabilities; in-world people discover and use them according to their circumstances and knowledge.
- Mature-game systems should remain optional or locally relevant where appropriate. A prehistoric person does not gain modern banking, cartography or manufacturing knowledge merely because those features exist in the installed game.

### Simulation depth and performance planning
- Separate content quantity, behavioral fidelity and runtime simulation detail. Nine NPCs can have meaningful individual behavior even while the initial world is small.
- Proposed simulation detail tiers: active nearby actors and physical objects; distant actors with summarized but persistent activities; inactive stable geometry represented by saved authoritative state. Exact scheduling and transitions require profiling.
- Never treat unloading as deletion. Distant activity must conserve time, resources, identity and meaningful consequences. Returning to a region should reveal the results of elapsed simulation rather than a regenerated scene.
- Stable structural assemblies may use compound collision and sleeping bodies while retaining constituent records. Wake or recompute affected components after disturbance.
- Measure performance separately for rendering, physics, NPC inference, navigation, world streaming and persistence. Establish budgets from actual tests before selecting final population limits.
- Scale testing should progress from nine individuals to the historical 54-person proposal and larger synthetic populations as appropriate. Stress-test populations are not changes to default game content.

### Release gates and decision tracking
- Foundation gate: first-person movement, authoritative world objects, physics, finite inventory and reliable persistence.
- Construction gate: material placement, contextual connections, reversible assemblies, direct-rain housing recognition and live minimap updates.
- Crafting gate: independent knowledge tree, recipe reference and interactive manufacturing with resource accounting.
- Population gate: nine independent NPCs with shared capabilities and distinct identities, memory and activities.
- Integration gate: cross-system scenarios run in the actual selected engine, including save/reload and interrupted operations.
- Expansion gates: additional assets, populated regions, family and group continuity, deeper ecology and historical institutions. Sequence remains subject to user review.
- Track each requirement as confirmed, proposed, implemented, verified or deferred. A deferred mature-game feature must not be mistaken for a failed first-build requirement; a required first-build feature must not be silently deferred.
- Engine, initial inventory capacity, exact interaction bindings, snapping tolerances, historical geography, final population targets and simulation budgets remain unresolved. No implementation or verification is claimed by this specification.


## Fifth technical specification pass — operational contracts and failure semantics
This additive pass proposes implementation-level contracts for the previously established game. It does not revise NPC counts, first-build scope, approved controls or navigation defaults. Suggested field names and algorithms are illustrative until engine and schema decisions are made.

### Entity definitions, instances and composition
- Separate reusable definitions from individual instances. A branch definition describes typical appearance, material and capabilities; an instance records the actual branch's dimensions, condition, location and history. Changing a definition must not silently erase instance-specific values.
- Assign stable identifiers to people, objects, assemblies, containers, terrain regions and world records. Names and display labels are not identifiers. Never reuse an identifier for a different object after deletion.
- Proposed instance record: entity ID, definition/version ID, world ID, creation timestamp, material composition, dimensions, mass, condition, location reference, transform, ownership reference and lifecycle status. Store optional capabilities separately rather than requiring every entity to implement every possible behavior.
- Define location as a mutually exclusive state: world placement, held by person, contained in storage, constituent of composite, or retired/consumed. A composite may itself be held, stored or placed. Resolve effective world position through the parent chain when relevant.
- A branch inside a bundle remains a constituent, not a second independent loose object. A bundle inside a larger assembly retains its constituent hierarchy. Prevent containment cycles and self-parenting.
- Distinguish ownership, custody and physical location. A person carrying another person's basket has custody without automatically acquiring ownership. Ownership rules must be separate from collision and inventory eligibility.
- Use explicit transformation provenance for manufactured objects. A material may change state while retaining identity, or be consumed into a new object with links to inputs, depending on the operation. Define this per transformation rather than arbitrarily changing identity.
- Preserve actual instance appearance and condition through transitions. Picking up a weathered branch and dropping it should not instantiate a pristine replacement.
- Proposed lifecycle states include active, contained, incorporated, consumed and removed. Historical records may reference retired objects without making them available for pickup.
- Validate references at creation, transfer and load. Missing definition or invalid parent is a diagnosable data error, not permission to silently delete the item.
- Acceptance: duplicate display names remain distinct; bundle hierarchy resolves correctly; attempted containment cycle is rejected; pickup/drop preserves condition; retired entities cannot be acquired again; definition updates preserve existing instances.

### Authoritative actions and transaction boundaries
- Separate an actor's intent from the result of an action. A request to pick up, place, transfer, assemble or use an object is not proof that the operation succeeded.
- Proposed action envelope includes action ID, actor ID, target IDs, intended operation, expected state version and simulation timestamp. Result includes committed changes or a specific failure reason.
- Validate actor existence, target availability, physical reach where relevant, possession, compatibility and current operation state before mutation. Recheck conditions at commit if the action takes time.
- A single committed action changes all related authoritative records consistently. For example, pickup changes the item's location, hand/storage occupancy and physical-body state together. Rendering and sound respond after commit.
- Failed operations must not consume resources, create duplicate items, advance unrelated tasks or emit success notifications. If a partially completed operation legitimately changes material state, record those changes explicitly.
- Use reservations for contested resources and ongoing crafting operations. A reservation is not ownership or completed consumption. Define expiration, cancellation and release semantics.
- Handle two NPCs attempting the same resource through authoritative ordering. One may succeed; the other observes failure and replans. Do not clone the resource to satisfy both.
- Proposed action states: requested, validated, in progress, committed, canceled and failed. Each action has a defined transition table. Repeated completion notifications cannot commit twice.
- Separate simulation events from user-interface messages. A success sound cannot create an item; a map refresh cannot mutate construction.
- Acceptance: competing pickups yield one owner of the physical instance; interrupted action has documented outcome; repeated commit is idempotent; rejected placement preserves inventory; save during a pending action resumes or resolves according to documented policy.

### Player embodiment and object interaction
- The player is an embodied person in the same world as NPCs. Camera position, body position, reach and held-object transform are related but not interchangeable.
- Proposed interaction pipeline: camera aim query, candidate selection, capability lookup, action request, authoritative validation, visual feedback. A highlighted target must refer to an actual entity or terrain location.
- Distinguish inspect, acquire, hold, place, release and remove as separate action intents. Existing left-click place and right-click progressive removal remain approved defaults; exact additional bindings remain open.
- Placement preview may show intended orientation and contact without creating a physical object. Preview geometry must not block movement, qualify as shelter or appear as a completed structure on the minimap.
- Held objects use an explicit attachment transform and collision policy. Prevent a held object from simultaneously acting as an independent loose body. Exact obstruction behavior and hand animation are prototype decisions.
- Releasing an object transfers it to world physics with an appropriate initial state. The virtual object may settle, connect or fall according to actual contact. No guaranteed successful construction merely because the player intended it.
- Selecting a constituent of a connected assembly must resolve to that constituent rather than indiscriminately selecting the entire assembly. A separate assembly-level inspection may expose aggregate properties.
- Proposed feedback distinguishes invalid reach, unavailable hand, incompatible storage, obstructed placement and unsupported contact. Avoid generic failure messages when a specific reason is available.
- Character movement, interaction reach and carrying constraints must remain internally consistent across camera modes and interface transitions. Do not permit map or inventory interfaces to bypass world interaction validation.
- Acceptance: preview never becomes an authoritative object; held item appears once; releasing transfers to physics; constituent selection is accurate; opening a GUI cannot accidentally place or remove an object.

### Inventory topology and capacity accounting
- Model hands and storage as explicit locations with compatibility and capacity. The hybrid inventory is not a limitless abstract bag. Total carried mass includes nested containers, bundles and held objects.
- Proposed capacity dimensions: total carried mass, location-specific volume or dimensions, occupied slots and hand availability. Exact numerical limits and the amount of inherent storage remain undecided.
- A container contributes its own mass plus contents. A bundle contributes constituent mass plus binding material if represented. Consolidation may improve handling but cannot reduce actual mass without a recorded transformation.
- Do not double-count a nested item's mass in both its container and the person's aggregate. Use a consistent recursive accounting method with cycle validation.
- Stack representation is a UI convenience for compatible items, not permission to erase meaningful individual state. Objects with differing condition, provenance or composition may need separate instances or distinguishable stack entries.
- Moving an item between storage locations requires compatibility at the destination. A full or incompatible destination leaves the original item where it was.
- Proposed accessible inventory query distinguishes carried accessible storage, closed/inaccessible storage and remote storage. Exact map eligibility for nested closed containers remains open.
- If capacity changes because a container is removed or damaged, resolve its contents explicitly. Do not silently discard excess items or allow permanently invalid inventory.
- Inventory views should show aggregate mass, storage occupancy and held objects in a consistent manner. Exact layout, hotbar and equipment slots require user design discussion.
- Acceptance: nested mass is correct; full storage does not delete pickups; incompatible large branch cannot enter small storage; bundle count remains accurate; removing storage preserves contents through documented behavior.

### Physics contact and connection lifecycle
- Preserve ordinary physics for loose materials. Contextual snapping is a limited correction for plausible contact and stable resting behavior, not an unrestricted attraction system.
- Proposed contact candidate record includes participating entities, contact region, relative orientation, relative motion, support context and material compatibility. Exact thresholds must be established experimentally in the chosen engine.
- A contact candidate is not yet a persistent connection. Evaluate stability and compatibility before committing. Rejected candidates remain governed by ordinary physics.
- Connection records retain endpoint IDs, local transforms, connection type, condition and relevant support metadata. Store the actual committed relationship rather than trying to reconstruct every connection from approximate positions on load.
- Different connection mechanisms may eventually coexist, including ordinary settled contact, deliberate attachment and composite containment. Their strength and removal behavior need not be identical.
- Stabilization must not produce large positional corrections, create unsupported geometry or erase the consequences of a missed placement. Preserve the player's actual placement history.
- Connected assemblies may be represented by compound collision or constraints. The engine representation is a derived optimization; authoritative constituent and connection records remain intact.
- When a connection is removed, recompute affected connected components. Preserve transforms and identity. Components that lose support may resume ordinary physics; stable components need not wake unnecessarily.
- Avoid rebuilding an entire settlement's physics representation after every local edit. Track affected assembly regions and defer expensive derived updates only when doing so cannot expose contradictory gameplay state.
- Proposed diagnostics include candidate rejection reasons, connection graph size, active body count, sleeping body count and rebuild duration. These support debugging without changing gameplay outcomes.
- Acceptance: loose material falls when unsupported; valid contact can stabilize; incompatible contact does not connect; connected assembly remains stable; removing one constituent does not remove unrelated material; save/reload restores graph and collision.

### Derived geometry, coverage and environmental state
- Distinguish visible mesh, collision representation, navigation representation, environmental coverage and minimap rendering. All derive from the same authoritative terrain and object transforms, but may use different approximations.
- A geometry edit publishes affected bounds and entity IDs. Consumers update relevant regions rather than independently inventing world state.
- Housing recognition evaluates potential direct rainfall interception over usable floor regions. Indirect redistributed moisture is a separate quality measure, not an automatic failure.
- Proposed environmental sample fields include direct exposure, intercepted precipitation, indirect leakage, surface wetness and local temperature. Exact units, thresholds and update rates remain open.
- Layered materials retain their identities and order. A leaf covering can alter simulated permeability without replacing the branch assembly underneath.
- Distinguish coverage from collision: a thin visual covering may intercept some rain without becoming a rigid walkable floor. Conversely, a solid collision proxy does not prove complete weather protection.
- Water interaction uses bounded gameplay abstractions. Track relevant local water state and obstruction effects without requiring full computational fluid dynamics in the first build. Avoid real-world engineering claims.
- Material degradation may change environmental properties over time. First-build depth is limited; future decay, maintenance and climate interactions must use the same object identity model.
- Proposed derived-state versioning allows consumers to detect stale results. If a roof is removed, housing and navigation queries must not indefinitely report the old geometry.
- Acceptance: covering improves modeled protection; removal restores prior exposure; direct-rain qualification is independent of indirect drips; collision and minimap agree with actual placed geometry; unrelated regions are unaffected.

### Housing identity and occupancy records
- Separate a recognized shelter region, house classification, personal home association, ownership and household membership. These are related but not equivalent.
- Proposed shelter record references a usable floor region, supporting geometry, coverage evaluation and classification version. It is a derived recognition record, not a prefab building entity.
- A house requires a qualifying shelter and a functional door associated with its entrance. Nearby unrelated doors must not satisfy the predicate.
- Personal home association requires a qualifying shelter or house and an actual sleep event in a bed within it. Store person ID, bed ID, location and simulation time for that event.
- Multiple people may establish home associations in the same structure. This does not automatically transfer property or create a family relationship.
- When coverage changes, recompute qualification. Historical sleep events remain valid historical facts even if current home status changes. Automatic restoration after repair remains an open policy.
- A bed moved to another structure does not carry the original location's home qualification with it. Exact reassociation rules require discussion.
- Comfort and quality are independent of classification. Primitive porous roofs can qualify; later improvements affect environmental quality and preferences.
- Proposed recognition diagnostics identify failed criteria, such as uncovered usable area or missing associated door, without requiring players to label buildings manually.
- Acceptance: uncovered bed fails; covered branch shelter qualifies; door upgrades classification; actual sleep establishes home; indirect leakage does not disqualify; removal of sufficient coverage invalidates current classification.

### NPC activity execution and personal knowledge
- Preserve the shared NPC core and distinct individual behavior modules. The core provides perception, action execution, memory access and scheduling; individual policy selects goals and priorities.
- A proposed activity record contains actor ID, goal, current step, relevant known targets, prerequisites, reserved resources, progress and outcome. Persist meaningful unfinished activity rather than restarting every task after load.
- NPCs act on their own observations and remembered information, not the complete authoritative world database. The action executor may validate actual state, but failure does not automatically reveal every hidden cause.
- Separate knowing that an object exists from knowing its current location, ownership or condition. Memories can become stale. Reobservation or communication can update them.
- Shared capability updates do not grant every individual the same recipes, habits or intentions. Knowledge acquisition remains personal and can spread through observation, teaching or experience.
- Proposed planning cycle: perceive relevant environment, retrieve personal context, evaluate needs and goals, choose feasible activity, request actions, observe results, update memory. Exact inference frequency and planner design remain open.
- Use structured action requests from offline AI rather than allowing generated dialogue or reasoning to directly mutate authoritative state. Validate requests through the same services used by the player.
- If inference is slow or unavailable, preserve the person's current state and use documented scheduling behavior. Do not fabricate completed actions or replace individual memories with generic personality text.
- Distant activity may use summarized execution, but must preserve prerequisites, resource accounting and meaningful consequences. It cannot manufacture a finished building without corresponding material changes.
- Acceptance: distinct individuals choose different activities; stale knowledge can cause a failed attempt; observation updates memory; competing resource requests resolve consistently; reload resumes meaningful activity; new shared capability does not erase individual policy.

### Simulation time, scheduling and region transitions
- Use one authoritative simulation clock for age, weather, needs, activities, manufacturing and historical records. Rendering frame rate and real-world wall time are not interchangeable with simulation time.
- Proposed scheduling separates physics steps, gameplay updates, environmental updates and NPC decision intervals. Each subsystem receives explicit elapsed simulation time.
- Define pause semantics for menus, inventory, crafting and full-screen map before implementation. Do not assume all interfaces pause or all continue; user decision remains open.
- A region can transition between active detailed simulation and distant summarized simulation without losing authoritative entities or activity progress.
- Before unloading, commit relevant physical transforms, assembly changes and pending activity state. On reload, restore them and reconcile elapsed simulation according to documented rules.
- Avoid advancing a person's needs twice because both a distant scheduler and active scheduler process the same interval. Maintain explicit ownership of simulation intervals.
- Random outcomes that affect persistent state require reproducible or recorded results. Save enough state to avoid rerolling committed events on load.
- Proposed diagnostics track simulation lag, pending work, active region count and scheduler ownership. Performance degradation must not silently accelerate or duplicate time.
- Acceptance: age and needs advance consistently; pause follows selected policy; region transitions do not duplicate time; committed random outcomes persist; active and distant scheduling conserve resources.

### Save format, recovery and compatibility
- Preserve the original project's useful JSON persistence concept while designing a versioned world-level format. Exact storage engine and file layout remain open; large-world scaling may require additional formats.
- Proposed save manifest includes world ID, schema version, generator version, simulation timestamp, content dependencies and references to authoritative state sections.
- Persist entities, containment, assemblies, terrain edits, people, personal knowledge, memories, activities, group memberships, environmental state and map information. User-interface preferences are distinct from physical world objects.
- Save at a consistent simulation boundary or use an equivalent transactional snapshot mechanism. Do not capture an item in both its pre-transfer and post-transfer locations.
- Proposed atomic save workflow writes a new complete snapshot, validates required sections and then promotes it to the active save. Preserve a recoverable previous snapshot where practical.
- On load, validate unique IDs, reference integrity, containment acyclicity, assembly endpoints and required definitions. Report failures clearly rather than silently deleting unknown content.
- Rebuild derived collision, navigation, coverage and map caches from authoritative state. Do not treat a stale cached image as proof that a structure still exists.
- Migrations must be explicit, versioned and testable. Preserve original legacy saves; do not silently reinterpret a text-era character as a fully initialized 3D world.
- Missing optional content should have a documented compatibility policy. Missing essential definitions may require refusing load with a clear explanation rather than inventing substitute objects.
- Acceptance: interrupted save leaves recoverable state; duplicate IDs are detected; save/load preserves exact material composition; migration preserves identities; legacy save remains untouched; derived caches rebuild correctly.

### Test design and observable completion
- Establish unit tests for entity transitions, mass accounting, connection graphs, housing predicates and knowledge prerequisites. Establish integration tests for actual engine physics, GUI input and rendering.
- Use deterministic fixtures for simulation logic and controlled engine scenes for physical behavior. Do not claim actual physics correctness from mocked contact events alone.
- Each test records initial state, action, expected authoritative changes, expected derived changes and persistence outcome. Include negative cases and interruption cases.
- First-build regression suite must include the approved nine-person seed without modifying any population plan. Later stress tests may use the separately documented expansion targets.
- Proposed end-to-end fixture: enter world, acquire materials, use inventory and crafting interfaces, construct connected shelter, establish house/home qualification, observe map update, save, reload and continue interaction.
- Test failures should identify the owning subsystem and actual observed state. A successful compilation, screenshot or UI label is insufficient evidence of end-to-end correctness.
- Maintain a traceability register connecting confirmed requirements to implementation files and executable tests once development begins. Record proposed features separately from approved requirements.
- Final release gates require actual execution evidence. This specification pass adds no gameplay code and does not claim any test has run.

## Sixth specification pass — embodied gameplay, chronology, individual psychology and emergent civilization

This additive pass records the subsequent design discussion. Explicitly approved decisions below take precedence over conflicting earlier proposals; earlier text remains as historical design context. Proposed algorithms, storage schemas, numerical defaults and release sequencing are not approvals. Preserve the nine-person first build and separately documented 54-person expansion proposal without alteration. The mature simulation remains open-ended.

### Approved embodied input and construction

- The gameplay reference combination is Minecraft, Stranded Deep and The Forest: simple direct interaction, physical loose objects, visible carrying and embodied manipulation. Do not replace material-level construction with prefab wall placement or mandatory building blueprints.
- Default bindings approved: WASD movement, mouse look/aim, E pickup/interact, left mouse place held material, hold right mouse progressive removal/breaking, Q drop, R rotate, Tab inventory, 1–9 hotbar, Space jump, Ctrl crouch, Shift sprint. Bindings are reconfigurable. Tap Q drops; holding Q and releasing throws. A hand-swap binding is required; F is a proposal, not a confirmed key.
- Precise placement and loose throwing operate on the same authoritative physical object. Neither path creates a second object, grants a different material definition, or bypasses contextual support and connection rules. A missed roof throw may fall through to the floor. A supported, suitably aligned branch may join an existing assembly. The connection system compensates for unstable game contacts, not for impossible geometry.
- Preserve progressive removal, reversible assembly, material identity, weather interception and indirect dripping rules from earlier passes. A branch roof need not be impermeable to qualify as shelter. Additional layers improve performance rather than switching to a separate roof item.
- Proposed interaction transaction: resolve input context, identify held instance and target, validate reach and current possession, preview when applicable, commit release or placement, process physics contacts, evaluate connection graph, invalidate affected coverage and navigation caches. An interrupted or rejected operation must not duplicate or delete material.
- Input context ownership prevents typing into dialogue or a menu from also dropping an object or breaking a wall. Focus changes cancel uncommitted charge/placement states. Save/load preserves committed physical state, not a phantom input press.

### Inventory, equipment and embodied handedness

- Approved inventory presentation: two rows of nine visible slots when opened. The lower nine are the ordinary gameplay hotbar; the upper nine appear only in inventory. These are eighteen initial visible positions, not eighteen as an absolute item-count limit. The hotbar is a view of inventory/accessible items, not a second copy or additional storage.
- Combine Minecraft-style accessible slots with Skyrim-style weight accounting and physical carrying constraints. Lightweight items may occupy additional inventory rows when sufficient legitimate storage exists. Scrolling or equivalent expansion is proposed. Stacking must respect actual item compatibility, mass, condition and container capacity.
- A character cannot acquire a load beyond their current strength/carry capability; the approved default is refusal rather than a conventional overencumbered walking state. Physical dimensions, accessible storage, free hands and attachment compatibility also matter. Exact capacity functions and exceptional handling of an already-carried load after injury or fatigue remain open.
- The character representation in the inventory is for body-mounted equipment and storage, not left/right hand boxes. Head, back, torso, waist and other anatomical locations may host compatible items. A basket may be carried or equipped in an appropriate location; a modified basket may gain back-mounted compatibility while retaining its identity and contents. No invisible capacity bonus detached from an actual container.
- Natural handedness is generated or inherited as an individual trait and persists across saves and succession. Active hand is a separate interaction state. Hand swapping does not rewrite natural handedness. Compatible objects may be held independently; objects requiring both hands occupy both. Non-dominant proficiency and acquired ambidexterity are distinct from birth traits. Exact inheritance and practice models remain open.
- Children inherit biological tendencies with variation, not a parent's learned crafting proficiency, personal memories or arbitrary inventory. A child may learn skills from parents through ordinary teaching and practice.
- Proposed data separation: PersonIdentity, BodyTraits, PhysicalCapabilities, HandOccupancy, EquipmentAttachment, ContainerInstance, InventoryView and HotbarReference. A hotbar reference resolves to an accessible instance or compatible stack and becomes unavailable when that object is no longer accessible. Container mass includes contents recursively without counting an item twice. Prevent containment cycles and incompatible attachment conflicts.
- Acceptance: eighteen light items do not exhaust capacity merely by occupying the initial view; a nineteenth eligible item is accessible through expanded inventory. An excessively heavy item remains in the world after refused pickup. A basket converted to wearable storage retains contents. Hand swapping preserves handedness. Dropping a held item removes its possession reference and produces exactly one world instance. Save/load and character succession preserve actual equipment and carrying state.

### Character statistics and survival state

- Approved menu reference: GTA San Andreas statistics presentation, using categorized horizontal progress bars with original game artwork and styling. The statistics menu is separate from inventory and crafting. Pause-menu access is proposed. No copying proprietary artwork or implementation.
- Proposed categories: Physical, Skills, Personal, General and Social. Physical candidates include strength, endurance, dexterity, agility, coordination and perception. Skill candidates include construction, crafting, gathering, fishing and agriculture. Personal includes age and handedness. General records lifetime activities; Social exposes appropriate relationship or reputation information without revealing inaccessible NPC private memories.
- Strength has a real effect on carrying capability. Separate underlying capability, learned skill, factual knowledge, subjective belief, inherited trait and temporary condition. A character may know a recipe without the proficiency or physical capability to execute it. Do not collapse these distinctions into one level number.
- Bars are presentation, not necessarily the authoritative numeric representation. The approved reference does not settle numerical scales, progression curves, maximums or experience-point policy. Proposed growth through practice and life events rather than arbitrary skill-point allocation remains subject to confirmation.
- Health, stamina, hunger and thirst are the four approved persistent HUD indicators. Fatigue and temperature are additional proposed simulation concerns whose display policy is undecided. Stamina is short-term exertion capacity; fatigue is longer-term tiredness. Keep survival needs and psychological states distinct while allowing documented interactions.
- Apply comparable underlying needs and physical constraints to NPCs. Their needs create reasons to rest, obtain resources, maintain shelter and cooperate. Distant simulation may abstract individual actions but must not create unlimited resources or bypass consequences.
- Acceptance: increased strength changes eligible load; a skill change does not silently rewrite factual knowledge; temporary conditions do not permanently rewrite inherited traits; displayed values match authoritative character state; succession displays the successor's actual stats.

### Approved HUD composition and responsive layout

- Final approved layout is the combined mockup with the subsequent thirst/hunger swap. Bottom-left: full-size minimap with eight-direction compass. Upper-right: health above stamina. Bottom area: large nine-slot hotbar, approximately centered with a permissible right bias. Above hotbar slots 6–9: thirst on the left, hunger on the right, arranged horizontally. Center: unobtrusive crosshair.
- Do not shrink the minimap to achieve exact hotbar centering. The user explicitly rejected that compromise. The hotbar may be slightly off center and spacing may be compact. Preserve readable, relatively large slots and full map proportions. Exact pixel sizes were not approved; mockup coordinates are visual references, not fixed resolution constants.
- Reference colors in approved mockups: muted red health, green stamina, blue thirst, ochre hunger; dark translucent slot backgrounds and light selected-slot outline. Final artwork and accessibility options remain open. Maintain distinguishable labels or equivalent non-color cues.
- Preserve circular default minimap and rounded rectangular 3:2 upgraded map, approved viewing heights of 46 and 57 feet respectively, eight compass directions, map zoom controls and physical-map ownership rules. Viewing height and HUD footprint are separate parameters.
- Proposed responsive layout uses bottom-left map anchor, bottom hotbar anchor, upper-right vital anchor and hunger/thirst anchored to the hotbar's right four slots. Recalculate spacing on resolution/aspect changes and map mode transitions. Favor compact gaps and modest hotbar displacement over reducing the approved map footprint. Extremely narrow aspect handling and independent HUD scale settings remain open.
- The actual minimap depicts world geometry, not the illustrative trees and landscape in the conversation mockups. Preserve physical changes, cartography and zoom behavior from earlier requirements.
- Acceptance: circular and rectangular maps remain legible at supported resolutions; hotbar retains nine usable slots; thirst is left of hunger; health is above stamina; crosshair remains centered; opening inventory reveals the additional row without duplicating items; map expansion does not obscure essential interaction controls. Compare actual rendered screenshots against approved composition.

### Chronology, Greek cultural timekeeping and astronomical world state

- The latest preferred cultural calendar is Greek-inspired rather than the previously discussed Julian presentation. Use the ancient Athenian/Attic calendar as the reference for month naming and lunisolar organization. This is an alternate-history cultural convention, not a claim that prehistoric people historically used the Attic calendar.
- Proposed month order: Hekatombaion, Metageitnion, Boedromion, Pyanepsion, Maimakterion, Poseideon, Gamelion, Anthesterion, Elaphebolion, Mounichion, Thargelion, Skirophorion. Historical reference months were lunar, normally 29 or 30 days, with intercalation to maintain seasonal alignment. A summer new year is the proposed reference. Exact spelling localization, intercalation algorithm and epoch/Year 1 remain undecided.
- Separate monotonic authoritative simulation time from cultural date representations. Store birth, death, construction, conversation and other event times in the underlying chronology. Calendar conversion must not change elapsed duration or age. Historical records may retain the calendar convention originally used by their authors.
- The Greek-inspired convention is the established cultural timekeeping reference, but individual knowledge of calendars and clocks is not universal. Other cultures may develop different names, epochs, cycles and conventions. Calendar invention must not rewrite the astronomical world or existing event timestamps.
- Proposed baseline day length discussed: 48 real minutes per simulated 24-hour day, two real minutes per simulated hour. This is not approved. At that scale a 365-day year takes 292 real hours without skips; long-term generational play requires a separate pacing decision. Do not silently shorten years or accelerate aging independently of world time.
- Daylight varies with season and latitude rather than a permanent equal day/night split. Model solar direction and lunar phase from authoritative world time. Exact orbital model, latitude mapping and climate fidelity remain open. Weather and cloud cover influence visibility, not the passage of time.
- Sleep, pause, offline progression and optional multi-month/year advancement remain unresolved. Any future acceleration must advance NPC life, resource consumption, ecology, relationships, births, deaths and history coherently rather than merely incrementing the player's age.
- Proposed calendar GUI displays cultural month, year, day, season and lunar phase. It must distinguish what the interface knows from what the character knows. Timekeeping technology may progress from environmental observation through calendars, sundials, water clocks, mechanical clocks and later electronic systems.
- Acceptance: save/load preserves exact elapsed time; birthdays and ages agree across calendar conversions; intercalation does not duplicate events; changing cultural calendars leaves chronology intact; seasonal daylight changes consistently; time acceleration cannot double-process a simulation interval.

### Emergent physical timekeeping

- Approved principle: an improvised timekeeper and a manufactured sundial rely on the same sun/shadow simulation. A stick, stones, a building or other ordinary objects can provide reference shadows. No mandatory sundial item, exclusive interaction tag or recipe gate for observing the sun.
- Objects cast shadows according to world solar direction and their actual geometry. Markers and reference surfaces remain persistent physical objects. An arrangement can be useful without being recognized as a named manufactured device.
- A manufactured timekeeper may provide a convenient interface or calibrated markings, but must not be the only way to observe elapsed time. Accuracy depends on geometry, location, seasonal conditions and observation. Clouds, darkness and obstructions may prevent useful observations.
- Proposed NPC knowledge representation records observed shadow position, reference object, approximate time or event association, confidence and source. An NPC may learn a local convention from another person without possessing exact global time.
- Proposed rendering/logic contract: use one solar direction source for visible shadows and simulation observations; allow distant regions to evaluate shadow relationships analytically without rendering every object. Do not infer physical shadow coverage solely from a decorative texture.
- Acceptance: an ordinary object and manufactured device respond consistently to the same solar movement; moving a marker changes its relationship to the shadow; darkness does not produce a false solar reading; observations survive save/load; an NPC can communicate an approximate time reference using learned knowledge.

### Death, succession and uninterrupted personal identity

- Approved succession: on death, the player may continue as their actual existing child. If no child exists, create a new player character in the same persistent world. Selection among multiple children, eligibility when children are very young or unavailable, and exact death-transition UI remain open.
- The successor is not a generated replacement or customizable copy. Preserve their existing identity, age, handedness, occupation, skills, memories, relationships, beliefs, possessions, home, cultural affiliations and current circumstances. A left-handed farmer remains that person when controlled by the player. The player can subsequently develop new skills through ordinary mechanics.
- Transfer control authority, not personal state. The previous character's knowledge, recipes, stats and possessions do not automatically transfer. Legitimate inheritance, teaching, ownership transfer and historical records are separate mechanisms. Existing objects and world contributions survive the previous character's death.
- Proposed succession transaction validates the existing family relationship and target identity, records death and control transition, stops NPC scheduling for the newly controlled person, binds input and UI to their actual state, and preserves all other world entities. Avoid duplicate actors or concurrent AI/player authority.
- The human player's recollection of a previous life is not equivalent to the successor's in-world knowledge. Recipe availability, personal records and contextual knowledge use the successor's own state. The game should not pretend to know the real player's psychological history.
- Acceptance: a child with different handedness, occupation and beliefs retains them; previous recipes do not appear unless learned; previous buildings persist; no-child creation does not reset world history; save/load across succession preserves the exact successor identity.

### Individual psychological architecture — design intent and boundaries

- Approved design principle: psychological fidelity rather than sensory fidelity. Adapt the conceptual architecture of R2's Reward and Addiction subsystems for independent NPC minds; do not assume direct code compatibility or claim that the R2 implementation has been audited in this pass.
- Every NPC has individual memories, emotional associations, motivations, beliefs, preferences, habits, relationships and psychological history. Shared NPC code defines capabilities and transition contracts; individual modules/state define who each person is. A shared offline model may assist interpretation and dialogue but must not merge identities or private context.
- Distinguish factual knowledge, subjective interpretation, temporary emotional state, persistent belief, behavioral intention and executed action. A belief may be sincerely held and objectively incorrect. The environment does not change its rules to validate a person's interpretation.
- Subjective experience is not a fixed revelation table. It can arise from dreams, contemplation, conversations, grief, discoveries, social gatherings and other meaningful events. Historical psychoactive substances and alcohol may be represented as contextual world elements; this is not a recreational-use simulator. Keep their implementation abstract and non-instructional, without preparation procedures, dosing mechanics, realistic intoxication experiences or player incentives for use.
- Consistent general psychological properties and individual variability are compatible: a shared event category can have consistent broad effects while each character's history and context influence the resulting interpretation. Avoid guaranteed therapeutic outcomes, automatic cures, universal emotional responses or a direct substance-to-skill reward mapping.
- NPC experiences may have no lasting significance, temporary mood changes, distress, new associations, changes in motivation or persistent beliefs. A character's outlook may change rapidly without implying that an underlying psychological condition has disappeared. Recovery and deterioration may occur over time and are not inevitable outcomes.
- Player representation differs from NPC internal simulation because the real player is not a simulated mind. Do not infer the player's real psychological condition. Initially use abstract character-state records; a future Dream System may represent symbolic internal experiences without reproducing intoxication. General insight and invention systems can arise from ordinary reflection, dreams and learning.
- Proposed state records: PsychologicalState, EmotionalAssociation, SubjectiveExperience, Interpretation, BeliefRevision, HabitState, RewardHistory, DependencyState and BehavioralIntention. Each belongs to a person ID. Experience records reference relevant memories and events, with provenance, uncertainty and timestamps. Distinguish authoritative world facts from character-reported interpretations.
- Proposed processing flow: observe or receive event; retrieve relevant personal context; form subjective interpretation; record temporary emotional response; evaluate possible belief/motivation changes; propose behavior; validate against physical and social world state; execute ordinary actions; record consequences. An AI-generated statement alone must not mutate physical world facts.
- Example: two siblings experience the same distressing event and later follow different personal trajectories. One reconnects with the community while the other struggles with isolation and problematic drinking. Their household and relationships change independently of player involvement. Do not encode a guaranteed treatment outcome or a scripted quest.
- Example: two people remember the same tiger encounter differently. One remains fearful; another connects the encounter with memories of a relative's domestic cat and revises their beliefs. The tiger remains dangerous regardless of the interpretation. A third person may have no lasting insight. This tests individual memory associations and the separation of belief from world fact.
- Acceptance: identical external events can yield distinct persistent interpretations; different memories affect responses; temporary emotions can resolve without permanent belief changes; incorrect beliefs do not alter animal behavior; a character can revise a belief after later evidence; save/load preserves personal history; no automatic factual knowledge or therapeutic outcome is granted by a substance event.

### Reward, habits, dependence and ordinary motivation

- Reward is a general motivational subsystem, not a substance-specific feature. Building, farming, friendship, family activities, discovery, artistic expression and community participation may all influence preferences and future decisions.
- Separate enjoyment, learned preference, habit, compulsion and dependence. Frequent participation in a valued activity is not sufficient evidence of addiction. Model negative consequences and difficulty disengaging in broad terms where relevant, with individual variability and recovery possible.
- Alcohol and other historical substances may affect abstract NPC psychological and physical state, including impaired judgment, mood, sleep and dependence risk. Do not expose actionable consumption guidance or optimize rewarding effects. Avoid glamorization and guaranteed benefits.
- Proposed decision architecture combines needs, goals, capability, available opportunities, memory, social obligations, reward history and psychological conditions. No single reward value should override every other motivation. An NPC can prefer a task yet choose another because of family obligations or environmental constraints.
- Record consequences as new experiences. Longitudinal patterns may change relationships, attendance at community activities and household routines. NPCs may notice, express concern, offer support or revise their opinions based on observations and conversations rather than omniscient access to private state.
- Acceptance: ordinary constructive activities can become preferred routines; reward and dependence remain distinct; a character can change habits; another NPC's private psychological state is not automatically known; persistent behavior affects social history through actual actions.

### Dreams, reflection and internally generated ideas

- Future Dream System is a shared conceptual architecture for internally generated subjective experiences, not a realistic sensory reproduction of drug effects. Dreams may draw from memories, concerns, relationships, observations and existing knowledge. The first build does not require rendered dream sequences.
- A character can imagine a new craft concept without having manufactured it before. Proposed general Insight System creates a candidate idea with provenance and confidence. A plausible idea may become a Recipe Book concept through normal knowledge validation; actual manufacture still requires materials, preparation, arrangement and physical execution in the Crafting Book GUI.
- Do not confuse imagining a result with mastering a physical skill. A dream may inspire practice of the non-dominant hand; acquired proficiency develops through the skill system. Natural handedness remains a separate trait.
- An idea can be incomplete, impractical or mistaken. NPCs may discuss it, test it, revise it or abandon it. Successful discoveries can spread through teaching; unsupported beliefs may spread culturally without becoming validated crafting knowledge.
- Acceptance: a novel idea does not spawn a finished object; invalid concepts cannot bypass material constraints; dream records remain distinct from observed events; a character can explain a personal interpretation without the engine declaring it factual.

### Conversation-driven culture formation and collective action

- Approved: NPCs can converse with one another through the same general communication capabilities available when speaking to the player. Culture emerges from conversations, shared practices, experiences and collective decisions rather than exclusively from predefined cultural templates.
- Initial cultures and lifestyles may be seeded for the first build, but subsequent cultural development must be endogenous. No designated protagonist, global culture-selection authority or mandatory storyline.
- A culture is a persistent world entity with identity, known origins, traditions, membership relationships, historical changes and variants. It is not a copied personality prompt. Individual beliefs remain separate from group conventions.
- Proposed records: CultureIdentity, Tradition, TraditionVariant, Membership, CulturalAffiliation, TransmissionEvent, AdoptionEvent, RejectionEvent, CollectiveDecision and HistoricalAccount. A tradition may have uncertain or disputed origin. Preserve actual event provenance separately from what later characters believe about it.
- Transmission occurs through actual communication, observation, teaching, imitation, shared gatherings and intergenerational learning. Recipients may misunderstand, forget, reject, modify or combine ideas. Do not instantly synchronize every member's beliefs.
- Adoption requires individual decisions or observed practice. A proposed tradition is not automatically an established custom. Repeated participation, teaching and social recognition may strengthen continuity. Exact adoption thresholds and group recognition rules remain open.
- Example: an NPC observes recurring lunar phases, discusses them with neighbors, and proposes naming cycles. Others adopt the convention, begin a recurring gathering and teach it to children. A departing group later changes the gathering's meaning. Both variants retain historical relationships without requiring participants to know their common origin.
- Example: a desert resident dislikes aspects of settled life, discovers through conversations that others agree, and proposes leaving. Participants individually decide whether to join, gather actual belongings, travel and establish temporary camps. Their migration practices may develop into a distinct nomadic culture. The original settlement and departing group may preserve different accounts of the event.
- A conversation about leaving is not equivalent to successful migration. Collective plans require willing participants, feasible movement, resources and actual execution. Individuals may change their minds, remain behind, return or establish a permanent settlement later.
- Group classifications remain overlapping: tribe, culture, city population, nomadic lifestyle, settlement membership and other affiliations are independent. A nomadic community can be culturally distinct, maintain civic relationships and later become settled. Ancestry does not dictate culture or ability.
- Acceptance: NPC-only conversations can originate a tradition; dissent remains possible; adoption spreads only through supported interactions; a group can depart without player involvement; failed migration plans do not teleport people; cultural variants persist across saves and generations.

### Reputation, knowledge referral and emergent social roles

- Approved: people may become recognized teachers, wise individuals, shamans, elders, builders or community leaders through demonstrated knowledge, behavior, relationships and cultural recognition, rather than mandatory class selection.
- Reputation is decentralized. Each person has their own knowledge of another individual's capabilities, reliability, beliefs and past conduct. A distant person who has never heard of the player should not automatically know their skills.
- Preserve direct observation versus hearsay, source identity, confidence, recency and possible error. A recommendation is a social claim, not proof that the recommended person actually possesses the relevant knowledge.
- Reference scenario: Carlothme-Bheomion remembers that the player understands navigation. Another NPC asks him for help distinguishing north from west. He recommends the player. The NPC locates the player through known information, approaches while the player is building a house, and asks the question in ordinary dialogue.
- Proposed referral chain: identify personal knowledge gap; ask known contact; receive recommendation; record source and subject; determine plausible location; travel; initiate conversation when appropriate; evaluate answer; update personal knowledge and reputation. Failure cases include outdated location, refusal, mistaken recommendation and inability to reach the person.
- Roles may be contested, culturally specific, temporary or shared. A person recognized as wise in one settlement may be unknown elsewhere. NPCs can occupy these roles independently of the player. Recognition does not confer magical omniscience or automatically unlock every skill.
- Community gatherings and teachings can generate shared cultural events with distinct participant interpretations. Scheduling, invitations, attendance, disagreement and later retelling use ordinary social systems. Keep spiritual content culturally contextual and non-instructional where historical substances are involved.
- Acceptance: an NPC can seek another NPC for advice; a referral preserves its source; a false recommendation can be corrected; the player can decline a request; recognized roles arise without a scripted quest; reputation changes propagate through actual communication rather than global instant updates.

### Cultural pluralism, residence and player participation

- Approved: cultural membership, personal beliefs and geographical residence are independent. The player can adopt NPC culture, establish their own, live among another culture while maintaining distinct practices, belong to overlapping cultures or live independently. NPCs possess the same agency.
- A culture can influence a resident without requiring formal membership. A resident can influence a culture through everyday behavior, architecture, language, trade, teaching and relationships. Influence is mediated by exposure and adoption, not a special protagonist multiplier.
- Example: a person builds a wooden house in an earthen-house settlement. Neighbors may observe, imitate, criticize or combine techniques. Over generations the settlement may develop a hybrid architectural tradition. The material construction and knowledge systems must support the actual change; a cultural label alone does not replace existing buildings.
- Children may learn multiple cultural traditions and develop identities distinct from their parents. Succession into an existing child preserves those affiliations and beliefs, even if the previous player character disagreed.
- Cultural records support origin, adoption, transmission, variation, decline and revival. A practice may survive after its original explanation is forgotten. Artifacts, writings and surviving communities may later support rediscovery. Historical truth and remembered cultural narratives can diverge.
- A single city may contain multiple cultures; one culture may span many settlements or mobile groups. Membership is not exclusive by default. Exact membership recognition, affiliation strength and social consequences remain design decisions.
- Acceptance: moving into a settlement does not automatically overwrite culture; NPCs may adopt a player's practice without adopting every belief; a child may develop a different identity; a tradition can survive its founder; two variants can retain a common historical origin unknown to their current practitioners.

### Cross-system persistence, simulation scheduling and verification

- Proposed event contracts include CharacterControlTransferred, KnowledgeShared, ReferralRecorded, SubjectiveExperienceRecorded, BeliefRevised, HabitChanged, TraditionProposed, TraditionAdopted, TraditionVaried, GroupDeparturePlanned, GroupDepartureExecuted and CulturalAffiliationChanged. These are suggested names, not implementation commitments.
- Events must reference stable person, object, group and location IDs where applicable, authoritative timestamp, source and causal relationships. Preserve private versus shared knowledge. A world history record is not automatically accessible to every character.
- Use the shared offline AI architecture for interpretation and dialogue with isolated individual context. Validate proposed actions against authoritative world state. Prevent invented physical objects, impossible travel, duplicate resource transfers and cross-character memory contamination. Natural-language claims can be mistaken without corrupting world state.
- Nearby and distant simulation must preserve causal ordering. Distant characters may process abstract conversations and decisions, but their resulting movements, possessions and relationships must reconcile with the same authoritative world. Avoid rerolling committed subjective experiences or cultural decisions on reload.
- First-build scope remains nine individual NPCs and a functioning foundation. Psychological, cultural and chronological data contracts should support later expansion; full historical substance content, rendered dreams, elaborate calendars, large-scale cultural evolution and advanced time skipping are not automatically first-build requirements. Exact feature allocation needs explicit milestone decisions.
- Integrated fixture A: two NPCs exchange navigation knowledge; a third receives a referral and travels to a known teacher; save/reload preserves the chain and individual knowledge boundaries.
- Integrated fixture B: a group discusses dissatisfaction, makes a collective decision, physically departs with conserved resources, establishes a camp and develops a tradition. Verify independent dissent, overlapping classifications and historical accounts.
- Integrated fixture C: characters with different memories interpret a shared ordinary event differently; one revises a belief, another does not; later conversation spreads a modified interpretation without changing objective facts.
- Integrated fixture D: original player teaches a child one skill, leaves another untaught, dies and transfers control to the existing child. Verify actual identity, handedness, occupation, recipe knowledge, cultural affiliations and world continuity.
- Integrated fixture E: change calendar representation, observe solar shadows, advance time, save and reload. Verify event ordering, age, season, consistent sunlight and no duplicated scheduler intervals.
- Integrated fixture F: exercise pickup limits, equipment storage, hand swapping, throwing, assembly and HUD/map transitions. Verify authoritative mass, item identity, responsive layout and actual physics behavior.
- Maintain explicit open decisions: engine selection, exact stat scales, carrying formulas, hand-swap key, supported HUD resolutions, day length, calendar epoch and intercalation, sleep/time-skip policy, multiple-child succession policy, language evolution mechanics, detailed psychological model, AI scheduling budgets and release allocation.
- This pass is documentation only. No gameplay source changes, runtime tests, historical source verification or R2 code inspection are claimed.

## Seventh technical specification pass — communication, cultural continuity and social execution

This pass expands approved emergent-culture and individual-NPC principles into proposed operational contracts. It does not finalize a language generator, a numerical social model, a political system or additional first-build features. The nine-person initial population and separate expansion plan remain unchanged. Earlier approved controls, HUD, physical construction and succession rules remain authoritative.

### Communication as an embodied world activity

- Conversation is an activity performed by existing people at particular times and locations, not an unrestricted interface to the world database. NPC-to-NPC and player-to-NPC conversations use the same semantic contracts even when their presentation differs.
- A participant must have an available communication channel. Ordinary speech requires plausible proximity, audibility and attention. Gesture requires visibility. Later written correspondence and communications technology may extend reach, but do not retroactively give prehistoric characters remote messaging.
- Proposed conversation lifecycle: initiation, attention or refusal, exchange, clarification, interruption, conclusion and optional follow-up. Participants can leave, be interrupted by physical needs or resume a previous topic later. No participant is compelled to answer merely because another person initiated dialogue.
- A conversation session references participants, location, start and end time, channel, turns, addressed recipients and observed outcomes. Preserve speaker attribution. A bystander hearing a conversation is not necessarily an addressed participant and may hear only a fragment.
- Distinguish a spoken request from an accepted commitment, and a commitment from completed action. An NPC promising to visit a neighbor does not become present at the neighbor's house until travel succeeds.
- Allow the player to use ordinary natural-language dialogue rather than selecting exclusively from predetermined quest responses. The exact input interface, speech recognition and optional voice output are open. Text input is a reasonable first implementation.
- Natural-language output is not authoritative execution. An utterance describing an object, claiming ownership or offering a gift must resolve through the existing entity and transaction systems before changing physical state.
- Proposed conversation scheduler allows NPCs to choose conversation topics based on needs, relationships, current observations, unfinished plans and curiosity. Avoid making all conversations revolve around the player.
- Acceptance: two NPCs initiate a conversation without player involvement; a distant character cannot hear ordinary speech; interruption preserves already communicated information; a promise does not teleport a person or transfer property; an NPC can decline to answer.

### Language identity, vocabulary and comprehension

- Language is acquired social knowledge. Ancestry, birthplace, physical appearance and lifestyle do not automatically determine what a person can understand. A child learns from actual exposure to speakers and other available channels.
- Proposed language representation separates a language identity from its evolving variants, vocabulary, conventional meanings, grammar conventions and speech communities. The initial release may use translated natural-language dialogue with lightweight comprehension records rather than generating a complete linguistic system.
- A vocabulary entry may refer to a physical entity, object category, action, location, person, abstract concept or cultural convention. Different words may refer to the same concept; the same word may have different meanings in different communities.
- Keep a distinction between the engine's canonical entity or concept ID and the name used by an individual. A newly named river remains the same river. Renaming it does not duplicate terrain or invalidate existing physical references.
- Proposed personal language record tracks languages encountered, familiarity, recognized vocabulary, comprehension uncertainty and sources of learning. Exact numerical scales are not approved. Familiarity can differ between speaking, understanding, reading and writing.
- Translation into the player's selected UI language is a presentation convention. Do not treat translated English as evidence that the inhabitants historically speak English. A character's comprehension limits should remain visible where meaningful.
- An unfamiliar word can be learned through context, demonstration, pointing, repetition or explicit explanation. A listener may initially associate it with the wrong object and later revise that association.
- The first build need not expose invented words for every common object. It must preserve a path toward named language communities, individual learning and future divergence without requiring a destructive save migration.
- Acceptance: two people can use different names for one object; a person can learn a new word without changing ancestry; a misunderstood word can be corrected; language familiarity survives succession and save/load.

### Naming, dialects and linguistic divergence

- Individuals and communities may name places, people, objects, techniques, events and traditions. Names can emerge through conversation and repeated use rather than requiring a player-controlled naming menu.
- Proposed NameRecord stores referent ID, name form, language or convention, originator if known, first observed use, community scope, aliases and historical validity. An unknown origin must remain unknown rather than being invented to fill a field.
- Multiple names for the same settlement or geographical feature may coexist. Residents, travelers and descendants may use different names. Map labels should follow the cartographer's knowledge or chosen convention, not automatically display every globally known alias.
- Names can change after migration, political change, reinterpretation or ordinary linguistic evolution. Preserve previous names in historical records and artifacts. Do not rewrite an ancient inscription when a modern name changes.
- Linguistic divergence is proposed as a gradual consequence of separated speech communities, repeated local innovations and limited contact. It should not occur simply because a group receives a new culture ID.
- A group that leaves a settlement may retain much of its original vocabulary while developing new expressions for its environment and practices. Continued trade and family contact may maintain mutual intelligibility.
- Language and culture remain independent relationships: a culture may use multiple languages, and different cultures may share one language. Neither is an exclusive ancestry classification.
- Avoid requiring the AI model to invent a complete grammar every time a new dialect appears. A structured convention registry and selected lexical changes can support consistent early behavior, with deeper linguistic simulation added later.
- Acceptance: renamed places retain stable identity; old and new map labels resolve to the same location; separated communities can develop different vocabulary; continued contact can transmit new terms; language change does not automatically create a new species or culture.

### Misunderstanding, clarification and testimony

- Communication is not a lossless database synchronization mechanism. A listener may receive incomplete information, misunderstand a metaphor, forget a detail or interpret a statement through existing beliefs.
- Preserve what was actually said separately from what a recipient understood. Proposed records distinguish utterance, perceived content, interpreted claim, confidence, source and later correction.
- A claim may concern an objective fact, personal belief, intention, prediction, rumor or fictional story. The system must not automatically promote every claim to verified world knowledge.
- Example: a traveler says a settlement is beyond a river. A listener incorrectly assumes a different river. The listener's map knowledge may be wrong without moving the settlement itself. A later clarification or journey can correct the misunderstanding.
- A person may ask follow-up questions, request a demonstration, consult another source or decline to believe a claim. Existing trust influences reception but does not guarantee truth.
- Contradictory testimony can coexist. A historical event may have one authoritative occurrence record and several incompatible accounts. Characters can only access accounts they have encountered.
- Do not use random corruption as the sole explanation for misunderstanding. Proposed interpretation factors include familiarity, attention, language competence, context, prior assumptions and ambiguity. Exact weighting remains open.
- Acceptance: a rumor can spread without becoming a world fact; correction updates recipients rather than all people globally; contradictory accounts remain distinguishable; an NPC can admit uncertainty; dialogue never grants unauthorized access to private memories.

### Teaching, demonstration and practical learning

- Knowledge transfer must preserve the distinction between hearing that something exists, understanding a concept, learning a procedure and developing practical proficiency.
- A knowledgeable teacher may explain, demonstrate, answer questions or supervise practice. A learner must have an opportunity to observe or understand the relevant information. Physical execution remains governed by materials, capability and existing crafting rules.
- The Internal Crafting Tree remains the authority for conceptual prerequisites. The Recipe Book GUI displays learned instructions; the Crafting Book GUI is the physical assembly workspace. Teaching does not merge these interfaces or create a finished item.
- Proposed learning record references learner, subject, source, exposure type, relevant prerequisites, current understanding and evidence of practice. Do not copy the teacher's entire skill or memory state.
- A demonstration can reveal visible steps without conveying every hidden reason behind them. An explanation may provide conceptual understanding without practical competence. Repeated practice can improve execution independently of factual recall.
- NPCs can teach one another without the player. Children can learn from parents, peers and unrelated community members. A learner may eventually become more proficient than the original teacher.
- Teaching may require time and attention. A person occupied with an urgent activity may postpone instruction. A teacher can make mistakes or offer an incomplete explanation.
- Proposed knowledge provenance supports independent rediscovery. Two people can learn the same technique separately without requiring a shared teacher or an invented historical connection.
- Acceptance: teaching affects actual recipients only; a learner does not inherit the teacher's entire recipe collection; practice remains necessary where appropriate; a child can learn a skill from a neighbor; independent discoveries retain distinct origins.

### Oral history, stories and collective memory

- Oral history emerges from individuals recounting events they witnessed or learned about. It is not a globally synchronized narration of the world event log.
- Proposed HistoricalAccount references narrator, subject, claimed participants, approximate time, source chain, narrative form and uncertainty. Preserve original testimony where available, with subsequent retellings linked rather than destructively replacing it.
- Distinguish eyewitness memory, secondhand account, interpretation, legend and deliberate fiction. Characters may disagree about these categories. The engine retains the distinction between an actual recorded event and a claim about it.
- Stories may be shortened, embellished, translated or combined with other stories. A recurring story can acquire cultural importance even when its historical accuracy is uncertain.
- Example: a group remembers leaving a desert settlement as an act of independence, while residents remember it as abandonment. Descendants inherit different narratives without the engine declaring either interpretation universally accepted.
- A tradition may survive while its founding explanation disappears. A later scholar may reconstruct part of its history through surviving testimony, artifacts or records. Rediscovery does not automatically reveal inaccessible authoritative facts.
- Avoid preserving every conversation forever in full if performance becomes prohibitive. Proposed archival tiers retain significant events, source links and relevant summaries while allowing ordinary conversational detail to decay. Any compression must preserve consequential commitments and cultural provenance.
- Acceptance: accounts survive the death of a narrator when transmitted; contradictory narratives coexist; a forgotten origin remains forgotten to current characters; rediscovery requires actual evidence; archive compression preserves significant causal links.

### Writing, literacy and durable information

- Writing is a future technological and cultural capability, not assumed universal at world initialization. The first build may use oral communication while reserving durable record interfaces.
- A written record is a physical or otherwise persistent information-bearing object associated with a material instance, inscription or document. Its content, author if known, language, creation time and condition remain distinct from the carrier's physical properties.
- Proposed progression allows marks, conventional symbols, accounting records and more elaborate writing systems to develop through cultural adoption. Exact invention prerequisites and historical timing remain open.
- Literacy is individual learned capability. A person may speak a language without reading its script. Translation requires knowledge or assistance; encountering an inscription does not automatically unlock its content.
- Documents can be copied, damaged, lost, traded, inherited or rediscovered. A copy retains its own physical identity and provenance. Editing a copy must not alter the original.
- Written instructions can support learning but remain subject to comprehension and practical requirements. A historical document can describe a lost technique without instantly granting mastery.
- A map, calendar, journal and inscription may share durable-information contracts while maintaining different interfaces and physical behavior. Later electronic records can extend these contracts without making earlier artifacts disappear.
- Acceptance: a record outlives its author; an illiterate character cannot automatically read it; a copy and original remain distinct; a damaged record may be incomplete; historical names remain as originally recorded.

### Cultural tradition lifecycle and lineage

- A proposed practice, an adopted personal practice and an established community tradition are separate states. A single utterance does not automatically establish a culture-wide custom.
- Proposed TraditionRecord includes identity, description, associated practices, origin evidence, current variants, participating people, communities, recurrence conditions and historical changes. Recurrence may depend on season, lunar phase, event or social convention.
- Adoption is an individual process. A person may participate socially without accepting the underlying belief, accept a belief without attending every gathering, or reject a practice while remaining affiliated with the culture.
- Cultural membership is not a package of mandatory beliefs. Maintain per-person affiliations, practices and interpretations separately. Group-level descriptions summarize observed patterns rather than overwriting individuals.
- A variant may arise from deliberate reform, misunderstanding, local adaptation, translation, disagreement or migration. Link variants to known predecessors when evidence exists. Multiple predecessors are possible when traditions combine.
- A tradition may become inactive, survive among a small minority or be revived. Do not delete its historical identity merely because current participation falls to zero.
- Proposed lifecycle events include proposal, first practice, adoption, rejection, modification, transmission, lapse and revival. Exact thresholds for describing a practice as established remain undecided.
- Acceptance: one person can propose a custom without universal adoption; a participant can disagree with its explanation; a variant preserves its lineage; inactive traditions remain historically discoverable; multiple cultures can share a practice.

### Collective decisions, coordination and dissent

- Collective action emerges from individual communication and decisions. A group is not a single AI actor that can silently override every member's intentions.
- Proposed plan record includes proposer, objective, invited participants, responses, agreed timing, known dependencies, required resources and current execution status. Participants may accept, decline, defer, withdraw or propose changes.
- Agreement does not guarantee feasibility. A planned journey may fail because of unavailable resources, weather, conflicting obligations or inability to reach the destination. Actual execution remains governed by world state.
- Different cultures may develop different decision-making conventions, including informal consensus, recognized leaders or later formal institutions. These are proposed extensibility points, not approved first-build government mechanics.
- A leader's instruction is a social event. It does not directly control another person's body or inventory. An NPC may follow, question or refuse according to relationships, beliefs and circumstances.
- Group departure example: residents discuss dissatisfaction, agree on a possible move, gather their own belongings, coordinate a meeting, depart and establish a camp. Some remain behind or change their minds. Preserve individual movement and property ownership.
- Collective plans may be revised after new information. An interrupted gathering or failed journey remains part of history rather than being erased because its objective was not achieved.
- Acceptance: dissenting members remain independent; an agreed plan does not teleport participants; a failed plan can be reconsidered; resources are conserved; a group can form without player participation.

### Social reputation, referrals and practical institutions

- Reputation consists of attributed knowledge and opinions, not a single globally available score. A person's competence, reliability and beliefs may be perceived differently by different contacts.
- Proposed ReputationClaim includes subject, observer or source, domain, evidence, confidence, timestamp and current interpretation. A referral may be based on direct experience or hearsay.
- An NPC with a knowledge gap can identify possible contacts, ask for advice, receive a referral and travel to a plausible location. Preserve the Carlothme-Bheomion navigation scenario as a regression fixture.
- A referred person may be absent, unwilling, mistaken or no longer capable of providing the expected help. The seeker may ask another contact or revise their opinion.
- Repeated community reliance can produce informal social roles such as teacher, respected builder, elder or spiritual leader. Recognition may be local, contested or shared. No role grants automatic omniscience.
- A durable institution may eventually emerge when recurring responsibilities, recognized procedures and collective resources persist beyond a single individual. This is a proposed future extension for schools, councils, markets and similar organizations, not a requirement to implement them in the first build.
- Separate a role from the person occupying it. A teacher's death does not necessarily erase a community's teaching tradition. Successors must be recognized through the relevant cultural process rather than automatically inheriting every skill.
- Acceptance: a referral can be traced to its source; an inaccurate reputation can be corrected; roles can emerge among NPCs; a community practice can survive its founder; no distant stranger receives global knowledge of the player's abilities.

### Residence, migration and overlapping identities

- Preserve independent relationships for residence, citizenship or settlement affiliation, household, culture, tribe, language community, occupation and mobile or settled lifestyle. None is a universal exclusive classification.
- Moving to another settlement changes physical residence only when the person actually moves and establishes the relevant living arrangement. Cultural affiliation may remain unchanged or evolve through later interactions.
- A person can live among a different culture, maintain their own customs, participate selectively in local traditions and introduce new practices through ordinary life.
- Cultural influence is mediated by exposure, observation, relationships, teaching and adoption. The player has no special global influence multiplier. A single NPC can introduce an innovation with the same potential historical significance.
- Material practices require physical implementation. A settlement adopting a new architectural style must construct or modify actual buildings. A cultural state update cannot replace the physical world.
- Children may grow up with multiple influences and develop affiliations different from either parent. On succession, retain their actual affiliations and personal interpretations.
- Proposed migration history records departure, arrival, temporary camps, residence changes and known motivations. Distinguish observed movement from a character's explanation of why it occurred.
- Acceptance: a migrant retains personal identity; residence does not overwrite beliefs; multiple cultures coexist in one settlement; a mobile group can settle later; a child's cultural identity survives player control transfer.

### Social simulation scheduling and bounded computation

- The offline NPC model may assist conversation and interpretation, but persistent simulation cannot depend on every person generating unrestricted dialogue every frame. Separate event scheduling, deterministic state transitions and bounded inference work.
- Proposed scheduler selects meaningful opportunities based on proximity, active commitments, needs, social relationships and recent events. A distant conversation may be represented by a structured exchange and retained significant claims rather than fully rendered speech.
- Nearby and distant representations must produce compatible authoritative outcomes. An abstract conversation cannot transfer an item without the same ownership transaction or create an unsupported travel result.
- Maintain individual context isolation. Retrieve relevant memories for the actual speaker and listener rather than combining all community memories into a shared prompt. Shared culture provides known conventions only where the individual has learned them.
- Persist committed outcomes so a reload does not reroll a conversation, belief revision or cultural adoption. Uncommitted inference may be retried without duplicating events.
- Proposed inference result schema separates utterance, perceived claim, proposed intention, requested action and confidence. Validate references and permissions against the world state. Model output is never an unrestricted mutation command.
- If inference is delayed, retain pending activity and allow unrelated simulation to continue according to the documented clock policy. Do not silently invent completed conversations or overwrite individual memory with generic responses.
- Diagnostics should identify conversation ID, participants, scheduling state, memory retrieval provenance, committed outcomes and unresolved actions without exposing private character knowledge through normal gameplay.
- Acceptance: multiple NPC conversations preserve speaker identity; distant simulation conserves resources; reload does not duplicate adoption; pending inference does not fabricate completed actions; player interaction and NPC-only interaction use compatible contracts.

### Proposed integrated regression and traceability register

- COM-01: player asks an NPC about an unknown location; NPC expresses uncertainty or refers to a known contact rather than accessing global map knowledge.
- COM-02: two NPCs independently initiate and conclude a conversation; only participants and plausible observers receive information.
- COM-03: a conversation is interrupted by movement or an urgent need; already communicated claims persist and unfulfilled commitments remain pending.
- LNG-01: two communities use different names for one river; maps and physical navigation resolve to the same entity.
- LNG-02: a learner misunderstands a word, later receives clarification and revises only their own understanding.
- EDU-01: an NPC teaches a recipe concept; the learner gains appropriate knowledge but no manufactured object or automatic mastery.
- HIS-01: two accounts of a migration disagree; both persist with provenance while the authoritative movement history remains unchanged.
- HIS-02: a written record survives its author, is copied and later read by a knowledgeable character; the original remains unchanged.
- CUL-01: a proposed custom is adopted by some participants and rejected by others; culture does not overwrite individual beliefs.
- CUL-02: a separated community develops a variant of a tradition; both variants retain lineage and distinct current practices.
- CUL-03: a tradition lapses and is later rediscovered through a surviving record; current participants do not gain unsupported historical facts.
- GRP-01: a collective migration plan includes acceptance, refusal and withdrawal; only actual travelers change location and resources remain conserved.
- REP-01: Carlothme-Bheomion recommends a navigation teacher; seeker travels, asks a question and records the outcome with source attribution.
- REP-02: a mistaken referral fails and is corrected through subsequent communication rather than global reputation replacement.
- IDN-01: a child raised among multiple cultures develops a distinct identity; succession preserves their actual language, beliefs, skills and affiliations.
- SIM-01: save and reload during a pending conversation; no duplicate turns, claims, transfers or adoption events.
- SIM-02: compare active-region and distant-region execution of a controlled social scenario; authoritative outcomes satisfy the same invariants.
- These identifiers are proposed traceability labels, not existing executable tests. Record implementation file, fixture, observed result and regression status when code exists.
- Open decisions: depth of linguistic simulation, first-build dialogue interface, language seed conventions, comprehension representation, writing milestones, tradition recognition criteria, collective decision rules, archive retention, inference scheduling and UI presentation of uncertain knowledge.
- This additive pass changes documentation only. No gameplay code, R2 implementation, runtime test or external historical verification is claimed.

## Eighth technical specification pass — material economy, property and institutional evolution

This additive pass elaborates the previously documented economy, ownership and exchange requirements. All new numerical models, transaction schemas, institutional forms and milestone allocations are proposals unless already approved elsewhere. The nine-person first build and separate 54-person expansion proposal are unchanged. The economy must serve the persistent world simulation rather than replace it with abstract money generation.

### Economic foundations and material conservation

- The earliest economy is the interaction of embodied people with finite resources, time, skills, needs, relationships and physical objects. Currency, shops, wages, formal property law and banks are not prerequisites for economic activity.
- A person may gather food for personal use, manufacture a container, share resources with a household, exchange surplus with a neighbor or teach a technique without any monetary transaction. Each action has physical and social consequences.
- Production must reference actual inputs, work, available capability and environmental conditions. Outputs enter the world as identifiable instances or accounted quantities. Do not create goods merely because an NPC is labeled a farmer, merchant or builder.
- Separate renewable resource growth from extraction, manufacture, consumption, decay and destruction. Resource replenishment belongs to ecological or production processes, not arbitrary shop restocking.
- Preserve quantity and mass across ordinary transfers and transformations according to material-specific rules. Account for waste, evaporation, spoilage and other legitimate changes rather than treating conservation as exact mass equality for every process.
- Proposed resource flow records identify source, destination, quantity, unit, material definition, relevant instance IDs, transformation or transfer reason and timestamp. These records support diagnostics and historical reconstruction without requiring every routine movement to become a public historical event.
- Time and effort are real constraints. A person engaged in one activity cannot simultaneously perform incompatible work elsewhere. Distant simulation must account for the same finite labor and resources as active-region simulation.
- Acceptance: an NPC cannot sell an unproduced object; gathering depletes the relevant source; legitimate regrowth restores resources through ecology; manufacture consumes actual inputs; active and distant production satisfy the same conservation rules.

### Property, possession, access and cultural conventions

- Preserve the existing distinction between physical location, possession, ownership claim and permission. An object can belong to one person, be held by another and be stored in a third person's building.
- Ownership is a social and historical relationship, not an immutable physical attribute. Communities may recognize individual, household, communal or institutional claims. Exact rules may differ by culture and evolve over time.
- Proposed property record references asset or defined resource area, claimant, claim basis, recognized scope, applicable convention, creation time and competing claims. A claim is not automatically valid in every society.
- Physical possession alone does not prove recognized ownership. Conversely, an owner does not gain remote physical access to every object they own. Permission to use an object does not necessarily authorize sale or destruction.
- A person may lend a basket, permit someone to use a shelter, share a storage area or transfer an object permanently. These are different relationships with different expected outcomes.
- Communal resources need not be ownerless. A shared food store may have access conventions, designated caretakers and expectations about contributions. The first build may implement simpler explicit sharing while preserving extensibility.
- Land claims are distinct from terrain geometry. A person marking an area does not create an invisible indestructible barrier or automatically gain universal recognition. Boundaries, access paths and competing conventions require separate records.
- Housing qualification remains based on physical shelter, door and sleep rules. A home association is not automatically a legal title, and a title does not guarantee a structure remains habitable.
- Disputes arise when claims or expectations conflict. NPCs may discuss, negotiate or seek recognized community assistance. Do not resolve every dispute by granting the player ownership or by deleting the disputed object.
- Acceptance: a borrowed item retains its owner and current holder; a gift changes ownership only after a valid transfer; communal access follows the applicable convention; a disputed claim does not duplicate land or objects; housing and ownership remain independent.

### Barter, gifts and exchange transactions

- Direct exchange is one possible early economic practice, not a claim that every historical society passed through a universal barter stage. Gifts, reciprocal assistance, household sharing and communal distribution may coexist.
- A barter proposal identifies actual participants, offered goods or services, requested consideration, quantities, conditions and current status. An offer is not a completed transaction.
- Proposed lifecycle: draft, communicate, counteroffer, accept, reserve where necessary, validate, commit or cancel. Participants can withdraw before commitment according to applicable conventions.
- Validate current availability, authority to transfer, participant consent, item condition, recipient carrying capacity and any required delivery location. A previously available object may have been consumed or moved before completion.
- Atomic exchanges commit all immediate transfers together or none. Deferred delivery and service agreements require explicit obligations rather than pretending both sides have already been fulfilled.
- Gifts require a transfer event even when no return is expected. A recipient may decline. Social expectations of reciprocity are separate from enforceable obligations.
- Negotiation may use ordinary dialogue. The NPC model can propose an exchange or explain a refusal, but the authoritative transaction service resolves actual quantities and ownership.
- A proposed exchange GUI may display offered and requested objects, condition, weight and acceptance state. It must reference real inventory, not create a separate merchant inventory that duplicates physical stock.
- Acceptance: rejected offers leave goods unchanged; simultaneous offers cannot transfer the same item twice; interrupted transactions preserve ownership; accepted barter conserves goods; a gift does not silently create a debt.

### Individual valuation and local scarcity

- Value should emerge from utility, need, availability, effort, condition, knowledge, alternatives and social context. No universal prehistoric price table is required.
- A hungry character may value food differently from someone with ample stored supplies. A skilled craftsperson may value raw material differently from someone unable to process it. These differences are individual and situational, not fixed cultural stereotypes.
- Local scarcity must derive from actual accessible resources and credible information. A character does not automatically know the inventory of a distant settlement or every market offer.
- Proposed valuation inputs include expected usefulness, replacement effort, current surplus, perishability, transport burden, personal preference, known alternatives and relationship context. Exact functions and weights remain open.
- Distinguish willingness to exchange from objective material properties. Two people can disagree on value without either violating the physical simulation.
- Price expectations may be learned from previous exchanges, testimony and observed market activity. Rumors can be inaccurate or stale. Preserve source and recency when relevant.
- Once currency exists, quoted prices and completed transaction prices remain distinct. A seller can ask an amount that no buyer accepts. Do not treat every listing as a completed sale.
- Acceptance: two settlements can value the same good differently; changing local supply can alter willingness to trade; stale information can lead to an unsuccessful journey; a refused price does not generate revenue.

### Occupations, specialization and work identity

- Occupations emerge from actual recurring activities, learned skills, social recognition and available opportunities. They are not mandatory exclusive classes that determine what actions a person may attempt.
- A character may gather food, build shelter and manufacture tools during the same period of life. Later specialization can arise when others provide resources in exchange for their work or when a household divides responsibilities.
- Distinguish skill, occupation, social role, current activity and employment relationship. A farmer may be an experienced builder, a respected elder and temporarily occupied with repairing a roof.
- Proposed occupation history records recurring work, relevant proficiency, recognition by others and changes over time. Exact classification thresholds remain open. Self-description may differ from community perception.
- Work requires actual time, materials, tools, access and physical capability. A job label cannot bypass crafting prerequisites or automatically produce a daily quota.
- Apprenticeship and teaching use existing knowledge-transfer mechanics. A learner may assist with suitable tasks before becoming proficient. A successor does not automatically inherit a parent's occupation or expertise.
- Seasonal work patterns may emerge from agriculture, weather and available resources. A person can change occupation without losing all previously learned skills.
- Acceptance: repeated work can establish a recognized occupation; a character can hold multiple roles; changing occupation does not erase skills; a child develops an independent work history; an NPC cannot complete incompatible tasks simultaneously.

### Household economy, sharing and storage

- Households are social and economic relationships distinct from buildings, families and cultures. People may share resources or responsibilities without identical ownership claims or beliefs.
- A household may maintain shared storage, distribute food, coordinate work and care for dependents. The actual resources remain in physical containers or accounted storage locations.
- Proposed household resource planning considers known supplies, expected needs, spoilage, seasonal availability, individual capabilities and commitments. Avoid granting omniscient knowledge of inaccessible containers.
- Contributions and withdrawals are actual transfers or consumption events. Shared ownership does not duplicate an item into every member's inventory.
- Storage capacity, weather exposure, material properties and food condition remain governed by existing physical systems. A household label does not make a cellar refrigerated or food indefinitely preserved.
- Household members may disagree about allocation, contribute unequally, leave or form new households. Such changes may influence relationships and future decisions without automatically destroying the shared home.
- Children and other dependents have needs and relationships appropriate to their simulated circumstances. Exact household care and age-dependent responsibility mechanics remain open.
- Acceptance: shared food is consumed only once; a household can experience shortages; moving out preserves legitimate personal possessions; shared storage survives succession; household membership does not automatically transfer every asset.

### Resource distribution, transport and trade routes

- Trade requires goods to reach recipients. A distant exchange cannot be fulfilled solely by updating two inventories unless an appropriate later delivery mechanism actually accounts for transport.
- Transport depends on carrying capability, containers, terrain, route knowledge, time and available transport technology. Preserve the approved physical inventory constraints.
- Proposed delivery record includes cargo, responsible carrier, origin, destination, route or destination knowledge, current location, status and associated obligation. Goods remain accounted for while in transit.
- Routes can emerge through repeated travel between communities. Physical paths and later roads should reflect actual world changes, not appear merely because a trade relationship exists.
- A traveler may discover new exchange opportunities, communicate them to others or return with outdated information. Trade relationships develop through actual contact and trust.
- Transport costs may influence local value through effort, time, spoilage and scarcity. Exact economic calculations are proposed, not approved numerical rules.
- Distant simulation may abstract route traversal but must respect plausible duration, resource consumption and actual arrival. Interrupted journeys preserve cargo and current location.
- Acceptance: cargo cannot be sold at origin and destination simultaneously; a failed delivery remains unresolved; perishable goods can deteriorate in transit; a trade route can emerge without player involvement.

### Markets, shops and commercial spaces

- A market can emerge when people repeatedly gather to exchange goods. A shop can emerge when a person or organization maintains stock and offers goods at a recognized location. Neither requires a predetermined vendor NPC.
- Market participation may be temporary, periodic or permanent. Scheduling can follow local cultural calendars, seasons or practical arrangements. Attendance depends on actual travel and availability.
- Shop inventory is real stock located in containers, displays or associated storage. A seller cannot offer unlimited goods without a documented supply mechanism.
- Proposed listing records identify seller, goods, quantity, requested consideration, availability, location and validity period. A listing is not ownership transfer.
- A seller may produce goods, acquire them from others or sell existing possessions. Restocking requires production, delivery or transfer; it must not silently generate resources.
- Commercial space remains physical. A market stall, shop or warehouse can be built from ordinary materials and later repurposed. Recognition as a commercial location does not change structural rules.
- Customers may compare known offers, negotiate, decline or return later. NPCs can shop and trade with each other using the same transaction system as the player.
- Acceptance: a shop runs out of stock; another NPC can purchase an item before the player arrives; a market can emerge from repeated gatherings; a destroyed storage area affects actual stock; sale records match physical transfers.

### Measurement, accounting and emergence of currency

- Standardized units and counting conventions may develop through repeated exchange, communication and institutional recognition. The engine may use canonical internal units while characters learn local measurement systems.
- A unit of account, medium of exchange and store of value are distinct functions. A community may use one convention for valuation without universally accepting a physical currency.
- Currency is a later possibility, not a mandatory replacement for gifts or barter. Different societies may adopt different media, accounting conventions or no currency at all.
- Proposed CurrencyDefinition identifies issuer or recognized convention, denominations, unit, acceptance scope, physical or ledger representation and historical validity. Exact initial currencies and introduction conditions remain open.
- Physical currency instances must have actual location and ownership. Ledger balances, where later supported, are separate from cash. A wallet balance cannot be counted again as physical coins.
- Issuance, transfer, withdrawal and retirement require explicit accounting events. Do not create purchasing power through an ordinary inventory display or dialogue statement.
- Exchange rates may emerge from actual accepted conversions and local recognition. Avoid assuming every currency has a globally available fixed rate. A community may refuse unfamiliar currency.
- Currency names, symbols and denominations can develop culturally. Historical records preserve the convention used at the time rather than retroactively converting all transactions.
- Acceptance: currency transfer conserves accounted balances; physical cash and ledger claims remain distinct; unsupported currency may be refused; older barter records remain valid after currency appears.

### Deferred exchange, obligations and employment

- A promise to deliver goods or perform work later is an obligation, not a completed transfer. Preserve the distinction between intention, agreement, performance and settlement.
- Proposed obligation record includes parties, promised consideration, conditions, due time or triggering event, status, evidence and applicable social convention. Informal expectations and formal contracts should remain distinguishable.
- Work agreements may specify a task, time period, compensation or reciprocal assistance. Actual completion must be evaluated against world activity and agreed conditions.
- A worker does not receive skill mastery merely by accepting employment. A construction agreement does not create a finished building until materials and work produce it.
- Compensation can be goods, shared access, services or later currency. Payment is a separate validated transfer.
- Parties may renegotiate, cancel or fail to fulfill an agreement. Consequences may include changed trust, further negotiation or culturally recognized dispute resolution. Exact legal systems remain future design work.
- Debt records must not create physical resources. A claim to future payment differs from money currently possessed. Avoid presenting financial obligations as automatically fulfilled.
- Acceptance: a promise survives save/load; partial work remains partial; compensation cannot be paid twice; a failed obligation changes relevant records without fabricating delivery; an NPC can refuse a proposed agreement.

### Inheritance, succession and continuity of assets

- Player succession into an existing child transfers control only. Property inheritance is a separate economic and cultural process.
- A deceased person's possessions remain actual world objects or recorded claims. They do not disappear, duplicate or automatically enter the successor's inventory.
- Proposed inheritance process identifies assets, existing ownership, outstanding obligations, household relationships, applicable customs and recognized beneficiaries. Exact inheritance rules and handling of contested claims remain open.
- A child may already own possessions and have a separate household. Preserve that state when the player assumes control.
- Shared assets, borrowed objects and communal property must not be treated as exclusively owned by the deceased. Determine the relevant claims before any transfer.
- Cultural conventions may differ regarding inheritance, stewardship and succession to social roles. A recognized role does not automatically transfer with physical property.
- Historical buildings and artifacts may outlive many owners. Preserve provenance and prior ownership where records exist; later characters may not know the complete history.
- Acceptance: succession does not duplicate possessions; borrowed property remains distinct; a new character without children enters the same persistent economy; inherited objects retain condition and identity; historical assets survive their creators.

### Later institutions, banking and financial expansion

- Future banking, accounting, taxation, businesses and stock markets are extensibility targets, not prehistoric first-build requirements. Shared NPC capabilities should be extended centrally while individual occupations, knowledge and behavior remain distinct.
- Institutions are persistent social organizations with recognized participants, procedures, assets, obligations and history. Their existence must not depend on a single NPC remaining alive.
- Proposed financial architecture distinguishes physical cash, ledger balances, claims, liabilities, ownership interests and actual productive assets. Each has separate identity and transaction semantics.
- A bank deposit is not additional money in the depositor's physical inventory. A loan creates an obligation and corresponding accounting records under the selected monetary model. Exact issuance and balance-sheet rules require separate design.
- A business can own stock, employ people and incur obligations. Its output must still derive from actual production or acquisition. Financial valuation does not replace the physical economy.
- Future ownership interests may represent claims on organizations rather than individual physical items. Market quotations, completed transactions and underlying assets remain distinct.
- Preserve historical compatibility: adding a bank or stock-market update to the shared NPC core must not grant every character financial knowledge, access or a bank account. Individuals learn and participate according to their circumstances.
- Acceptance for future milestones: ledger transfers reconcile; cash deposits are not double counted; institutional records survive leadership changes; a business cannot sell nonexistent physical inventory; older societies can continue using nonmonetary exchange.

### Economic information, culture and independent NPC decisions

- Economic decisions use personal knowledge, needs, beliefs, preferences, relationships, obligations and available opportunities. The reward system may influence preferred work or consumption without overriding every other motivation.
- A person may share goods for cultural reasons, refuse a profitable exchange because of trust concerns or choose work they find meaningful. Do not reduce every NPC to maximizing a universal monetary score.
- Cultural practices can influence ownership, gift exchange, market schedules, work recognition and inheritance. These conventions arise through the previously documented transmission and adoption systems.
- Economic changes can influence culture in return: a new trade relationship introduces vocabulary, techniques and customs; a shortage changes routines; migration alters available resources and occupations.
- Keep objective transactions separate from personal interpretations. One person may remember a gift as generosity while another regards it as an obligation. Both interpretations can affect future relationships without changing the actual transfer.
- NPCs may learn about opportunities through referrals, observation and conversation. An unknown market cannot automatically enter every character's planning context.
- The player participates through the same ownership, exchange, work and social systems. No exclusive ability to generate money, control prices or assign occupations merely because they are the player.
- Acceptance: cultural differences affect exchange without ancestry-based ability assumptions; NPCs can form trade relationships independently; conflicting interpretations persist; player and NPC transactions satisfy identical conservation rules.

### Economic scheduling, persistence and proposed regression register

- Proposed authoritative services: ResourceAccounting, OwnershipClaims, ExchangeTransactions, ProductionActivities, HouseholdStorage, DeliveryTracking, Obligations and later CurrencyLedger. Names and module boundaries are suggestions, not finalized code.
- Persist committed transaction IDs, quantities, participants, relevant instances, ownership changes, obligations and timestamps. Rebuild derived stock totals and price summaries from authoritative state where practical.
- Use idempotent transaction completion and explicit reservations where necessary. A retry after interruption must not duplicate payment or goods. Release abandoned reservations according to documented rules.
- Distant economic simulation may aggregate routine activity over bounded intervals, but must preserve actual inputs, outputs, elapsed work, storage limits and committed obligations. Do not process the same interval twice when a region becomes active.
- ECO-01: gather finite resources, manufacture an object and transfer it; reconcile material inputs, output and ownership.
- ECO-02: two people propose exchanges involving the same object; only one valid committed transfer succeeds.
- ECO-03: a household shares a food store; consumption and spoilage reduce the actual stock exactly once.
- ECO-04: two communities have different accessible supplies; their exchange preferences differ without a global fixed price.
- ECO-05: an NPC develops a recurring occupation through actual work and later changes activity without losing learned skills.
- ECO-06: a trader transports cargo between settlements; an interrupted journey preserves location and goods.
- ECO-07: NPCs establish a recurring market; actual sales reduce stock and new deliveries replenish it.
- ECO-08: a deferred work agreement survives reload; partial completion and compensation remain separately accounted.
- ECO-09: player succession preserves the child's existing property while the deceased person's assets follow separate inheritance rules.
- ECO-10: future currency introduction preserves earlier barter records and does not duplicate cash or ledger balances.
- ECO-11: active and distant execution of a controlled production/exchange scenario satisfy equivalent conservation and timing invariants.
- ECO-12: a cultural gift convention changes through migration and conversation; actual transfers remain distinguishable from perceived obligations.
- These are proposed test identifiers, not executed tests. First-build priority is finite resources, physical possession, simple sharing/exchange and ordinary NPC work; formal markets, currency and institutions require later milestone approval.
- Open decisions include land claim conventions, barter interface, valuation model, household allocation, occupation recognition, transport abstraction, measurement standards, currency emergence, inheritance conventions and institutional accounting.
- This pass is documentation only. No gameplay code, runtime verification or historical source research is claimed.

## Ninth comprehensive specification pass — living ecology, agriculture, animals, climate and environmental history

This additive pass consolidates the approved ecological direction and the subsequent plant-transplanting decision into a single subsystem specification. It supersedes any earlier implication that planting necessarily consumes seeds: existing living plants may be relocated before seed propagation is known or available. Preserve every previous specification section, the nine-person first build, the separate 54-person expansion proposal and the open-ended mature population. The approved transplant rules are gameplay abstractions, not universal botanical facts. Other numerical parameters, species rosters, algorithms and release allocations below are proposals unless explicitly identified as approved.

### 1. Ecological authority and independent world operation

- Nature is an independently functioning simulation. Plants, animals, soils, water and weather do not exist merely to supply the player with resources. Their state progresses when the player is absent, subject to the same authoritative chronology and bounded simulation policy used by NPCs.
- Maintain a distinction between ecological definitions, individual living instances, aggregated populations, habitat regions and observed knowledge. A species definition is not a population count; a population count is not proof that an individual animal is at a particular position.
- World initialization may seed established vegetation, animals and agricultural practices appropriate to the fictional starting region. After initialization, ordinary population change must derive from reproduction, growth, movement, mortality, environmental processes and documented exceptional events, rather than unconditional respawning.
- The starting region remains grassy and sandy with a discoverable earthen-house settlement at a meaningful distance from the player. Exact geography, historical period, species roster and climate require research before asset and content selection. The alternate-history coexistence of human profiles remains an intentional design choice.
- Ecology should connect to physical terrain, material construction, survival, crafting, inventory, economy, cartography, NPC memory, culture and historical continuity. Avoid implementing a separate farming minigame whose outputs ignore the world resource system.
- Proposed authoritative components: EcologyClock, HabitatRegistry, PlantLifecycle, AnimalLifecycle, PopulationAccounting, SoilState, Hydrology, WeatherState, LandUseHistory and AgriculturalKnowledge. These names describe responsibilities, not approved class names or engine selection.
- Define each process's simulation owner and last processed interval. An unloaded region must not stop growing crops, and loading it must not process the same growth interval twice.
- Random events affecting persistent state must have recorded or reproducible outcomes. A reload must not reroll a committed transplant result, birth, mortality event or weather episode.
- Acceptance: an unattended plant grows or declines according to elapsed conditions; animals remain accounted for after unloading; human resource extraction affects subsequent availability; world time and ecological time agree; no player-centered respawn restores depleted resources without a legitimate source.

### 2. Species definitions, individuals and environmental compatibility

- Proposed plant and animal definitions describe stable biological characteristics and tunable game parameters: growth stages, life expectancy ranges, habitat preferences, seasonal behavior, reproduction conditions, environmental tolerances and resource relationships.
- Individual instances carry stable identity, species reference, birth or germination time, age, life stage, condition, current location and relevant inherited or acquired traits. Individual variation must not require copying the entire species definition into each save record.
- Distinguish inherited biological traits from learned behavior, temporary health conditions and environmental effects. A well-fed animal is not automatically genetically larger; a plant stunted by drought does not necessarily pass that acquired condition to offspring.
- Species-specific tolerances are future refinements. The first-build plant transplant baseline remains the approved two-hour window and 50 percent fatal-shock probability. Do not silently replace it with a species-specific value before the refinement is approved.
- Historical distribution should constrain ordinary initial species placement once geography is chosen. Later trade, migration, cultivation and environmental changes can introduce species to new regions through actual world events.
- Avoid treating every plant or animal as interchangeable. A tree, annual herb, perennial shrub and aquatic plant have different relevant lifecycle properties; a herd animal and solitary animal have different social behavior.
- Proposed content validation checks compatible life-stage assets, habitat requirements, reproduction definitions, resource outputs, growth transitions and references. Missing definitions must be reported rather than replaced with an arbitrary unrelated species.
- Acceptance: two individuals share a species definition while retaining different histories; acquired conditions remain distinct from inherited traits; species introduced through travel remain traceable; content expansion preserves existing identities.

### 3. Plant life before agriculture

- Wild vegetation exists independently of player planting and NPC agricultural knowledge. Plants grow, mature, produce reproductive material where appropriate, disperse, establish offspring, age and die according to modeled conditions.
- A living plant is not simply a decorative mesh or an inventory stack of harvested resources. It has a persistent biological state and a physical representation appropriate to its stage.
- Proposed plant state includes plant ID, species, germination or establishment timestamp, current stage, root state, hydration, vitality, nutrient condition, reproductive state, accumulated stress, location, caretaker associations and lineage where known.
- Growth is based on elapsed simulation time and environmental suitability. Rendering, region loading and player proximity do not directly cause maturation. A plant may grow slowly, become dormant, recover or die.
- A plant can be useful before producing seeds. Harvestable leaves, fruit, branches or other resources depend on species and stage. Harvesting must account for actual available material and its effect on the parent plant.
- Distinguish partial harvest from removal of the entire plant. Removing a branch may reduce the plant's available biomass or change its geometry without necessarily killing it. Exact biological detail remains a tunable abstraction.
- Natural reproductive events create new plant instances or accounted propagules only when conditions permit. Do not create offspring merely because the player enters a region.
- Dead plants may remain as physical material, decompose or become part of soil processes according to their definition. Death does not automatically erase every physical object.
- Acceptance: wild plants grow without farming knowledge; a plant's stage survives save/load; harvesting does not duplicate resources; offspring originate from accounted reproduction; plant death and physical removal remain distinct.

### 4. Approved uprooting and transplanting mechanic

- Confirmed user requirement: a living plant can be uprooted and replanted before it produces seeds. This enables cultivation through relocation independently of seed discovery.
- Confirmed replanting window: two in-game hours measured from uprooting, using authoritative simulation time rather than wall-clock time, frame count or UI time.
- Confirmed baseline: a transplanted plant has a 50 percent chance of fatal transplant shock. Poor care increases that risk. The baseline is a deliberate gameplay rule and does not claim that all real plants behave identically.
- Preserve the original plant instance throughout uprooting, carrying and replanting. Its identity, age, maturity, lineage, health and relevant accumulated stress must not reset to a seedling.
- Uprooting changes the plant's location and root state. The plant becomes a physical living object subject to carrying capacity, available hands, compatible storage and ordinary object transfer rules. It must not exist simultaneously in the ground and inventory.
- Proposed state sequence: Rooted -> Uprooted -> InTransit or TemporarilyPlaced -> Replanted -> Establishing -> Established or Dead. State names are suggestions. Uprooting again does not erase prior stress or committed history.
- Record uprootedAt and the applicable deadline. At the proposed inclusive boundary, elapsed time of exactly two hours remains within the window; after that the ordinary successful-transplant path is unavailable. The exact treatment of a plant that exceeds the window (immediate death versus irreversible decline) remains open; do not silently grant an extended window.
- Pausing, saving, reloading, handing the plant to another person or changing regions must not reset the deadline. Any future time acceleration must advance the deadline consistently with the world clock.
- Replanting requires a valid physical location and appropriate interaction with the terrain. The proposed planting transaction verifies the actual plant, current root state, available placement location and possession, then commits one location change.
- Do not require the Seed Propagation discovery before a person can experiment with relocating an existing plant. Successful or failed observations can contribute to learning transplanting through the existing knowledge system.
- The ordinary physical actions may be attempted before formal recipe knowledge exists. The Recipe Book can later document the discovered technique; the Crafting Book remains the interactive manufacture/processing interface where relevant. Planting itself is an embodied world action, not necessarily a crafting-menu operation.
- Acceptance: an immature wild plant can be moved without seeds; its original ID and age remain; the two-hour timer survives handoff and reload; a late attempt cannot use the ordinary successful path; an uprooted plant occupies exactly one physical location.

### 5. Transplant shock, care and reproducible outcomes

- The baseline fatal-shock risk is 0.50 under the initial reference care conditions. Less adequate care increases risk above that baseline. The approved discussion does not establish that exceptional care can reduce risk below 50 percent; do not implement such a reduction without further approval.
- Proposed risk factors include root damage, hydration deficit, elapsed uprooted time, unsuitable soil, environmental stress and inadequate aftercare. Each factor must derive from modeled state or actions rather than arbitrary hidden penalties.
- A proposed first implementation uses a bounded monotonic risk function: baseline plus nonnegative penalties, capped at 100 percent. Exact penalty values, interactions and whether species-specific refinements later modify the baseline remain open.
- Avoid repeatedly rolling the full fatal-shock probability every simulation tick. That would turn a nominal 50 percent baseline into near-certain mortality. Instead, define one transplant episode and a coherent outcome model.
- Proposed outcome model: generate and persist one uniform random threshold per episode; evaluate accumulated or final risk against that threshold at the documented resolution point. This permits worsening care to increase risk without repeated independent full-probability rolls. Alternative statistically equivalent models are acceptable if they preserve the approved baseline.
- The establishment period may expose visible stress before the final outcome. The player need not know immediately whether the plant will survive. Exact duration, symptoms, recovery behavior and the moment at which an outcome becomes irreversible remain open.
- Distinguish fatal transplant shock from unrelated subsequent causes of mortality. A successfully established plant may later die from ordinary environmental conditions. Do not attribute every later death to the original transplant.
- Good care should matter by avoiding additional risk and supporting ordinary growth. The game must not present the 50 percent outcome as proof that a real-world gardening method succeeds or fails at that rate.
- NPCs use the same transplant mechanics and risk rules. Agricultural knowledge may improve their decisions about care and placement but must not exempt them from the biological system.
- Proposed diagnostics record episode ID, plant ID, start time, replant time, relevant condition inputs, risk evaluation, random outcome reference and final establishment state. Normal gameplay may present observable symptoms rather than exposing exact hidden probability.
- Acceptance: a large deterministic sample under baseline conditions approaches 50 percent fatal shock within a documented statistical tolerance; worse care does not reduce risk; no repeated tick rolls inflate mortality; save/load preserves the episode outcome; successful plants retain maturity; NPC and player transplant attempts follow equivalent rules.

### 6. Seed propagation, natural reproduction and agricultural discovery

- Seed propagation and transplanting are distinct discoverable concepts. Neither requires the other to have been discovered first. A community may cultivate relocated wild plants while remaining unaware of the relationship between seeds and new plants.
- A seed or other reproductive material is a physical resource with identity or accounted quantity, species association, viability and provenance where relevant. Planting consumes or transforms the actual reproductive resource.
- Natural reproduction can occur without anyone understanding it. Human knowledge does not switch biological reproduction on or off.
- Proposed seed lifecycle: reproductive material forms, becomes available, disperses or is collected, remains viable or deteriorates, establishes under suitable conditions and produces a new plant instance. Exact germination and dormancy rules vary by definition.
- A seedling receives its own identity and age. It is not a relocated copy of the parent. Lineage may be recorded when known to the engine, while characters only know what they observed or learned.
- Discovery may arise through observing naturally emerging plants, comparing repeated outcomes, experimenting or learning from another person. A successful event is evidence, not automatic universal knowledge.
- The Internal Crafting Tree tracks relevant agricultural concepts and prerequisites. The Recipe Book GUI presents learned guidance. Physical planting and care still require actual materials, locations and time.
- NPCs may independently discover propagation, teach it, misunderstand it or develop alternative agricultural practices. No global technology unlock grants every settlement the same knowledge.
- Future plant propagation methods may extend the system where biologically appropriate. Do not assume every plant reproduces through seeds or that every detached part can become a new plant.
- Acceptance: transplanting works without seed knowledge; seed propagation can be learned independently; planted material is consumed once; offspring have distinct identity; natural reproduction continues without human observation; knowledge spreads only through legitimate learning.

### 7. Cultivation, plant care and persistent agricultural land

- Cultivation emerges from ordinary actions: relocating plants, planting reproductive material, tending vegetation and modifying land. A field is a recognizable use of actual terrain, not a required prefab object that alone permits growth.
- A cultivated area may contain individually tracked plants or explicitly accounted crop populations. Preserve the actual spatial relationship between plants, soil, water and structures.
- Proposed soil state includes texture or material category, moisture, nutrient availability, organic matter, drainage, disturbance and relevant contamination or salinity abstractions. Exact parameters and chemistry depth remain open.
- Plant suitability depends on species, growth stage, local soil, sunlight, temperature, moisture and accumulated stress. Avoid a universal growth rate independent of conditions.
- Watering, maintenance and soil modification are physical activities with resource and time costs. A watering action must reference an actual water source or carried quantity where the chosen abstraction requires it.
- Roofs, trees and terrain can alter sunlight and rainfall reaching plants. Use the same authoritative geometry and environmental state as shelter and shadow systems where practical.
- Crop maturity and yield depend on modeled growth rather than a fixed UI timer alone. Harvest can be partial, repeated or terminal depending on species.
- Cultivated land may be abandoned. Plants continue their biological processes; unmanaged vegetation, soil changes and deterioration may alter the plot over time.
- Caretaker association is distinct from ownership. Multiple people may tend one plot; a person may own land without personally maintaining its plants.
- Acceptance: a relocated plant grows outside a designated farm zone; shade and moisture affect growth consistently; unattended fields continue changing; harvest produces accounted resources; abandoned plots remain part of environmental history.

### 8. Plant inheritance, selection and domesticated varieties

- Domesticated plants are a long-term population and cultivation outcome, not a single recipe unlock that instantly changes every wild plant of a species.
- Proposed inheritance model supports bounded variation in relevant biological traits, such as growth timing, yield potential, environmental tolerance and reproductive characteristics. Exact genetic abstraction and mutation rates remain open.
- Offspring inherit biological tendencies with variation. Acquired stress, individual memories and human knowledge are not genetic traits. Distinguish genetic potential from observed performance under current conditions.
- Repeated cultivation and differential reproduction may change the distribution of traits across generations. Communities may preserve different varieties based on their environments, preferences and available plant lineages.
- A named variety is a cultural and biological classification that may be recognized locally. Its name does not itself change the plant's traits. Different communities may use different names for related populations.
- Preserve lineage and population provenance where feasible without requiring exhaustive real-world genomic simulation. Aggregate distant populations may store trait distributions rather than individual genomes.
- Cross-region movement of cultivated plants can introduce new lineages through actual trade or migration. Do not spawn a variety globally merely because one settlement developed it.
- Acceptance: offspring differ within bounded species rules; environmental effects do not automatically become inherited traits; selection acts across generations; distinct communities can maintain distinct varieties; existing wild populations remain unchanged unless affected by actual reproduction or movement.

### 9. Animal architecture and individual biological state

- Approved ecological direction: animals have their own needs, age, life stage, health, fatigue, location, familiarity, social behavior and reproductive history where relevant. They are not static resource dispensers.
- Use a shared animal behavior core with species-specific behavior definitions and individual state. This is conceptually similar to the shared NPC core but should be considerably lighter computationally. Do not require a full language model for each animal.
- Proposed state includes animal ID, species, birth time, life stage, inherited traits, current needs, condition, location, activity, known habitat features, learned associations, social group and reproductive state.
- Distinguish species tendencies from individual history. Animals of the same species can respond differently because of age, condition, familiarity and previous experiences.
- Behavior selection may use lightweight state machines, utility scoring or behavior trees. Exact algorithm remains open. Actions must be constrained by actual movement, perception, environment and capability.
- Animals perceive nearby environmental cues through species-appropriate abstractions. They do not automatically know every water source, human location or future event.
- Needs motivate ordinary routines such as seeking food, water, rest, shelter or social contact. An animal can change its plan when conditions change.
- Maintain physical identity for animals interacting with people, owned or associated animals and historically significant individuals. Aggregation of distant populations must not erase those identities.
- Acceptance: two animals of one species can have different routines; hunger and thirst influence behavior; an animal can remember a familiar location; active and distant simulation preserve individual identity where required.

### 10. Animal movement, habitat and learned associations

- Habitat use depends on accessible resources, environmental conditions, species behavior and individual familiarity. An animal may repeatedly visit a pond, feeding area or resting place.
- Disturbance can change habitat use. If a familiar resource becomes inaccessible or unsuitable, the animal may seek another location rather than disappearing and being replaced by an unrelated spawn.
- Proposed spatial memory stores known resource locations, recent disturbances, familiar routes and relevant associations with other animals or humans. Memory detail should be proportional to species and simulation scope.
- Learned associations may influence avoidance, curiosity or familiarity. Do not equate animal cognition with human linguistic beliefs or give animals the full human cultural system.
- Movement must respect terrain, obstacles, water, physical capability and actual travel duration. Navigation changes when construction, excavation or environmental processes alter accessibility.
- Social animals may form groups with membership, cohesion and movement behavior. Solitary species need not use herd logic. Group state cannot override every individual need.
- Seasonal migration may arise from resource availability and species-specific routines. Migration is actual movement or a documented aggregate transition, not unconditional teleportation.
- Acceptance: disturbance changes future habitat use; a blocked route requires replanning; group membership persists; an animal can relocate to another resource; seasonal movement does not duplicate population counts.

### 11. Food webs, reproduction and population dynamics

- Model ecological relationships at a suitable abstraction: plants and other food resources support consumers; animal populations affect vegetation and one another; mortality and decomposition return material to environmental processes where represented.
- Species definitions may include broad diet categories and ecological dependencies. Avoid simulating every organism individually where it contributes no meaningful gameplay or ecological outcome.
- Reproduction requires compatible biological conditions, life stage and relevant population or individual state. Offspring have distinct identity where individually represented and contribute to population accounting exactly once.
- Age, environmental stress, resource scarcity and other modeled conditions influence survival. Keep death distinct from region unloading or representation changes.
- Local depletion may reduce future population availability. Recovery requires reproduction, migration or other legitimate ecological processes. Avoid automatic replenishment solely because a player has left an area.
- Population aggregation may track age cohorts, trait distributions, location ranges and resource demand. Materialization into individual animals must debit or reserve the corresponding aggregate population rather than create extra animals.
- Preserve named, associated and otherwise significant animals across aggregation transitions. A population representation change must not reroll their identity or condition.
- Exact carrying-capacity models, reproductive rates, predator-prey equations and extinction thresholds require species and region research plus gameplay tuning. Do not present proposed coefficients as historical or biological facts.
- Acceptance: population births and deaths reconcile; resource depletion influences survival or movement; aggregate-to-individual transitions conserve counts; a locally depleted population does not reset on reload; significant animals retain identity.

### 12. Taming, habituation, domestication and animal ownership

- Distinguish wild status, habituation, individual familiarity or taming, and domesticated population status. These are separate biological and social concepts.
- An individual animal may become familiar with particular people or places over time. A generic instant tame button is not the preferred architecture.
- Familiarity and learned associations are individual. One person's relationship with an animal does not automatically transfer to every member of their household or culture.
- Domestication occurs across generations through population-level changes and sustained human-animal relationships. Taming one individual does not domesticate the species.
- Proposed lineage records distinguish inherited traits from learned behavior. Communities may eventually develop distinct domesticated populations or breeds. Exact trait model and historical species suitability remain open.
- Ownership, association, responsibility for care and physical location remain independent. An animal is a living world entity, not simply a stackable inventory item.
- Transfer of an animal between people or communities requires actual movement and a recognized transfer where applicable. Its age, condition, learned associations and lineage remain intact.
- Animal care knowledge is learned and may vary between communities. Keep interaction mechanics abstract and species-appropriate; no real-world dangerous animal-handling procedures are required by this game specification.
- Acceptance: familiarity persists with the relevant individual; ownership transfer does not reset biological state; one tamed animal does not change wild populations; domesticated traits emerge across generations; animal care consumes accounted resources.

### 13. Animal products, agricultural labor and economic integration

- Animals may contribute to the material economy through species-appropriate resources, labor or other relationships when the relevant content is introduced. Do not grant every species every possible use.
- Resource outputs derive from actual biological state, elapsed time and relevant care conditions. A label such as livestock does not automatically generate unlimited products.
- Distinguish renewable outputs, ordinary biological processes and terminal resource conversion. Preserve the animal's condition and account for material outputs without duplicating the animal.
- Future agricultural labor and transport involving animals must use actual capability, equipment, terrain, time and condition. No abstract labor multiplier should bypass the physical world.
- Household and community resource planning can account for animal care obligations, available supplies and expected outputs. Exact planning formulas remain open.
- Animals and plant resources can enter trade networks through the existing ownership, exchange and delivery systems. Living cargo retains biological state during transit.
- Acceptance: animal-associated outputs are accounted for; unavailable resources cannot be sold; care obligations persist; transfer preserves individual identity; economic records agree with biological and physical state.

### 14. Soil, vegetation succession and land-use change

- Terrain retains a persistent ecological layer in addition to physical geometry. Excavation, construction, clearing, cultivation and abandonment may change soil and vegetation conditions.
- Clearing vegetation removes or damages actual plant instances and may alter local habitat, shade, moisture and resource availability. Do not merely swap a decorative biome texture while leaving the ecological state unchanged.
- Proposed vegetation succession model allows suitable plants to establish in disturbed or abandoned areas over time. Recovery depends on available propagules, soil, climate and disturbance, not a fixed universal regrowth timer.
- Forest recovery is not necessarily immediate or identical to the original forest. Different vegetation stages may appear as environmental conditions and population composition change.
- Soil degradation or recovery may arise from modeled land use, vegetation cover, water movement and agricultural practices. Exact erosion and nutrient models remain open.
- Roads, buildings and excavations affect available habitat and movement. Plants may gradually reclaim suitable abandoned spaces while physical structures deteriorate according to their own material rules.
- Land ownership does not prevent natural processes. A claimed plot may become overgrown if unused; an unclaimed area may be ecologically productive.
- Acceptance: cleared vegetation does not reappear without legitimate growth; abandoned land changes over time; soil state survives save/load; construction affects habitat; ecological recovery does not erase historical terrain edits.

### 15. Water, hydrology and environmental construction

- Water is an environmental resource with location, availability and movement or storage behavior appropriate to the selected simulation abstraction.
- Distinguish rainfall, surface water, soil moisture and stored water. A change in one may influence another through documented processes rather than arbitrary global updates.
- Physical construction can alter water distribution. A branch assembly used as a dam or barrier retains its actual material composition, permeability and structural state. Do not introduce a separate magical dam item that ignores geometry.
- Proposed hydrology uses bounded regional flow and storage calculations with local detail near relevant construction. Exact fluid solver, resolution and performance budget remain open.
- Water barriers may redirect, slow or partially obstruct modeled flow depending on coverage, permeability and support. Changes must affect relevant upstream and downstream conditions consistently within the abstraction.
- Rain interception by roofs and vegetation remains distinct from absolute waterproofing. Indirect drips and runoff may affect nearby soil or storage.
- Water availability influences plant growth, animal habitat, settlement location and agricultural decisions. NPCs use their own observed or communicated knowledge of water sources.
- Avoid claiming engineering-grade flood or fluid accuracy. This is a coherent gameplay model; detailed real-world construction or hazardous water-control procedures are outside the specification.
- Acceptance: a physical barrier changes modeled water distribution where supported; removing it updates the result; water storage and consumption reconcile; rainfall affects soil moisture; altered water availability influences relevant ecological behavior.

### 16. Weather, seasons, climate and astronomical consistency

- Weather and seasons influence biological growth, resource availability, animal behavior, human needs, travel, agriculture and construction. They are not merely visual effects.
- Use the authoritative simulation clock and solar model from the chronology requirements. Cultural calendar names represent time but do not determine the physical season independently.
- Proposed weather state includes precipitation, temperature, wind, cloud cover and relevant regional conditions. Exact climate model, forecast behavior and event frequencies require geography and gameplay decisions.
- Seasonal daylight varies with latitude and time of year. Plant and animal responses may depend on daylight, temperature and resource conditions according to species definitions.
- Weather affects soil moisture, exposed materials, visibility, shadow observations and travel conditions. Keep shared environmental inputs consistent across subsystems.
- A nomadic community may develop recurring seasonal movement patterns through observation, memory and collective decisions. Do not force every mobile group into the same migration schedule.
- Agricultural communities may develop planting, harvest and storage traditions based on observed seasonal patterns. Cultural calendars and ecological knowledge can support these practices without granting perfect forecasts.
- Distant regions need coherent weather histories or equivalent interval summaries so growth and resource changes do not depend on whether a player was present to render rain.
- Acceptance: seasonal changes affect actual resources; cultural calendar conversion does not alter weather; offscreen growth accounts for environmental conditions; shadow visibility responds to clouds; seasonal migration follows actual needs and learned routines.

### 17. Food availability, preservation and ecological resource chains

- Food originates from actual plants, animals or other defined sources. Gathering, harvest, processing, storage and consumption are separate accounted activities.
- Preserve existing food-storage requirements, including underground storage, drying, smoking, salting and other historically relevant preservation concepts at an appropriate abstract game level. Exact real-world food-safety procedures are not part of this specification.
- Food condition depends on time, material properties, storage environment and processing state. A cellar is not automatically a modern refrigerator; its effect depends on the modeled environment.
- Surplus can support households, trade, specialization and settlement growth, but does not automatically spawn population or guarantee political development.
- Seasonal shortages may influence NPC decisions about storage, exchange, travel and cultivation. Individuals and households respond according to their knowledge, resources and relationships.
- Waste and spoilage must be accounted for. A spoiled item cannot simultaneously remain an unchanged edible stock entry. Decomposition may contribute to environmental processes where supported.
- Proposed resource chain records connect origin, harvest, processing, storage, transfer and consumption without exposing every historical detail to characters who never learned it.
- Acceptance: food stock reflects actual harvest; preservation changes modeled condition rather than duplicating food; shortages affect planning; storage remains physical; economic and ecological accounting reconcile.

### 18. NPC agricultural reasoning, discovery and cultural development

- NPCs may observe plants and animals, remember resource locations, compare outcomes, experiment with cultivation and communicate discoveries. They must not receive global ecological knowledge simply because the engine stores it.
- A person may learn that relocating a wild plant near their home reduces travel effort. Successful and failed transplants provide evidence; the individual may revise their understanding after repeated experiences.
- Another person may notice natural seedlings and develop a separate understanding of reproduction. The two discoveries can spread independently through conversations and demonstrations.
- Proposed agricultural memory records include observed species or locally recognized category, location, season, action, outcome, source and uncertainty. Characters may use local names rather than engine taxonomy.
- A person can believe an incorrect explanation for a failed crop. Subjective belief remains separate from authoritative soil, weather and biological state. Later evidence or teaching may revise it.
- Repeated practices can become cultural traditions: seasonal gatherings, shared cultivation routines, preferred crops, communal storage or land-use conventions. Adoption follows the existing individual cultural lifecycle.
- Agricultural occupations emerge from actual recurring work and skill. A farmer label does not create crops or bypass the need for care, time and resources.
- Player influence follows the same rules. An unfamiliar cultivation practice may be observed, copied, rejected or modified by neighbors without granting the player special civilization-control authority.
- Acceptance: an NPC independently relocates a plant; another learns seed propagation separately; failed experiments persist as personal evidence; a technique spreads only through communication or observation; cultural adoption does not bypass biology.

### 19. Environmental history, cartography and generational continuity

- The landscape has a persistent history independent of individual characters. Forests, fields, watercourses, settlements, roads and abandoned structures may change through accumulated natural and human activity.
- Preserve actual terrain edits and significant ecological transitions across death, succession, save/load and future-era updates. A new character enters the existing world, not a regenerated landscape.
- Proposed environmental history records significant land-use changes, vegetation transitions, water changes, population shifts and associated human activities where known. Avoid recording every routine growth tick as a permanent historical event.
- Distinguish authoritative history from personal or cultural accounts. A descendant may know a former forest only through a story, map, artifact or visible remnant.
- The minimap and physical cartography systems should reflect actual world geometry and visible vegetation at their appropriate update cadence. Older physical maps may retain historical information according to the established map-knowledge rules.
- Example: the original player builds a log house in a forest. Later generations clear portions of the area, establish fields and develop a settlement. Centuries later, the original site may be a garden, ruin or part of a city. None of these transitions is mandatory or scripted.
- A region may also remain largely unchanged, recover after abandonment or develop in an unexpected direction. Historical progression does not require universal urbanization.
- Acceptance: environmental changes survive character death; historical maps and current geometry can differ; a descendant does not automatically know the original landscape; abandoned settlements can change naturally; no era update resets ecology.

### 20. Simulation detail, performance and save contracts

- The mature world cannot require full-resolution individual physics and AI for every plant and animal at all times. Use explicit representation tiers while preserving authoritative state and conservation.
- Proposed tiers: active individual simulation near relevant activity; simplified individual simulation for persistent significant entities; aggregated ecological populations and interval processes for distant ordinary organisms.
- Representation transitions must preserve identity for significant individuals, population counts, material resources, elapsed time and committed outcomes. Do not treat unloading as death or loading as reproduction.
- Plant growth may use interval integration or accumulated environmental exposure. Transplant deadlines and establishment episodes require sufficient timestamp precision to preserve the approved two-hour rule.
- Animal behavior may use lightweight event-driven decisions rather than per-frame deliberation. Shared species behavior and cached habitat information can reduce repeated computation without merging individual memory.
- Save records include species references, individual or aggregate state, location, lineage where represented, biological conditions, pending lifecycle events, transplant episodes, environmental history and last processed simulation intervals.
- Derived visual assets, vegetation meshes, navigation caches and habitat summaries can be rebuilt from authoritative state. A cached tree image is not proof that a living tree remains present.
- Proposed diagnostics expose population reconciliation, ecological interval ownership, growth updates, resource flows, transplant risk evaluation and representation transitions. Debug views are not ordinary character knowledge.
- Performance budgets, update frequency, region size and aggregation thresholds remain open until engine prototypes and actual profiling. Do not claim large-world performance from a specification alone.
- Acceptance: active and distant simulations conserve population and resources; pending transplant episodes survive reload; no duplicate time advancement; significant animal identity persists; visual caches reflect current authoritative state.

### 21. First-build scope and mature ecological expansion

- Preserve the approved nine human NPCs. No new human population count is introduced. Animal and plant counts are separate content and performance decisions.
- Proposed first-build ecological foundation: a small coherent species roster suited to the starting grassy/sandy region; persistent wild plants; basic plant growth and reproduction; approved uprooting/transplanting; simple environmental care factors; finite harvest resources; basic animal needs and movement; weather and time integration; save/load.
- First-build species and asset choices require actual historical/ecological research after geography is selected. Use consistent low-poly textured assets and growth-stage representations rather than unrelated visual styles.
- The initial release is a functional foundation, not a disposable demo. Data contracts should permit later soil detail, crop varieties, animal domestication, migration, hydrology and environmental history without replacing the core world model.
- Proposed subsequent milestones may expand species diversity, agriculture, inheritance, seasonal behavior, population aggregation, water interaction, domestication and long-term environmental change. Exact ordering is not approved.
- Full ecosystem simulation, advanced breeding, detailed fluid behavior, centuries of environmental history and mature agricultural institutions are not automatically first-build deliverables.
- Every milestone should preserve existing saves or provide explicit tested migrations. Adding a new species or plant stage must not silently change existing entities into unrelated definitions.
- Release verification requires actual engine execution, not only compilation or a specification checklist. Measure observed outcomes, persistence and performance before declaring a subsystem complete.

### 22. Integrated ecological regression and acceptance register

The following identifiers are proposed traceability labels, not existing or executed tests. Each eventual fixture should document initial state, action, elapsed time, authoritative changes, derived visual changes, persistence result and observed failures.

- ECO-LIFE-01: wild plant grows through a controlled interval without player presence; active and distant execution agree within the documented abstraction.
- ECO-LIFE-02: partial harvest reduces available plant material without duplicating the parent or output.
- ECO-LIFE-03: natural reproduction creates accounted offspring without human agricultural knowledge.
- TRANS-01: uproot an immature plant before seed production; preserve ID, age, stage and condition.
- TRANS-02: replant within two in-game hours; verify eligibility uses simulation time.
- TRANS-03: attempt replanting after the deadline; ordinary successful-transplant path is unavailable.
- TRANS-04: save, reload, transfer possession and change regions while uprooted; deadline remains unchanged.
- TRANS-05: evaluate a statistically sufficient baseline sample; fatal shock approximates 50 percent under reference conditions.
- TRANS-06: worsen modeled care conditions; risk is nondecreasing and bounded.
- TRANS-07: reload during establishment; committed random threshold or outcome is unchanged.
- TRANS-08: successful transplant retains maturity and resumes ordinary growth rather than becoming a seedling.
- TRANS-09: NPC and player attempts with equivalent modeled conditions follow the same biological rules.
- AGR-01: learn transplanting without seed propagation; verify independent knowledge records.
- AGR-02: learn seed propagation independently; planting consumes actual reproductive material and creates a distinct offspring.
- AGR-03: compare plants under different modeled soil, moisture and light conditions; growth reflects suitability.
- AGR-04: abandon a cultivated plot; biological and environmental changes continue.
- AGR-05: harvest and store food; reconcile resource quantities, condition and ownership.
- GEN-01: produce plant offspring with bounded inherited variation; acquired stress is not automatically inherited.
- GEN-02: preserve distinct cultivated lineages across trade, migration and save/load.
- ANI-01: animal needs influence movement toward a known accessible resource.
- ANI-02: disturb a familiar habitat; animal changes behavior without disappearing or duplicating.
- ANI-03: two animals of the same species retain different learned associations.
- ANI-04: individual familiarity changes without converting the entire species to domesticated status.
- ANI-05: offspring and mortality reconcile population counts.
- ANI-06: transfer an associated animal; preserve identity, condition, lineage and actual location.
- ANI-07: aggregate and rematerialize a distant population; preserve counts and significant individual records.
- HAB-01: clear vegetation; local resources and habitat state change without unconditional respawn.
- HAB-02: allow abandoned land to recover through legitimate ecological processes.
- HYD-01: modify a physical water barrier; modeled distribution responds to geometry and permeability.
- HYD-02: remove the barrier; affected environmental state updates without duplicating stored water.
- WTH-01: rainfall affects soil and exposed materials consistently.
- WTH-02: seasonal change influences plant growth and animal routines according to definitions.
- WTH-03: switch cultural calendar representation; physical season and elapsed time remain unchanged.
- NPC-AGR-01: NPC discovers a cultivation practice through observation and communicates it to another individual.
- NPC-AGR-02: incorrect explanation of a failed crop persists as belief without altering authoritative biological state.
- NPC-AGR-03: agricultural tradition spreads through actual adoption and teaching rather than global unlock.
- HIST-ECO-01: clear, cultivate, abandon and revisit a region across character succession; terrain and ecological history persist.
- HIST-ECO-02: compare an older physical map with current landscape; preserve the distinction between recorded knowledge and current geometry.
- PERF-ECO-01: compare active and distant interval execution for controlled growth, population and resource scenarios.
- PERF-ECO-02: interrupted save and reload preserve pending lifecycle events and prevent duplicated intervals.
- PERF-ECO-03: profile actual engine scenes with representative vegetation and animals; document measured bottlenecks before setting supported population budgets.

### 23. Decision register and integration boundaries

- Confirmed: independent nature simulation; individual animal behavior and needs; distinction between individual taming and population domestication; plant growth and natural reproduction; agricultural discovery; seasonal and environmental consequences; persistent landscape history; uprooting before seeds; two-in-game-hour replanting window; 50 percent baseline fatal transplant shock; increased risk with poorer care.
- Proposed, not finalized: exact transplant deadline boundary handling, establishment duration, risk penalties, probability implementation, species-specific adjustments, whether excellent care may later reduce baseline risk, soil model, hydrology solver, inheritance algorithms, animal behavior architecture, species roster, aggregation thresholds and ecological performance budgets.
- Preserve prior open decisions on engine selection, calendar epoch, day length, time acceleration and first-build feature allocation. The two-hour transplant window is simulated time regardless of the eventual real-time conversion.
- Preserve the approved inventory, HUD, physical assembly, knowledge tree, Recipe Book, Crafting Book, NPC core/individual separation, succession, cultural and economic contracts. Ecology extends these systems rather than replacing them.
- Historical accuracy requires subsequent source research once geography, chronology and species choices are selected. No external botanical, zoological or historical verification is claimed in this pass.
- This comprehensive update is documentation only. No gameplay source code, asset acquisition, engine implementation, runtime tests or performance measurements were performed.

