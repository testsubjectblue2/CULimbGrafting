# CU Limb Grafting

A Casualties Unknown mod that adds the ability to obtain and attach limbs from other sawians as an alternative to prosthetics.

## Requirements

- Casualties Unknown (full release) with BepInEx installed
- CUCoreLib `Nightly Build`

## Features 

There are currently four types of limbs, expie, milky, dune, and orange. These limbs can be obtained from breaking corpses, killing traders, buying from dune traders, and amputation. These limbs are similar in concept to prosthetic limbs and can be grafted on in place of a missing limb by completing a minigame. Grafting a limb requires 12 INT, tweezers, and a 25% durability medical suture. Limbs can also be broken down into three yellow flesh by using them in the inventory if desired.

Limbs come in two varieties, healthy and decayed. When attached, healthy limbs will have 50% muscle health and a broken bone plus bleeding on the connecting segment. They will heal normally. Decayed limbs will be necrotic when attached. This means they cannot heal and will rapidly spread infection and sepsis to the rest of the body. Necrosis can also occur if a limb's infection progress reaches 100%. Necrosis can only be reversed through the use of Anti-Necrotic serum which can be found from loot and traders like most other drugs.

As mentioned above, limbs have different stats and abilities depending on the sawian they came from. Below is a full list of all limb stats.

### Expie Limbs
- Baseline, no inherent advantages or disadvantages.

### Milky Limbs
**All Limbs**
- 2% insulation bonus (per limb segment)
**Per Leg**
- 15% mobility bonus
- -0.5 carry capacity (does not apply if you are playing as milky)
**Per Arm**
- -15% strength
- The ability to use marksmen hotkeys when a gun is being used by that hand.

### Dune Limbs
**All Limbs**
- 0.2 armor
- -3.333% insulation (adds up to -50% for all dune limbs)
**Per Leg**
- -5% mobility
- 0.5 carry capacity
**Per Arm**
- 25% strength

### Orange Limbs
**All Limbs**
- 1% insulation (per limb segment)
- 50% more resistant to broken bones and dislocations
**Per Leg**
- 0.25 carry capacity
**Per Arm**
- 15% strength

To aid with item handling between different limbs, this mod adds a hotkey to instantly switch your main hand. Bound to "V" by default and can be changed in the controls settings tab.

This mod also makes max blood volume non-cosmetic. Max blood volume is decreased by having dismembered or prosthetic limbs.

## Build

1. Open the project in Visual Studio or JetBrains Rider. (Or any other IDE)
2. Build `ProjectFiles/CULimbGrafting.csproj` via Ctrl + Shift + B (`dotnet build`)

## Credits

- All code and assets were written and created by me. No AI was used in any part of this project's development.
- Huge thanks to jimmyking9999999 for their creation and maintenance of CUCoreLib, their incredibly helpful guide, and the template used to start this project.