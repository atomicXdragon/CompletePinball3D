# CompletePinball3D Doccumentation

# Instructions

## Player Objective

The object of the game is to obtain as many points as possible by colliding the pinball with bumpers across the stage. This is done by launching the pinball using either the flippers or spring. Different bumpers are worth differing amounts of points, with more inconvenient to reach bumpers rewarding more points to compensate.

## Controls
Operate flippers:
Left Flipper - A or Left Arrow

Right Flipper - D or Right Arrow


Launch Ball via Spring - Spacebar (requires ball to be in spring area)

# Components

## Component 1 - Stage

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


## Component 2 - Spring

The spring

## Component 3 - Points and UI

This component

## Component 4 - Bumper

Based on my scripting from the previous component, 
