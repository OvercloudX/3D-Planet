# Solar System Simulation Project

This project is a simulation of the solar system, with eight planets orbiting a central point, each with realistic movements and rotations. Users can interact with the system using a graphical interface, control the speed of time, view and modify dates, and manage planetary orbits. The camera can also follow any selected planet, allowing users to observe its movement up close.

## Features

- **Planet Position Calculation and Date Management**
  - Calculates planetary positions in real-time using `PlanetData`.
  - Manages and updates date information with `UDateTime`.
  
- **Singleton Manager for Planet Control**
  - Utilizes `PlanetManager` as a singleton to handle planetary data and time updates.

- **Custom Planet Visualization**
  - Visualizes each planet using `Planet Shader` and updates their appearances dynamically.

- **User Interface**
  - Adjusts scene scale and time speed via sliders.
  - Displays the current date and allows for date modification.
  - Includes buttons to pause/resume time and show/hide planetary orbits.

- **Camera Controls**
  - Allows camera movement with `WASD` keys, rotation with the right mouse button, and zoom adjustments.
  - Camera follows any clicked planet, centering it on the screen and tracking its movements. Clicks outside planets return to free movement mode.

- **Planet Rotation**
  - Implements realistic rotation periods for each planet, including Earth’s axial tilt.

## Unimplemented Features

- **Real-size Planet Mode**
  - A mode to toggle planets to their actual sizes was not implemented due to visualization challenges.
  
- **Displaying Planet Names and Information Nearby**
  - While possible to display information on the UI canvas, displaying data directly around each planet is pending further investigation.
  
- **Orbit Rendering Issue when Paused**
  - Planetary orbits gradually disappear when paused due to a limitation in the number of saved position points (between 2000 and 5000) to avoid performance issues.

## Installation

1. **Clone the Repository**
With HTTPS
   ```bash
   git clone https://gitlab.imt-atlantique.fr/y23xiang/planet-project-unity.git
   ```
With SSH
   ```bash
   git clone git@gitlab.imt-atlantique.fr:y23xiang/planet-project-unity.git
```
2. **Open in Unity**

- Launch Unity Hub and open the project folder.

3. **Install Dependencies (if required)**

- Ensure all necessary Unity packages, such as UI, Input System, and TextMeshPro, are installed.

## Usage

### Run the Project

- Press the `Play` button in Unity to start the simulation.

### User Interface Interactions

- **Adjust Time Speed and Scale**: Use the sliders to control the simulation speed and camera zoom.
- **Change Date**: View the current date or enter a new one in the date field to update the simulation.
- **Pause/Resume**: Use the pause button to stop or resume planetary movements.
- **Show/Hide Orbits**: Toggle orbit visibility with the orbit button.

### Camera Controls

- **Move Camera**: Use `WASD` keys to move and right-click to rotate the view.
- **Select and Follow a Planet**: Click on a planet to center it in the view and follow its movements. Click away from planets or press `Escape` to exit follow mode.

### Observe Planet Rotation

- Watch each planet rotate based on realistic rotation periods.

## Project Structure

- **Abstraction Layer**: Includes `PlanetData` and `PlanetManager` for managing planetary data and date encapsulation.
- **Controller Layer**: Manages input and control functionality, including `DateController`, `FreeCameraController`, `OrbitController`, `PauseResumeController`, and `PlanetClickController`.
- **Presentation Layer**: Handles the UI and visual elements, such as `UIController` and `OrbitRender`.

## Contributing

- Contributions are welcome! Feel free to fork the repository, make improvements, and submit a merge request.

