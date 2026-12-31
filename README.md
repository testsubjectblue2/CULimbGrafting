# CU Limb Grafting

A Casualties Unknown mod that adds the ability to obtain and attach limbs from other sawians as an alternative to prosthetics.

## Requirements

- Casualties Unknown (full release) with BepInEx installed
- CUCoreLib `Nightly Build`

## Features 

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

## Build

1. Open the project in Visual Studio or JetBrains Rider. (Or any other IDE)
2. Build `ProjectFiles/CULimbGrafting.csproj` via Ctrl + Shift + B (`dotnet build`)

## Credits

- All code and assets were written and created by me. No AI was used in any part of this project's development.
- Huge thanks to jimmyking9999999 for their creation and maintenance of CUCoreLib, their incredibly helpful guide, and the template used to start this project.