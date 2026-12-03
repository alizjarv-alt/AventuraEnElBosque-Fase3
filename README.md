# Aventura en el Bosque

## Project overview

**Aventura en el Bosque** is a 2D platform and exploration game developed in Unity for the Video Game Programming course at the Universidad Nacional Abierta y a Distancia (UNAD). Leo explores a forest, overcomes platforming challenges, and collects litter while searching for his lost backpack. The project uses gameplay to encourage care for natural spaces and respect for wildlife.

## Gameplay and controls

The playable route contains three unique zones: Zone1, Zone2, and Zone3. Zone4 is retained as an unused source scene and is excluded from the build; the exits from Zone2 to Zone4 and Zone5 are disabled.

The opening dialogue describes these keyboard controls:

| Key | Action |
| --- | --- |
| A / D | Move left / right |
| Space | Jump |
| S | Crouch |
| K | Melee attack |
| O | Shoot |

Controls and actions can vary by scene and game state. Confirm them in the Unity build before publishing.

## Project setup

- **Unity Editor:** 2022.3.62f2
- **Render pipeline:** Built-In Render Pipeline
- **Version control:** Git and GitHub

### Open the project

1. Install Unity Hub and Unity Editor 2022.3.62f2.
2. Clone or download this repository.
3. In Unity Hub, choose **Add** or **Open** and select the repository root folder (the folder containing Assets, Packages, and ProjectSettings).
4. Open the project and allow Unity to import its assets.
5. The build settings list the game's start scene and level scenes. Open Assets/2DGamekit/Scenes/Start.unity to begin from the start screen, or open a listed level scene for direct gameplay testing.

## Repository structure

- Assets/2DGamekit/ — third-party Unity 2D Game Kit template and framework assets used as project dependencies; original names are retained to preserve attribution and Unity references.
- Assets/AventuraEnElBosque/ — project-specific character assets, scenes, prefabs, mechanics, and documentation.
- Packages/ — Unity package manifest and lock file.
- ProjectSettings/ — Unity project configuration.

## Implemented project elements

- The player prefab and animation controller use the male character Leo.
- The loading screen shows a lost explorer's backpack to reinforce the search objective.
- Zone 1 contains a forest-cleanup mechanic. The project includes ForestCleanupCollectible, ForestCareProgress, and ForestCleanupSceneInstaller.
- The cleanup mechanic detects the player through a 2D trigger, prevents duplicate collection, updates progress, and can provide dialogue and sound feedback.
- The project includes a forest-care HUD. Its visibility and progress updates must be confirmed in the final Unity Play-mode review.
- The player uses Unity 2D movement, animation, health, and respawn systems from the project setup.

## Current delivery status

The repository is an evolving academic prototype. Do not treat the following as complete until the team records and checks the evidence in the final build:

- Victory, defeat, level-completion, and restart behavior.
- Visibility and one-time updates of the forest-care HUD.
- Accessibility checks and a WAVE or axe report for the public game page.
- Play tests with at least three consented target players and documented improvements.
- Public game build, packaged executable, final video, e-portfolio, and the final Git tag v2.0.

The AI usage record is in Assets/AventuraEnElBosque/Documentation/AI-Usage-Declaration.md.

## Team

Team 213027_13:

- Allison Michelle Rodríguez Valencia
- Brenda Melissa Rojas Vidal
- Dorany Álvarez Nuñez
- Nicolas David Dussan Quiroga
- Paula Andrea Zambrano Meneses

## Language and collaboration

Source code, identifiers, comments, developer documentation, and new commit messages should be written in English, as required by the course guide. Player-facing dialogue may remain in Spanish when it serves the intended audience. Literal AI prompts are preserved in the language in which they were originally submitted.

Use focused commits that describe the change in English. Do not rewrite shared commit history.

## License

This is an academic project. No distribution license has been selected.
