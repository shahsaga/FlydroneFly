 ---Completed Parts (Sagar)----

Part 1: 3D World & Custom Water Mesh
Implementation:
Created a terrain with hills and a lake depression. Generated a custom high-resolution water mesh using a C# script (`WaterMesh.cs`) instead of Unity's built-in plane. The resolution and size can be adjusted via public variables.

Validation:
To validate the water mesh, I checked the Unity Inspector. The Mesh Filter correctly generates the mesh ("MyWater") and the width/depth variables dynamically update the mesh size without stretching the vertices.

Part 2: Simulating Waves
Implementation:
Created `WaterWaves.cs` to simulate simple harmonic motion. The script modifies the Y-coordinate of the vertices over time using the formula \(y(t) = A \cdot \sin(\frac{2\pi}{\lambda} x - 2\pi ft + \phi)\).

Validation:
I tested the waves by adjusting the public variables in the Inspector during Play mode:
- Amplitude: Setting it to 2 visually moved the water 2 meters up and down.
- Frequency: Setting it to 1 resulted in one complete up-and-down oscillation per second.
- Wavelength: Setting it to 10 created a visible distance of 10 meters between two wave crests.
