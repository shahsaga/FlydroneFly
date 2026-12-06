Note for the professor: As we tried to merge our final file to the main branch it create alot of problem and mess with our codes so we just made the anniedron as default branch.
 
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

  Part 3: Applying Spring Forces (Hooke's Law)
Implementation:
Created `SpringRope.cs` to simulate an elastic band. The top vertex is kinematic (fixed), while the other vertices are affected by gravity via Rigidbody components. The script iterates through all adjacent pairs of vertices every FixedUpdate frame and applies forces based on Hooke's Law (\(F = k \cdot \Delta x\)). Equal and opposite forces are applied to both vertices to satisfy Newton's Third Law.

Validation:
I validated the rope physics using the following tests:
1. Equilibrium and Stretch: When the rope stabilizes and hangs still, the longest distance is between the top two vertices, and the shortest is between the bottom two. This correctly shows that the top link carries the weight of the whole band.
2. Hooke's Law Calculation: I verified the stretch of the top link using the formula \(\Delta \ell = (N - 1) \cdot m \cdot g / k\). With 10 vertices (\(N=10\), 9 movable), mass \(m=1\), gravity \(g \approx 9.81\), and spring constant \(k=500\), the expected stretch is \(\Delta \ell = 9 \cdot 1 \cdot 9.81 / 500 \approx 0.176\) meters. Visually observing the spacing in Play mode confirmed the top link stretches by approximately this amount.
3. Return to Equilibrium: By dragging the top vertex horizontally during Play mode, the rope swings outwards and then smoothly returns to its vertical resting position, confirming that the damping (Rigidbody drag) works correctly and prevents endless oscillation.

Part 8:
I created a custom particle system (Whirlwind.cs) without using Unity's built-in Particle System. Droplets are instantiated with a Rigidbody, given an upward cone velocity, and destroyed via Destroy() after a set lifetime. Linear Drag is set to 1 to simulate air resistance. In FixedUpdate, I apply three custom forces: an upward Lift force (12N), an Inward centripetal force (10N) to keep the droplets in a circle, and a Tangential Wind force. The Wind force grows with the height (Fo+b⋅h), which causes the droplets to spiral outwards at the top, creating a perfect funnel shape.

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

Spring rope and magnet

Spring rope was attached to the drone. The rope consists of sevral vertices with Rigidbody components. Spring forces are calculated between adjacent vertices using
Hooke#s law. The first vertex is attached to the drone and the other can move freely.

last vertex of the rope acts as magnet. When the magnet gets close enough to a crate, crate is attached to it and can be released by pressing space.

Crates and buoyancy

Crates with differect masses were added to the game. They have different colors based on their weight. The crates are placed on the water and buoyancy keep them floating.

Rope force and breaking

The force between adjacent rope vertices is calculated continously. The largest current rope fore and the maximum allowed are displayed on the screen in newtons. A maximum force of 750 N was used. if the force between the vertices becomes larger than this value, the rope breaks and the lower part of the rope falls freely. 

Validation

The rope was tested with different loads and while moving the drone. With a light 10kg crate and attached the system hanging from the drone, the displayed rope force was approximately 175-190 N. This is reasonable because the force also includes the mass of the movable rope vertices.
The breaking limit was also tested by increasing the load on the roipe. The rope remained intact below 750 and broke when the force exceeded the maximum value.

Game logic

A clearly visible pink target area was added to land. Crates can be transported to this area with the drone and released by pressing space. Crates entering the target area are registred as delivered. A game manager keeps track of the number of delivered crates and the time since the start of the game. When all crates have been delivered, a mission completed message is displayed together with thw total time. If the rope breaks the game changes to a Game over state and informs the player that the rope has broken. The game can be restarted by pressing R. 


