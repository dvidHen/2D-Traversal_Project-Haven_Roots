# Sunny Rooms – HD Isometric Home Interiors (FREE v1.0)

Environment kit for cozy home / decorating / life-sim games: a cutaway house with modular walls, floors,
furniture in both facings with on/off and open/closed states, wall decor, rugs and small props. No characters.

## Folders
| Folder | What |
|---|---|
| `walls/` | modular 1 m wall segments: 3 wallpapers (sage stripes, blue flowers, cream plaster) x 2 axes (`_x`, `_y`) x `tall` (2.5 m), `window`, `door` (open doorway), `cut` (0.5 m cutaway), `post_tall`, `post_cut` + `wall_cream_backsplash_*` (kitchen tiles). Door leaves `door_x/y_closed/open` |
| `floors/` | 6 floors as diamonds (oak planks, herringbone, checker tiles, carpet, bathroom tiles, stone) + the seamless `*_texture.png` they are made from |
| `furniture/` | living, kitchen, bedroom, bathroom and entry furniture. `_y` faces bottom-left, `_x` faces bottom-right. States: `_on/_off` (lamps, TV, stove, console lamp), `_open/_closed` (fridge, wardrobe, upper cabinet) |
| `clutter/` | 12 small props for table tops and shelves (mug, books, vase, clock, laptop, succulent, fruit bowl, frame, candles, teapot, cushion, plates) |
| `decor/` | wall decor projected onto both wall axes: 2 paintings, poster, clock, round + bathroom mirror, floating shelf, curtains, sconce on/off, towel rail |
| `rugs/` | living-room rug, round rug, runner, bath mat (both orientations where it matters) |
| `icons/` | 12 category icons @64 / @128 (sofa, bed, lamp, TV, fridge, stove, bath, toilet, plant, wardrobe, chair, decor) |
| `fx/` | flipbook strips: lamp glow, TV flicker, stove flame, steam, sparkle, dust |
| `sample/` | the sample house (`house_256.png`, `house_128.png`) and its full scene (`scene_*.json`: every sprite, grid position, anchor and draw order) |
| `demo/` | Phaser 3 demo of the sample house: click lamps / TV / stove / fridge / wardrobe / cabinets to switch them, Night mode, hide the cutaway walls. Serve the folder (e.g. `npx serve .`) and open `demo/` |

## Grid and anchors
- 2:1 isometric, tile 256x128 (also 128x64). 1 tile = 1 m; 1 m of height = 156 px @256 (78 px @128).
- Every PNG has a transparent background; soft contact shadows are in the alpha.
- **Furniture and clutter:** anchor = south (bottom) corner of the footprint. A piece whose footprint starts at cell (x, y)
  goes on grid point (x + w, y + h). Footprint and anchor are in `contents.json`. Clutter on a table: lift the anchor by the
  table height (anchor_y + z_m x 156 @256).
- **Walls:** anchor = the segment's north corner (0, 0). `*_x` runs along +x (its face looks +y, lit); `*_y` runs along +y
  (its face looks +x, shaded). Back walls go on line y = 0 / x = 0 with their body behind the line; partitions are centred on the line.
- **Wall decor:** anchor = the item's left end at floor level on the wall face; place it on the face line at
  (x0 + u, 0) for `_x` or (0, y0 + u) for `_y`. Hang heights are already painted in (paintings ~1.2 m, clock 1.75 m ...).
- **Rugs:** anchor = north corner, size in metres in `contents.json`. Draw them after the floor and before furniture.
- **Depth:** floors, rugs, back walls + their decor, then everything else by the far grid corner x + w + y + h.
  `sample/scene_*.json` lists a full house in working draw order.
- Unity: PPU 256 for @256, pivot = anchor / size. Godot 4: `Sprite2D`, `centered = false`, `offset = -anchor`.
  Phaser: `setOrigin(anchor.x / w, anchor.y / h)` (see `demo/`).

## License
See `LICENSE.txt`: free for commercial and personal games, do not resell the assets themselves.
The art was painted with generative AI (Gemini, ChatGPT) over our own grey-box layouts, then cut, aligned to the grid
and assembled by dotPLAYS in code (walls and floors are projected from flat paintings, decor onto both axes, icons, FX, JSON and the demo are code-made).

More (LITE version with more wallpapers, floors, rooms and Godot files) is coming to the same page.
