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

While allowing for the flippers to bend, the scripting declares various functions like "hitStrength" for example, which allow for dynamic alternations to how powerfully they hit against the pinball. There are also various input values established to interact with the "inputSystems" component. The scripting for the flippers, as well as the input manager is stored in an empty object separately to provide clarity.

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

The spring is composed out of an empty gameobject called "SpringLanucher" which contains a script that only launches an object that's tagged as "Ball" when enters it's box collider and spacebar is pressed. There are various debug comments which exist to check the current state of the ball to ensure no issues.

<img width="401" height="463" alt="image" src="https://github.com/user-attachments/assets/5b4b4105-018d-42b0-873d-66320978260e" />

There is a variable called "LaunchForce" which controls the power used to launch the ball upward. This variable is used in the calculation for how intense the upward transformation on the Pinball is, with the force of the Impulse being multiplied by LaunchForce.

<img width="554" height="58" alt="image" src="https://github.com/user-attachments/assets/fa33f170-9552-4311-a0f1-a3d7365f6297" />

The LaunchForce variable used in launching the pinball from the spring is also set to be public to make it configurable, allowing for the user to increase or decrease the force used in the transformation.

Within the "SpringLauncher" gameobject, there is another object named "SpringModel" which contains the actual model for the spring, composed from a cylinder with slightly altered geometry and a red, reflective texture.

<img width="125" height="173" alt="image" src="https://github.com/user-attachments/assets/6b41412f-2ee7-42f0-87a8-d0abe6d0cb7b" />

Back to the "SpringLauncher" object, it has an additional box collider which has been displaced to be both above and slightly clipping into the top of the "SpringModel" object. This is used for detection of the pinballs collider, and is set to "Is Trigger".

<img width="372" height="317" alt="image" src="https://github.com/user-attachments/assets/aea8d47e-27a7-41ce-b4ac-c5995df716e2" />

<img width="252" height="73" alt="image" src="https://github.com/user-attachments/assets/c43fad33-b333-43dd-af7d-089d7b776641" />

## How could this component be used

In context, the spring is used to launch the pinball back into the middle of the stage. This could also be reused for launching projectiles or other items across a 3D environment. The gameobject tag detection allows for the target to be curated by the developer, meaning this could even be used for something like launching particles for exciting visual effects, while not affecting the player directly.

## How could this be improved

The spring's model was constructed from a cylinder and thus it has the collider of a capsule. This shape however allows for the pinball to roll in the corners, wedging itself between the glass, the spring and the walls. While this doesn't stop the pinball from being launched, it increases the likely hood of clipping issues and could be replaced with a basic box collider to fit perfectly in the box-like shape to the right of the stage.

# Component 3 - Points and UI

## What is this Components purpose

This component displays the player's current "points" value in the form of UI elements placed on the top left of the screen. This gives the player a fairly clear goal (gaining points), as well as providing some textual information to contrast against the complex physics interactions. 

## How it works

I first created a canvas to contain the UI elements I planned on making. I set the UI scale mode to also scale with screen size, allowing compatibility with any resolution.

<img width="727" height="727" alt="image" src="https://github.com/user-attachments/assets/e3b3f807-5f2f-4930-b3cc-55231a31f8b1" />

Within the UI gameobject, I created a Panel gameobject and anchored it to the top-left of the display. I also scaled it to ensure it did not cover too much of the screen.

<img width="284" height="409" alt="image" src="https://github.com/user-attachments/assets/3bd84bf5-32a9-4a98-bc41-ba73a6ab0b2c" />

Thirdly, within that panel I placed a TextMeshPro UI object named "TextScore" which I then update via scripting with the current value for the player's score. The text itself was aligned to the centre of the panel parent, and a gradient was applied to make it pop.

<img width="354" height="89" alt="image" src="https://github.com/user-attachments/assets/464e8183-4ac5-4f15-8be4-55f897d05373" />

Lastly, an empty gameobject was created named "ScoreManager" which contained a script by the same name. This script is how I updated the value in TextScore to display the total gained points. I also added a place to add text, in case I felt like adding text on-top of the points value (for example, having it say "Score: 9999").

<img width="967" height="446" alt="image" src="https://github.com/user-attachments/assets/978bcc66-4f6c-4ab7-8203-74dccbc37b8a" />

## How could this component be used

The scripting and objects are used to display a constantly updating value for points. This can also be repurposed for numerous reasons, such as displaying enemy health, gained currency, positional coordinates or dialogue.

## How could this be improved

Having visual effects upon the value being updated, like a sparkle could make the UI elements pop more. Furthermore, making the values "tick-up" like a slot machine would make the score seem more reactive and grounded while also providing a source of intrinsic motivation (having the ticker react wildly by gaining high points in a short amount of time).

# Component 4 - Bumper

## What is this Components purpose

The Bumpers apply a force on the pinball similarly to how the spring does. This launches the ball away from the bumper, requiring the player to react to its new trajectory in real time. Additionally, based on my scripting from the previous component the bumpers increase the score visible in the UI.

## How it works

> [!NOTE]
> From the offset, this component has compile errors when not combined with the other components. This is due to it referencing the ScoreManager script inside component 3.

The bumper is composed from multiple objects, The parent of which is an empty which exists to contain the bumper's script, as well as the bumper's collider.

<img width="266" height="275" alt="image" src="https://github.com/user-attachments/assets/8add6a26-2b5f-46a2-a0bc-e5f8e890fd61" />

It also contains an empty called "Model" which has two child cylinder objects which combine to create an appearance similar to a Lego Stud. This bumper is also highly reflective and shiny similarly to other interactable objects.

<img width="126" height="76" alt="image" src="https://github.com/user-attachments/assets/64952d93-0d0b-4cc1-9f71-cd7234a9b9e9" />

Focusing on the script that is used within the parent, this is where the bumper gains its launching properties, as well as it affecting the score directly. Both values referenced in this script are established as public to allow for them to be altered dynamically. Both "bounceForce" (variable used to multiply the force of the launched pinball) and "scoreValue" (the internal value for each bumper which is added upon colliding with the bumper).

<img width="694" height="544" alt="image" src="https://github.com/user-attachments/assets/2612256d-8a6e-4b55-b12f-7af0fdcc693e" />

The "scoreValue" present in each bumper is dynamic, and thus the various placed bumpers have different point values depending on the risk of having the ball in the corresponding location (bumpers high above are only worth 100 points, while those on either side of the flippers are worth 500 due to their proximity to the bottom of the stage).

## How could this component be used

This component is used to launch the ball and increase the total points. However, it could also be used to alter other variables upon contact, such as lowering HP (deducting from the Health value on contact while pushing the player back), launching players/enemies into traps or trapping them in areas.

## How could this be improved

The model for the bumper is fairly basic and stands out among the flippers and ball as lower quality. The launching of the ball from the bumpers also occasionally causes the ball to clip through geometry. This may be due to not using Time.Deltatime in previous movement calculations and results in various issues. Finally, 
