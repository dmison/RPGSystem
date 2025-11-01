# Dev Journal

## 21st August 2025

switch to rpg mechanics system inspired by Citizen Sleeper

inspired by ink

decoupled from other systems

elements
 - actions
 - clocks
 - locations
 - character
    - attributes
    - skills
    - name etc


stretch goal 
    - node graph editor for design


first demo

- hardcode setup?

- simple demo ui
 - prefabs for
    - location
    - action
    - clock
    - character


decisions to be made:
 - attributes
 - skills
 - demo setting 
 - how will action economy work?  dice like Citizen Sleeper?
 - 
 
 ## 24th August 2025

 

 ## 28th August 2025

Expression Parser: https://openupm.com/packages/com.potatointeractive.eval/

YAML: https://assetstore.unity.com/packages/tools/integration/yamldotnet-for-unity-36292

## 3rd September

 - implement 

## 8th September

I have basic YAML parsing implemented with a tiny subset of the world model, 
just the variables & locations, no actions or clocks.

Generate basic world of tiles based on locations & simple 3rd person controller.

- [x] location prefab (floor & label, area collider)
- [x] layout location prefabs in grid (square root round up)
- [x] 3rd person controller + capsule (movement code from HostileGrounds)

## 11th September

- [x] load yaml from file

using resource loading for convenience - preferred solution is asset bundling

## 16th September

- ~~[ ] spawn player in location 0~~
- [x] location prefab collider should set game state of "player location to its ID"
- [x] load variables into eval context

## 17th September

- [x] add clocks into data - no results yet
- [x] very basic clock display for active location

## 18th September

 - [x] display more location info, with clocks being an aspect of that
 - [ ] display actions

### presentation

 - reading in yaml via Resources - AssetBundles would be preferred but more work
 - using Eval prefixing instead of TypeConvertors in YamlDotNet
 - configured variables injected into Evalulator context
 - locations + clocks, just basic
 - demo game
   - generated content in scene from data - location prefabs
   - 

 - additional: custom data in location

todo:

 - actions
 - feed variables in
 - delegates for variable changes
 - location custom data
 - cycling for clocks
 - 