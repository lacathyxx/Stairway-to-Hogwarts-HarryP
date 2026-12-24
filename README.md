# Stairway to Hogwarts

A walkable 3D space in Unity, inspired by the moving staircases of a magic school castle.
You walk through a dark entrance hall into a stair tower and try to reach the goal room.
Use a wand to turn two staircases, explore their different landings and find a route up.
Stand on a stair as it turns to ride it to the next landing.

## Authors
- Catharina Ahrens
- _(add team members)_

## Unity version
Unity 6 (6000.7.0f1), URP, build target: Web (WebGL)

## Locomotion
First-person walking gives you precise control on narrow stairs. Hold Space to bunny hop:
each landing carries your momentum into the next jump. Keep moving to build speed,
strafe in the air to steer, and release Space to return to walking on landing.
If you ever fall out of the castle, you are put back at the entrance or in the trophy room,
whichever is closer to where you last stood.

## Interaction
**Turn a staircase.** Press 1 to draw the wand, aim at a moving staircase's steps or rails
and left-click when the rails turn blue. Each cast moves it to the next stop. The lower
staircase has three stops, the upper one two. They stay put until you cast again.
You can cast from a landing or while riding. Press 2 to put the wand away.

**Open a door.** Look at a door and press E (or click with empty hands). Some doors are locked: they
rattle, a latch sound plays and a short message tells you why. The door to the trophy room on
the top floor swings open, and reaching the trophy room behind it is the goal.

## Interface
The interface answers two questions: where am I, and what can I do?
- Area name, top left: the room or level you are in, for example "Entrance hall" or
  "Stair hall, level 2". While you ride a staircase it shows which one.
- Goal line, below it: what you are looking for. Once you reach the trophy room it shows
  how long you took.
- Crosshair in the middle: a small dot that grows and turns gold when you look at a door
  you can open. The door itself lights up at the same time.
- Hotbar, bottom centre: a gold border marks the selected slot. Hand starts empty.
  With the wand equipped the crosshair gains a ring and the tip lights up in range.
- Prompt under the crosshair: shows how to cast or open a door, or "Click to continue"
  when the cursor is free.
- Messages at the bottom: what just happened, for example a locked door, a staircase that
  starts to move or where it now leads.
- Controls, bottom left: a short reminder of the keys.

## Controls
| Action | Key |
|---|---|
| Move / air strafe | W A S D |
| Jump / bunny hop | Tap / hold Space |
| Look around | Mouse |
| Equip wand / select empty hand | 1 / 2 (mouse wheel switches slots) |
| Rotate a staircase | Left click with the wand equipped |
| Open a door | E, or left click with empty hands |
| Release the cursor | Esc |
| Capture the cursor again | Left click |

## Credits
All structural pieces (floors, walls, windows, corner pillars, doors, stairs, railings, landings),
the display cases and trophies, and all decoration not listed below are our own work, built from
Unity primitives and our own scripts.

| Asset | Used for | Source | License |
|---|---|---|---|
| Textures Tiles026, Tiles028, Tiles074, Tiles089, Tiles143, Travertine002, Bricks066, Bricks112B, Bricks113A, Rock016 | Floors, walls, fire pedestals | ambientCG | CC0 |
| Mystic Monk Statue by vs431337 | Statues in the entrance hall | Sketchfab | Sketchfab Standard |
| Lamp 15 by Prince Obrymec | Wall lamps in the stair tower | Sketchfab | Sketchfab Standard |
| 20 paintings (public domain) | Portrait wall in the stair tower | The Metropolitan Museum of Art, Open Access | CC0 |
| Font Cardo by David J. Perry | Signpost texts | Google Fonts | SIL Open Font License |
| Rock/Metal Slide by Hansjörg Malthaner | Sound of the turning staircases, played at a lower pitch | OpenGameArt, [opengameart.org/users/varkalandar](http://opengameart.org/users/varkalandar) | CC-BY 4.0 |
| Mechanical Sounds by Brian MacIntosh (clank1) | Door latch sound | OpenGameArt, [opengameart.org/node/118336](https://opengameart.org/node/118336) | CC0 |

The gray masonry adapts [Bricks113A](https://ambientcg.com/view?id=Bricks113A); the worn stair finish combines [Tiles028](https://ambientcg.com/view?id=Tiles028) and [Rock016](https://ambientcg.com/view?id=Rock016) (ambientCG, CC0). The door finish uses the project's roof-beam texture. The night panorama and hinge creak were generated procedurally.

3D models were reduced in polygon count and texture size for the web build.

## Use of generative AI
We used Claude (by Anthropic) to plan the floor-plan sketches, explain the Unity setup,
write helper and editor scripts (in `Assets/Scripts`), and convert and optimise the 3D models.
It also helped us build and test the turning staircases and the door interaction and find the
free sound effects listed in the credits.
We used ChatGPT (OpenAI) to plan, implement and test the wand, its HUD and the manual staircase controls, and to create the two-slot hotbar, surface finishes, night sky and door creak.

## Links
- Web build: _(to do)_
- Repository: _(to do)_
