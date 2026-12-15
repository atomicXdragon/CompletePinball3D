# CompletePinball3D Doccumentation

## Player Objective


## Controls
Operate Paddles

# Components

## Component 1 - Stage

The stage component is composed of The two flippers, basic stage layout, environment outside of the stage and the pinball itself. There are also invisible boxes which respawn the ball into the right side of the stage when it falls past the flippers, so the eventually implemented spring can launch it.

<img width="831" height="506" alt="image" src="https://github.com/user-attachments/assets/e8558656-6e64-404a-98de-1d669de578a3" />

The paddles at the bottom are constructed from two distinct parts. The paddle itself which uses Hinge Joints combined with scripting to bend from player inputs, and the mesh-less cube child object can only collide with the pinball to actually launch it.

<img width="358" height="331" alt="image" src="https://github.com/user-attachments/assets/0fb3d4bc-70c1-4039-967c-1893d80978e8" />

