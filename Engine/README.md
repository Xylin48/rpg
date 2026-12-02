# Custom engine foundation

Run the existing .NET project with `--engine-smoke` to exercise entity movement, fixed-step scheduling and JSON persistence. This is a headless foundation, not a playable build. The legacy World.cs remains uncalled for reference; legacy saves are not migrated or overwritten. No Unity runtime dependency. Rendering, physics, assets, input, spatial indexing and editor are subsequent engine work. The fixed 20 ms step is a smoke-test parameter, not an approved game-time conversion. Persisting the step configuration and transactional subsystem updates remain outstanding. Living Colors reuse requires inspection and compatibility review.

## Current reference pipeline

OBJ single-material geometry (triangles or convex polygons) and P6 8-bit RGB PPM textures can be imported through engine classes. Software rendering supports depth, clipping, rotation, base colors, nearest-repeat texture sampling and directional lighting. Run `--render-probe output.ppm` for the reference rasterizer probe. ProvenanceCatalog stores per-asset source, author, license, attribution and modification records; it is not yet enforced by asset registration or world export. PNG/JPEG, glTF, native window and physics remain outstanding. All runtime tests remain unverified.
