# Art direction

Target: semi-realistic low-to-medium polygon geometry with the visual character of Half-Life 2 (2004), not flat-colored cartoon low-poly. Use original or appropriately licensed assets, not extracted commercial game assets.

Natural silhouettes, believable proportions, photographic or grounded painted textures, smooth normals where appropriate, UV mapping, alpha-tested foliage, and baked normal maps where useful. Preserve physical dimensions and separate collision geometry from visual meshes. Use distance-based detail levels without changing simulation identity. Texture resolution and triangle budgets remain subject to actual profiling; no mandatory universal cap.

Preferred asset source: OpenGameArt. Candidate for review: https://opengameart.org/content/low-poly-rocks (CC0, approximately 300 triangles, baked normal maps, requires diffuse texture). Other candidates: https://opengameart.org/content/cc0-3d-nature and https://opengameart.org/content/environment-objects (collections; verify each individual asset license). No downloads or imports yet.

Proposed interchange: glTF 2.0 with independent engine-side mesh/material representations, OBJ conversion for older packages. Record author, source URL, license, attribution, modifications and redistribution conditions before distributing assets. Use consistent scale, lighting and material response across sources. Build renderer and asset pipeline before population of the world.

Approved visual range: N64-style economical geometry through PS3-era surface detail, with PS2-era proportions and Half-Life 2 as a cohesive reference. Small stones and pebbles are individually persistent physical objects, not merely ground decals. Provide distinct stone material categories and visual variants, including decorative paths and abstract game crafting assets. No universal polygon count; profile by object category.
