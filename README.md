# Union s&box UI

Initial scaffold for the Union-RP HUD, menus, and player-facing framework UI.

## Status

No HUD or menus are implemented yet. This repository is only a module boundary and manifest scaffold.

## Integration

- Add-on id: `union_ui`.
- Target gamemode: `unionrp`.
- Framework dependency: `union_framework` API `0.1.x`.
- Namespace: `UnionFramework.UI`.
- The current plan uses the runtime's Lua UI API.
- s&box Razor panels use HTML-like markup but are C# native panels, not browser-rendered HTML.
