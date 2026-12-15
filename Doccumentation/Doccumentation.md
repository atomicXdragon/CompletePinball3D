# CompletePinball3D Doccumentation

# Instructions

## Player Objective

The object of the game is to obtain as many points as possible by colliding the pinball with bumpers across the stage. This is done by launching the pinball using either the flippers or spring. Different bumpers are worth differing amounts of points, with more inconvenient to reach bumpers rewarding more points to compensate.

## Controls

Left Flipper - A or Left Arrow

Right Flipper - D or Right Arrow

Launch Ball via Spring - Spacebar (requires ball to be in spring area)

# Components

# Component 1 - Stage

## What is this Components purpose

This component exists to establish the pinball, stage which contains it, and interactable flippers which launch the ball. It makes significant usage of both scripting and input systems to launch the ball across the 3D space. Various assets are deeply configurable to allow for dynamic alterations, since this component is intended to function more as a baseline for future components to "latch onto" for functionality. Thus, the way it works is far more complex and detailed than any future components.

## How it works

The stage component is composed of The two flippers, basic stage layout, environment outside of the stage and the pinball itself. There are also invisible boxes which respawn the ball into the right side of the stage when it falls past the flippers, so the eventually implemented spring can launch it.

<img width="831" height="506" alt="image" src="https://github.com/user-attachments/assets/e8558656-6e64-404a-98de-1d669de578a3" />

The flippers at the bottom are constructed from two distinct parts. The flipper itself which uses Hinge Joints combined with scripting to bend from player inputs, and the mesh-less cube child object can only collide with the pinball to actually launch it. Since this cube is a child object, it follows the movement of the parent even if it has no collision with it directly due to layering.

<img width="358" height="331" alt="image" src="https://github.com/user-attachments/assets/0fb3d4bc-70c1-4039-967c-1893d80978e8" />

<img width="437" height="454" alt="image" src="https://github.com/user-attachments/assets/60ec3c3a-a52f-4242-a77c-9156a4ea4733" />

While allowing for the flippers to bend, the scripting declared various functions like "hitStrength" for example to allow for dynamic alternations to how powerfully they hit against the pinball. There are also various input values established to interact with the "inputSystems" component.

<img width="603" height="338" alt="image" src="https://github.com/user-attachments/assets/1e27ff1a-81ab-44e6-a393-b3bf24ab79cf" />
<img width="446" height="331" alt="image" src="https://github.com/user-attachments/assets/ca3f08e7-1874-4b6a-9eae-050c233e628b" />

I also added a sound variable in the off chance I decided to implement sound design later down the line.

Infront of the stage, as well as surrounding it, there are a series of invisible boxes which exist to contain the ball within the stage. I gave them basic Box colliders and made them incredibly thick to ensure the ball is contained. additionally, the boxes which respawn the player if the ball falls between the flippers have also been placed across multiple points outside of the stage as fail safes to ensure that the player is not softlocked and needs to reset.

<img width="652" height="318" alt="image" src="https://github.com/user-attachments/assets/63819944-371a-4d86-98f5-4687f6977495" />

Every single created object in the stage has been given a material, either sourced from OpenGameArt.org or created procedurally using Unity's built in material creator. Certain interactable objects have been given significantly higher reflection and shine to bring attention to them, like the Pinballs, Flippers and even the bumpers from Component 4.

<img width="317" height="488" alt="image" src="https://github.com/user-attachments/assets/d984c956-d6e2-401a-a829-a13e0d9b2627" />

For the stage itself, the geometry has basic box colliders and a low-detail material with contrasting colours to keep it distinct from the interactable elements. The walls exist to contain the ball as well as guide it to the bottom of the stage, to the player's detriment. Behind the walls of the stage is a background, which is composed identically to the invisible glass in front, except with a visible mesh.

<img width="362" height="424" alt="image" src="https://github.com/user-attachments/assets/1e3ac43a-acc8-4e57-8dae-c71ebb99687b" />

## How could this component be used

While it's basic form exists to contain a pinball which is launched by different components, each part could be repurposed to produce a different effect. For example, the hinge-joint component within the flippers could be recycled to create a looping obstacle in a platformer, which the player has to navigate past between cycles. Or it could be used to launch the player to reach different areas in a stage. The invisible boxes used for respawning the balls could also be adapted to function as teleporters for the player for fast-travel/shortcuts.

## How could this be improved

The alignment of the invisible respawners, as well as the glass keeping the ball in the stage could be aligned better as I have had moments where the pinball has clipped past the stage and somehow made it past the respawners. Additionally, there is no life mechanic related to the respawning, meaning that the game can be played indefinitely for now. But the addition of a life mechanic would add more agency and risk to the game. There could also be an applied material to the glass to make it partially visible, rather than completely invisible to convey the appearance of glass to the player.

# Component 2 - Spring

## What is this Components purpose

This component exists to launch the pinball on the off-chance it gets either launched to the right side of the stage, or falls between flippers and spawns above the spring. The spring is placed onto the right side of the "Stage" component, and only interacts with the pinball itself through the tagging system.

## How it works

The spring is composed out of an object called "SpringLanucher" which contains a script which launches any object tagged as "Ball" that enters it's box collider upon hitting the spacebar. There are various debug comments which exist to check the current state of the ball to ensure no issues.

<img width="401" height="463" alt="image" src="https://github.com/user-attachments/assets/5b4b4105-018d-42b0-873d-66320978260e" />


There is a variable called "LaunchForce" which controls the power used to launch the ball upward
The variable used to launch the ball from the spring is configurable, allowing 

## How could this component be used

## How could this be improved

The spring

# Component 3 - Points and UI

This component

# Component 4 - Bumper

Based on my scripting from the previous component, 
