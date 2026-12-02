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

--- Completed Parts (Annika) ---

Basic Manoeuvring: I improved the 3D model from Realistic Drone asset and implemented our own DroneController Script. The drone can be controlled using the
keyboard. It uses a Rigidbody and forces to simulate movements and tilts in the direction of movement.

Altitude stabilisation

To compensate for gravity, the thrust force is calculated using the following formula:
thrust = (mass * gravity) / cos(angle)

Thrust increased when the drone tilts to compensate for the reduced vertical component of the force. 

Camera 

A camera following mechanism was implemented to follow the drone while maintaining a constant distance. the camera remains horizontal and does not tilt
with the drone. 

Rotating propellers

A separate PropellerRotation Script was created and attaced to all four propeller objects. The propeller rotate at a constant speed around their local Y-axis.
Hoewever, the proepllers are not clearly visible in the Game view. 

Validation

I tested the Drone by flying in different directions and observing its position, tilt angle and thrust. When the drone tilted forward, backward or sideways, its X and Z positions changed while its Y position remained constant. i also checked that the thrust increased when the drone tilted, compensating for gravity. The camera follows the drone without rotating with it. The propeller rotation was verified by observing the changing Y rotation valus in the inspector, although the propellers themseles are not clearly visible. The behaviour of the drone when lifting a crate will be tested after implementing the magnet.  
