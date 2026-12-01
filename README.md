# GDIM 31 Final: 2D
## Midnight Bakery

Kick the mug, croissant, and donut before the 45-second timer reaches zero.
Move with A/D or the left/right arrows, jump with W or the up arrow, and kick with Space.

## Devlogs
### Milestone 1
Technical note for the Milestone 1 Devlog

The player needs to distinguish standing on a platform from touching its side or
falling past it. In `Player.HasGroundContact()`, the code checks the current
`Rigidbody2D` contacts for a collider tagged `Ground` and an upward contact
normal. In `Player.Update()`, a jump also requires a nonpositive vertical
velocity. This keeps the jump gated by current physics contact.

A Unity Play Mode check confirmed that the cat is grounded on the Tilemap,
the three checklist rows appear, kicking the mug moves it right and marks its
row, and the countdown changes.

### Milestone 2
- I updated my 2D cat platformer breakdown to show how each kickable item will use an ItemRarity enum with three values: Common, Uncommon, and Rare.
- I planned how a successful kick will send the item ID and rarity to GameManager, which will increment the matching item count and immediately update that category’s score in the HUD.
- I outlined how the Game Over screen will display the total when the timer reaches zero, using 1 point per Common item, 2 per Uncommon item, and 3 per Rare item.
  Link：https://docs.google.com/drawings/d/18tPrVe9w2xun7_xc4XZrYU94qmnqKGsJ_ilKItBDGIU/edit

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
