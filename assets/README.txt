Harvest Rush — sprite assets
============================

Drop your pixel-art PNGs (with transparency) in this folder using these exact names.
Anything missing is drawn as a colored placeholder shape at runtime, so the game always
runs even before the art is finished.

Required sprites (suggested sizes; they are scaled to fit):

  grass.png       80x80    tileable grass background
  dirt.png        110x110  soil / garden plot tile
  player.png      40x40    the farmer (top-down)
  carrot.png      ~80x80   carrot crop
  tomato.png      ~80x80   tomato crop
  pumpkin.png     ~80x80   pumpkin crop
  seeds.png       40x40    inventory icon for tool 1 (seed bag)
  water.png       40x40    inventory icon for tool 2 (watering can)
  sickle.png      40x40    inventory icon for tool 3 (sickle)

Notes:
- Crops are scaled up as they grow and dimmed when wilted, so a single sprite per crop
  is enough; you do not need separate growth-stage images.
- PNGs are decoded in C# with StbImageSharp and uploaded as SDL textures.
