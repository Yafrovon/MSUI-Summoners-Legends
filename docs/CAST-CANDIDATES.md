# Which moves could become cast spells

Status: **approved for building ("Build all 136", Nico, 19 December 2026); all 136 are built (Human Wizard 4, approved by Nico as the standard; the other 132 built to it and not yet judged by him).** A first attempt at all 136 on shared builders was withdrawn the same day as copies and flat. The state of the work is in [the product specification](PRODUCT-SPEC.md#cast-spells--19-december-2026). The B list is still his to call.

Original status: proposal, 19 December 2026. Nico: "Lets now have you go through and identify which skills we can move to casts. No need for us to change the icons, rather, as we said, we can retire the spell effect but keep it for later."

## What this is

Almost every one of the 624 moves built before the support package has a cast that is an object: a thing that rises, acts and sinks. That came from quality rule 4, not from the moves. Many icons show no object at all. The Human Wizard's basic is painted as a "blue comet from wizard fingers" and is cast as a dart. Its second skill is painted as a "frost nova" and is cast as a crystal snowflake that stands on the floor.

I read all 624 against their icons and sorted them:

| | Moves | Meaning |
|---|---:|---|
| **A · move to a cast** | 136 | The icon shows a spell leaving the caster, and today's object is not in the icon |
| **B · could go either way** | 68 | The icon shows both, or the object was approved by you, or the cast already shows what the icon shows |
| **Keep** | 420 | The icon is an object, a trap, a cage, a falling body or a blow, or the unit runs in and strikes |

Nothing changes but the effect. Name, icon, rule and numbers stay. The object cast is retired to the shelf and stays in the code and in the catalogue (`python tools/cast_catalogue.py`), free to be given to another move later.

## How I judged

- **A cast** is something the unit throws, breathes, shouts or reaches out with: nothing rises from the floor. An **object** is something that stands on the stage.
- A move is an **A** when its icon shows the caster doing it ("claw casting pale orb", "werewolf howling", "hand stealing a spiral") and today's cast is a prop I invented to satisfy rule 4 (a hoard coin, a clawed waystone, an open tome).
- A move **stays an object** when the icon is one: a web, a cocoon, a cage, a clock, a banner, a totem, a meteor.
- **Every run-in attack stays.** All 196 moves where the unit runs in and strikes are untouched, so physical attacks keep their share.
- **The 100 family signatures stay** unless noted: you approved their subjects on 19 December, and your favourites (the moon, the rock pile, Garr's two) are among them. Nine Mage signatures with energy icons are listed under B for you to call.
- **No family becomes all casts.** The most affected is Peak Drake, with 4 of its 6 moves. It keeps two as objects.

## The A list at a glance

| By role | Moves | | By slot | Moves |
|---|---:|---|---|---:|
| Mage | 40 | | S1 basic | 34 |
| Hex | 36 | | S2 | 96 |
| Healer | 28 | | S3 signature | 6 |
| Hunter | 22 | | | |
| Guard | 10 | | | |

68 of the 100 families have at least one A. The Mage, Hex and Healer families carry 104 of the 136.

So that they do not all look alike, the casts fall into eight kinds, and inside a kind each takes its look from its own icon:

| Kind | A moves | What it is |
|---|---:|---|
| Bolt | 34 | One missile from the hand or mouth to one foe. Each family's own: a comet, a bubble, a curse eye, a firefly, a spark. |
| Volley | 11 | Several missiles thrown one after another across the enemy line, each landing twice as the rule does. |
| Nova | 11 | A ring that bursts outward from the caster and passes over every foe. |
| Blast | 22 | A gust, wave, spray or touch pushed from wing, mouth or hand. Wind bends the grass on its way. |
| Voice | 18 | The unit itself howls, roars or shouts. Rings leave its own mouth and wash over its party. No prop. |
| Drain | 18 | A line fastens on the foe and something bright runs back along it to the caster. |
| Mist | 10 | A cloud or breath that rolls across the floor and settles over the enemy. |
| Ray | 12 | Light, water or wind from the healer's hands to each ally: a beam, a rain, a spiral. |

## A · move to a cast

"Cast today" is the object that would be shelved.

### Bolt · 34

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Human Wizard | Spark | S1 | Blue comet from wizard fingers | dart |
| Murloc Tidecaller | Spark | S1 | Teal webbed fingers firing bubble bolt | pufferfish bubble |
| Wind Spirit | Spark | S1 | Wispy hand launching gold star | dandelion clock |
| Felhound Keeper | Hex | S1 | Horned demon dog green curse | chain leash |
| Dragon Guardian | Spark | S1 | Blue dragon claw casting pale orb | hoard coin |
| Naga Siren | Spark | S1 | Siren's violet lightning pearl | spark eel |
| Thorn Satyr | Hex | S1 | Ram horn curse smoking violet | curled ram horn |
| Scarlet Inquisitor | Hex | S1 | Red hood stern inquisitor glowing eyes | wax seal stamp |
| Stone Basilisk | Hex | S1 | Green reptile eye firing gold curse | forked stone tongue |
| Grove Dryad | Spark | S1 | Leaf wand casting yellow firefly | firefly |
| Lost Banshee | Hex | S1 | White ghost curse in teal fire | silver locket |
| Brine Hydra | Spark | S1 | Teal lizard mouth firing water bolt | salt cube |
| Cloud Serpent | Spark | S1 | White whiskered serpent launching lightning | whisker pair |
| Forest Grell | Hex | S1 | Green goblin imp curse eyes | sticky burr |
| Glade Keeper | Spark | S1 | Antler staff casting green spark | antler sprig |
| Hive Oracle | Hex | S1 | Violet compound eye casting a curse | faceted lens |
| Dune Scorpid | Hex | S1 | Scorpion tail dripping green curse | hollow molt |
| Hive Grub | Hex | S1 | White grub mouth cursing | wax pellet |
| Grove Hippogryph | Spark | S1 | Jade feather firing gold bolt | flight quill |
| Cinder Imp | Spark | S1 | Red claw shooting orange spark | tinder match |
| Veil Dancer | Hex | S1 | Violet veil and hypnotic eyes | lacquer fan |
| Wandering Shade | Hex | S1 | Black ghost hand casting purple eye curse | shadow hand |
| Restless Spirit | Spark | S1 | Pale spirit ball with comet tail | wisp |
| Hatchling | Spark | S1 | Tiny red dragon spark | smoke ring |
| Peak Drake | Spark | S1 | Gold drake lightning mouth | charged hailstone |
| Flame Channeler | Spark | S1 | Flame from robed hand | ember beads |
| Tempest | Spark | S1 | Electric blue tornado spark | ball lightning |
| Sapling | Spark | S1 | Glowing seed with light trail | samara seed |
| Thorn Lasher | Hex | S1 | Purple thorn whip casting curse | spiked burr |
| Moon Owl | Spark | S1 | Crescent shaped magic spark | sickle feather |
| Sea Serpent | Spark | S1 | Turquoise dragon spitting water | black pearl |
| Flamewalker | Hex | S1 | Lava serpent evil eye | obsidian tear |
| Sun Priest | Spark | S1 | Sun staff shooting a golden bolt | spinning sun-coin |
| Spellbinder | Spark | S1 | Arcane violet missile | mirror card |

### Volley · 11

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Human Wizard | Arcane Missiles | S2 | Three purple crystal missiles shooting right | crystal missiles |
| Sunscale Raptor | Sun Spikes | S2 | Gold spikes of light shooting forward | sail frill |
| Centaur Skirmisher | Barbed Rain | S2 | Cluster of barbed arrows raining down | fringed quiver |
| Brine Hydra | Brine Spit | S2 | Three flying water globes | sunlit brine globes |
| Cloud Serpent | Arc Spines | S2 | Lightning arrows from forked cloud | forked cloudlet |
| Thunder Lizard | Volt Spines | S2 | Spiny back shooting sparks | dorsal plates |
| Cinder Imp | Firecrackers | S2 | Cluster of bursting fire sparks | firecracker string |
| Hatchling | Spark Spit | S2 | Three flames from baby dragon | milk teeth |
| Flame Channeler | Cinder Bolts | S2 | Triple blazing darts | cinder orrery |
| Sea Serpent | Sea Spears | S2 | Water arrows in formation | swordfish |
| Farstrider | Split Shot | S2 | Three arrows diverging from a bow | splitting great-arrow |

### Nova · 11

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Human Wizard | Nova | S2 | Icy violet snowflake nova | crystal snowflake |
| Dragon Guardian | Nova | S2 | Dragon ice crystal nova | sapphire spill |
| Scarlet Inquisitor | Nova | S2 | Red spiked energy nova | morning star |
| Lost Banshee | Nova | S2 | Expanding purple ghostly shockwave | weeping harp |
| Brine Hydra | Nova | S2 | Salty blue water explosion | halite pillar |
| Cinder Imp | Nova | S2 | Burst of fire shards | glass bubble |
| Hatchling | Nova | S2 | Fireburst hatching eggshell | straw nest ring |
| Peak Drake | Nova | S2 | Ice shockwave on mountain | snow cornice |
| Flame Channeler | Nova | S2 | Glowing orange starburst | sealing wax and signet |
| Flamewalker | Nova | S2 | Magma nova | pillow lava |
| Spellbinder | Nova | S2 | Cyan crystal explosion | geode |

### Blast · 22

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Murloc Tidecaller | Tide Rush | S2 | Turquoise wave curling into an arrow | driftwood waterwheel |
| Storm Harpy | Gust | S2 | Turquoise gust curved feather | feather twister |
| Wind Spirit | Fair Wind | S2 | Two wind spirals lifting leaves | leaf kite |
| Naga Siren | Surf Dance | S2 | Cresting waves with golden music notes | shell tambourine |
| Sunscale Raptor | Gust | S2 | Yellow feather cutting wind | sun plume |
| Stone Basilisk | Stone Spit | S2 | Lizard head spitting gravel | stone mortar |
| Carrion Kite | Gust | S2 | Gray vulture wing spinning wind | dust devil |
| Brine Hydra | Caustic Spray | S2 | Three heads spitting acid | caustic anemone |
| Highland Wyvern | Gust | S2 | Ochre windswept dragon wing | membrane wing |
| Cloud Serpent | Gust | S2 | Cyan swirling clouds | cloud roll |
| Glade Keeper | Forest Wind | S2 | Leaves spiraling on a breeze | maple keys |
| Sand Scarab | Sand Blast | S2 | Golden sand blasting away shield | spinning top |
| Thunder Lizard | Gust | S2 | Orange frill lizard spitting wind | ribbed frill |
| Alchemist Slime | Dissolve | S2 | Metal helmet melting in acid | porcelain bath |
| Grove Hippogryph | Swift Flight | S2 | Spread eagle wings soaring | feather kite |
| Cave Bat | Gust | S2 | Flapping purple bat wings | roost lintel |
| Restless Spirit | Spirit Walk | S2 | Glowing blue ghost footprints | obsidian stepping stones |
| Peak Drake | Wing Buffet | S2 | Dragon wing gust shatters shield | ice lens |
| Tempest | Gust | S2 | White wind blast | storm sail |
| Plainstrider | Gust | S2 | Pink feathered wind | feather dust-devil |
| Sea Serpent | Gust | S2 | Cresting wave with fin | sail fin |
| Flamewalker | Molten Touch | S2 | Glowing hand melting plate armor | smelter's tongs |

### Voice · 18

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Riverpaw Gnoll | War Yip | S2 | Snarling spotted hyena barking to sky | bone chime pole |
| Dire Wolf | Howl | S2 | Blue wolf howling under moon | fang cord |
| Forest Bear | Deep Growl | S2 | Roaring grizzly with gold breath | hollow log |
| Storm Harpy | Siren Shriek | S3 | Screaming bird radiating circles | wing-bone flute |
| Feral Worgen | Howl | S2 | Black werewolf howling into eclipse | clawed waystone |
| Ogre Brute | Belly Laugh | S2 | Laughing tusked ogre with sonic rings | belly plate |
| Jungle Silverback | Chest Beat | S2 | Silver gorilla pounding chest | slit log drum |
| Grave Ghoul | Howl | S2 | Ghoul shrieking with toxic breath | iron grave railings |
| Cliff Giant | Mountain Call | S2 | Roaring living mountain | marble alphorn |
| Stone Gargoyle | Howl | S2 | Screaming gargoyle head with purple moonlight | stone pipe organ |
| Swarm Gladiator | Rally | S2 | Bronze insect gladiator shouting in red | arena trophy |
| Plains Kodo | Herd Call | S2 | Roaring armored rhino | bullroarer |
| Plague Hound | Howl | S2 | Green hound howling fumes | kennel |
| Ancient Protector | Forest Cry | S2 | Ancient tree with roaring face | hollow trunk |
| Laughing Hyena | Howl | S2 | Spotted hyena laughing | knucklebone rattle |
| Jungle Tiger | Howl | S2 | Gold black stripe tiger head howling | jungle gong |
| Alpine Wendigo | Snow Roar | S2 | Roaring white horned beast | alphorn |
| Berserker | Rally | S2 | Red berserker shouting with fire aura | trophy pole |

### Drain · 18

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Human Wizard | Spellsteal | S2 | Blue hand stealing a spiral from a tome | open tome |
| Storm Harpy | Wind Theft | S2 | Hooked bird claw stealing a whirlpool | slag talon |
| Feral Worgen | Manhunter | S2 | Glowing wolf eyes trailing ghost fire | game bag |
| Felhound Keeper | Soul Leech | S3 | Green tongues pulling out a spirit | hound feelers |
| Dreadlord | Mind Thief | S2 | Demonic purple hand gripping a glowing brain | puppet crossbar |
| Jungle Stalker | Night Prowl | S3 | Purple stalking panther trailing red light | black orchids |
| Thorn Satyr | Spirit Tap | S2 | Red horn drinking glowing spirit wisps | banded drinking horn |
| Lost Banshee | Echo Theft | S2 | Pale ghost sucking in music notes | ear trumpet |
| Forest Grell | Sap Feast | S3 | Fanged leaf drinking a red drop | golden sundew |
| Hive Oracle | Mind Tap | S2 | Glowing purple eye with swirling energy | antenna pair |
| Alchemist Slime | Ooze Tap | S2 | Slime tentacle absorbing a blue orb | glass siphon coil |
| Cinder Imp | Flame Feed | S3 | Imp drinking fiery soul | wick lamp |
| Wandering Shade | Essence Theft | S3 | Black hands catching white spirit | sash window |
| Plague Walker | Septic Touch | S2 | Green skeletal hand reaching | soiled bandage |
| Peak Drake | Thin Air | S2 | Mountain air spiraling inward | flag cairn |
| Tempest | Eye of Wind | S2 | Spiral eye of a hurricane | twister funnel |
| Laughing Hyena | Mockery | S2 | Laughing hyena with spiral eyes | sinew lariat |
| Spellbreaker | Mana Burn | S2 | Arcane energy draining into a gauntlet | siphon gauntlet |

### Mist · 10

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Troll Magi | Blight | S2 | Purple poison bubbling skull cloud | tooth rattle |
| Felhound Keeper | Blight | S2 | Toxic green smoke claw | fel trough |
| Dreadlord | Carrion Breath | S2 | Horned mouth spewing black bats | organ pipes |
| Forest Grell | Spore Pouch | S2 | Puffball mushroom releasing spores | giant puffball |
| Hive Oracle | Blight | S2 | Green pollen cloud from hive | pollen sacs |
| Dune Scorpid | Blight | S2 | Black scorpion in toxic dark cloud | buried jar |
| Plague Hound | Rot Breath | S2 | Dog head breathing green mist | slop trough |
| Plague Walker | Blight | S2 | Green zombie head in plague cloud | dead-cart |
| Bog Giant | Rot Spores | S2 | Green cloud of flying spores | cattail stand |
| Flamewalker | Sulfur Cloud | S2 | Green eruption from lava vent | sulfur crystal cluster |

### Ray · 12

| Family | Move | Slot | The icon shows | Cast today |
|---|---|---|---|---|
| Murloc Tidecaller | Mend | S2 | Cupped fins around glowing green water droplet | glass float |
| Murloc Tidecaller | Salt Wash | S2 | Sea spray washing a pearl | salt crystals |
| Wind Spirit | Clear Skies | S2 | Sun on white parted clouds | cloud gate |
| Wind Spirit | Mend | S2 | Green healing wind spiral | glass wind chime |
| Naga Siren | Pearl Song | S2 | Open shell radiating light beams | pearl string |
| Glade Keeper | Mend | S2 | Two golden leaves around healing light | cupped leaves |
| Restless Spirit | Mend | S2 | Healing green wisps circling | wayside shrine |
| Sapling | Mend | S2 | Smiling sapling surrounded by green sparkles | garden cloche |
| Sapling | Fresh Rain | S2 | Rain washing a small green sprout | watering can |
| Moon Owl | Moon Bath | S2 | Moon beam on white feather | obsidian birdbath |
| Sun Priest | Mend | S2 | Glowing hands healing small sun | sundial |
| Sun Priest | Sun Bath | S2 | Golden sunlight purifying a chalice | burning glass |

## B · could go either way

Yours to call. "Kind" is what it would become.

| Family | Move | Slot | The icon shows | Cast today | Kind | Why it is not an A |
|---|---|---|---|---|---|---|
| Human Wizard | Stormfront | S3 | Lightning tornado under dark blue cloud | thundercloud | Lightning | Family signature: a thundercloud is already weather |
| Troll Magi | Bad Mojo | S2 | Grinning shrunken head with glowing eyes | cauldron | Mist | A cloud that rolls over the enemy |
| Troll Magi | Blood Rite | S3 | Crimson blood orb inside curved tusks | offering bowl | Drain | Life drawn back to the caster |
| Dire Wolf | Night Feast | S3 | Crimson dripping fangs under the moon | kill stone | Drain | Life drawn back to the caster |
| Murloc Tidecaller | Life Current | S3 | Winged fish rising through a shaft of light | great flying fish | Ray | Light from above |
| Mine Spider | Hex | S1 | Green spider fangs dripping venom | venom sling | Bolt | The icon shows a body part more than a spell |
| Mine Spider | Egg Burst | S2 | Cracked green egg sac leaking venom | hanging egg sac | Mist | A cloud that rolls over the enemy |
| Mine Spider | Silk Siphon | S2 | Thick cocoon draining glowing energy | beaded dragline | Drain | The icon is a cocoon |
| Storm Harpy | Spark | S1 | Charged golden harpy claw | forked thorn twig | Bolt | The icon shows a body part more than a spell |
| Storm Harpy | Quill Storm | S2 | Pointed flight feathers hurtling down | quill harrow | Volley | The missiles are quills, which is an object too |
| Feral Worgen | Full Moon | S3 | Huge red moon above black fangs | marble wellhead | Drain | Life drawn back to the caster |
| Dreadlord | Hex | S1 | Purple vampiric horned skull | signet seal | Bolt | The icon shows a body part more than a spell |
| Dragon Guardian | Starfall | S3 | Falling starlight comets against dark blue | star | Breath | Family signature approved as an object on 19 December |
| Dragon Guardian | Scale Volley | S2 | Blazing dragon scales flying as arrows | shed scales | Volley | The missiles are scales, which is an object too |
| Naga Siren | Mend | S2 | Green healing conch shell underwater | kelp fronds | Ray | The icon is a shell |
| Thorn Satyr | Blight | S2 | Infected thorny brambles lime | canker rosebush | Mist | A cloud that rolls over the enemy |
| Thorn Satyr | Night Sap | S3 | Thorny purple flower dripping blood | sunthistle | Drain | Life drawn back to the caster |
| Scarlet Inquisitor | Scourge | S2 | Burning three tailed flail | knotted scourge | Mist | A cloud that rolls over the enemy |
| Stone Basilisk | Toxic Hide | S2 | Green poison oozing through stony scales | scaled hide dome | Mist | A cloud that rolls over the enemy |
| Carrion Kite | Carrion Feast | S3 | Vulture wings around red skull | vulture kettle | Drain | Life drawn back to the caster |
| Marsh Crocolisk | Swallow | S3 | Reptile throat gaping under water | throat sac | Drain | Life drawn back to the caster |
| Marsh Crocolisk | Undertow | S2 | Green whirlpool dragging down a boot | whirlpool float | Drain | Something drawn out of the foe to the caster |
| Grove Dryad | Mend | S2 | Luminous green flower cradled by vines | lotus | Ray | The icon is a flower |
| Grove Dryad | Dew Drop | S2 | Dew dripping from a green leaf | dew leaf | Ray | The cast already shows the leaf and its dew |
| Lost Banshee | Grieving Veil | S3 | Tattered violet veil with bright tear | beaded veil | Drain | Life drawn back to the caster |
| Brine Hydra | Three currents | S3 | Three hydra dragon heads breathing turquoise streams | hydra | Breath | Family signature approved as an object on 19 December |
| Quillboar Scout | Spine Fan | S2 | Flying fan of ivory quills | quill crest rack | Volley | A flight of missiles |
| Highland Wyvern | Venom Tail | S2 | Curved purple stinger leaking liquid | venom caltrops | Mist | A cloud that rolls over the enemy |
| Highland Wyvern | Blood Sting | S3 | Barbed tail impaling a heart | obsidian heart | Drain | Life drawn back to the caster |
| Clockwork Walker | Rocket Salvo | S2 | Cluster of little rockets | rocket rack | Volley | A flight of missiles |
| Granite Watcher | Stone Glare | S2 | Single glowing eye in granite | lidded watch-stone | Ray | A glare |
| Cloud Serpent | Forked current | S3 | Forked blue and white chain lightning | lightning rods | Lightning | Family signature approved as an object on 19 December |
| Hive Wasp | Toxic Jab | S2 | Bee stinger dripping acid | needle sac | Mist | A cloud that rolls over the enemy |
| Hive Wasp | Drone Dart | S2 | Three winged dart insects | drone trio | Volley | The missiles are insects |
| Thunder Lizard | Spark | S1 | Electric blue reptile jaws | horn spark gap | Bolt | The icon shows a body part more than a spell |
| Thunder Lizard | Walking storm | S3 | Horned lizard surrounded with thunderbolts | weathervane | Lightning | Family signature approved as an object on 19 December |
| Thunder Lizard | Static Field | S3 | Sphere of blue electricity | storm globe | Lightning | A cage of lightning |
| Spineback | Spine Shot | S2 | Line of sharp black quills | quill crest | Volley | A flight of missiles |
| Alchemist Slime | Hex | S1 | Bubbling green slime with eyes | corked vial | Bolt | The icon is the slime itself |
| Alchemist Slime | Blight | S2 | Fuming purple flask | bulb atomizer | Mist | A cloud that rolls over the enemy |
| Alchemist Slime | Assimilate | S3 | Skull inside green ooze | jelly mould | Drain | Life drawn back to the caster |
| Hive Grub | Blight | S2 | Squirming grubs in green bile | wormy windfall | Mist | A cloud that rolls over the enemy |
| Grove Hippogryph | Mend | S2 | Green wings around glowing heart | down nest | Ray | Healing light or water from the hands |
| Cave Bat | Crimson Wing | S3 | Blood red bat with spread wings | bat | Drain | Life drawn back to the caster |
| Cave Bat | Fever | S2 | Bats emerging from sickly skull | fever candle | Mist | A cloud that rolls over the enemy |
| Cinder Imp | Kindling | S3 | Red imp blowing wildfire | bonfire | Breath | Family signature approved as an object on 19 December |
| Wandering Shade | Haunt | S2 | Ghostly hands reaching from mirror | wardrobe | Drain | Hands reach from a mirror |
| Restless Spirit | Release | S2 | Shackles shattering in light | skeleton key | Ray | The icon is shackles |
| Stitched Horror | Devour | S3 | Huge stitched mouth opening | stitched maw | Drain | Life drawn back to the caster |
| Crypt Weaver | Hex | S1 | Black spider biting skull | silk spindle | Bolt | The icon shows a body part more than a spell |
| Crypt Weaver | Brood Burst | S2 | Baby spiders emerging from egg | burial urn | Mist | A cloud that rolls over the enemy |
| Plague Walker | Hex | S1 | Green rotting bandaged hand | leper's clapper | Bolt | The icon shows a body part more than a spell |
| Plague Walker | Blighted Soil | S3 | Graveyard with red rising spirits | marble headstones | Drain | The icon is a graveyard |
| Peak Drake | Sky fire | S3 | Dragon flying over snowy peaks breathing fire | peak | Breath | Family signature approved as an object on 19 December |
| Flame Channeler | Cinder wheel | S3 | Spinning wheel of raging fire | pinwheel | Breath | Family signature approved as an object on 19 December |
| Tempest | Updraft | S3 | Blue elemental ascending inside cyclone | windmill | Lightning | Family signature approved as an object on 19 December |
| Tempest | Sky Cage | S3 | Cage made of lightning in clouds | squall ring | Lightning | A cage of lightning |
| Thorn Lasher | Blight | S2 | Sickly green wilted bud | drooping bud | Mist | A cloud that rolls over the enemy |
| Thorn Lasher | Red Blossom | S3 | Blood red flower with teeth | ivory pitcher plant | Drain | Life drawn back to the caster |
| Moon Owl | Night Flight | S2 | Owl flying across a moon | feather mobile | Blast | A wave or wind that carries allies on |
| Moon Owl | Mend | S2 | Snowy white owl wings around jade moon | jade egg | Ray | Healing light or water from the hands |
| Laughing Hyena | Scavenger | S3 | Glowing bone in a toothy grin | meat-drying rack | Drain | Life drawn back to the caster |
| Sea Serpent | Undercurrent | S2 | Drowning anchor in a whirlpool | kelp windlass | Drain | Something drawn out of the foe to the caster |
| Berserker | Bloodlust | S3 | Roaring red face with fangs | torc post | Drain | Life drawn back to the caster |
| Corsair | Grapeshot | S2 | Smoking pistol firing cluster shot | brass blunderbuss | Volley | A flight of missiles |
| Sun Priest | First Light | S3 | Sunrise behind an open book | lectern book | Ray | Light from above |
| Farstrider | Hunter Eye | S2 | Golden eye in a crosshair | obsidian ring-sight | Ray | A glare |
| Spellbinder | Disenchant | S2 | Magic circle cracking in half | ward-breaker ring | Blast | The cast already shows the cracking circle |

## Keep · 420

| Reason | Moves |
|---|---:|
| The unit runs in and strikes | 196 |
| An object, trap, cage or falling body | 90 |
| Family signature, subject approved on 19 December | 58 |
| An object, trap or blow | 19 |
| A shield is an object | 16 |
| A sign or object | 15 |
| A banner or standard | 8 |
| A tool or blow | 7 |
| The icon is the banner | 1 |
| The icon is the fetish | 1 |
| A thrown boulder is an object | 1 |
| A web is an object | 1 |
| The icon is the horn | 1 |
| The hound bites the spell | 1 |
| A root from the ground | 1 |
| A bell is an object | 1 |
| Quicksand is a place | 1 |
| The grub bites a leaf | 1 |
| The icon is the scroll the cast already shows | 1 |

## What building it takes

- **136 casts**, built by me alone, one by one. My first estimate, that a thrown spell is half the work of an object, was wrong and led to the withdrawn attempt: a cast spell needs a modelled body like any other (rule 17).
- A voice cast needs one new skeleton: rings from the unit's own mouth. A nova needs one: a ring from the caster outward.
- Each is filmed and looked at, as the 72 were. Thrown spells were specks at first and are drawn 1.7 times larger; that lesson is already in the skeleton.
- Suggested order: the 34 basics first, since a basic is the move a player sees most; then the Mage and Hex second skills; then voices and heals.

## Decisions for Nico

1. Build the 136 A moves as casts, or a smaller first cut (the 34 basics)?
2. Any of the B list to move up, above all the nine Mage family signatures with energy icons (Stormfront, Starfall, Three currents, Forked current, Walking storm, Kindling, Sky fire, Cinder wheel, Updraft)?
3. Arrow volleys (Barbed Rain, Split Shot, Sun Spikes) are shots from the unit's own bow, not spells. I listed them under Volley because they are thrown, not stood on the floor. Keep them there?
