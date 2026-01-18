ENEMY AI SYSTEM - SETUP GUIDE
=============================

OVERZICHT
---------
Het Enemy AI systeem gebruikt NavMesh voor achtervolging en patrol gedrag.

COMPONENTEN OP ORCENEMY:
1. NavMeshAgent - Voor movement en pathfinding
2. EnemyFieldOfView - Detecteert speler binnen gezichtsveld
3. EnemyPatrolBehaviour - Patrouilleren langs LinearPathBehaviour
4. EnemyChaseController - Coördineert patrol/chase state machine

SETUP STAPPEN
-------------

STAP 1: NAVMESH BAKKEN
- Open Window > AI > Navigation
- Selecteer alle walkable oppervlakken in je scene
- Markeer als "Navigation Static" in Inspector
- Klik "Bake" in Navigation window
- Controleer of blauw NavMesh zichtbaar is in Scene view

STAP 2: PLAYER LAYER
- Edit > Project Settings > Tags and Layers
- Voeg "Player" layer toe (indien nog niet aanwezig)
- Selecteer je Player GameObject
- Zet Layer op "Player"

STAP 3: FIELD OF VIEW CONFIGUREREN
- Selecteer OrcEnemy
- EnemyFieldOfView component:
  * Target Mask = "Player"
  * View Radius = 10 (hoe ver enemy kan zien)
  * View Angle = 90 (gezichtsveld hoek in graden)
  * Obstacle Mask = "Default" (wat blokkeert het zicht)

STAP 4: PATROL PATH MAKEN
- Maak nieuw leeg GameObject: "EnemyPatrolPath"
- Voeg LinearPathBehaviour component toe
- Maak child GameObjects als waypoints:
  
  EnemyPatrolPath
  ├── Waypoint1
  ├── Waypoint2
  ├── Waypoint3
  └── Waypoint4
  
- Positioneer waypoints op patrol route
- Sleep EnemyPatrolPath naar OrcEnemy > EnemyPatrolBehaviour > Path Behaviour

STAP 5: ANIMATOR PARAMETER
- Selecteer OrcEnemy Animator Controller
- Voeg float parameter toe: "Speed"
- Gebruik Speed parameter in blend trees voor animaties:
  * 0.0 = Idle
  * 2.0 = Walk (patrol)
  * 4.0 = Run (chase)

COMPONENT INSTELLINGEN
---------------------

NavMeshAgent:
- Speed = 2.0 (wordt runtime overschreven)
- Angular Speed = 120
- Stopping Distance = 0.5
- Auto Braking = true

EnemyFieldOfView:
- View Radius = 10.0
- View Angle = 90.0
- Target Mask = "Player"
- Obstacle Mask = "Default"
- Detection Delay = 0.2

EnemyPatrolBehaviour:
- Patrol Speed = 2.0
- Waypoint Reached Distance = 0.5
- Wait Time At Waypoint = 1.0
- Return To Patrol Speed = 3.0

EnemyChaseController:
- Chase Speed = 4.0
- Chase Stop Distance = 1.5
- Lose Target Time = 3.0
- Update Path Interval = 0.25

WERKING
-------

STATE FLOW:
PATROL → (speler gedetecteerd) → CHASE → (speler X sec uit zicht) → RETURN TO PATROL → PATROL

PATROL STATE:
- NavMeshAgent loopt naar waypoints
- Wacht bij elk waypoint
- Speed = patrolSpeed (2.0)

CHASE STATE:
- NavMeshAgent achtervolgt speler
- Stopt op chaseStopDistance (1.5m)
- Update pad elke 0.25 seconden
- Speed = chaseSpeed (4.0)
- Als speler 3 seconden uit zicht: stop chase

RETURN TO PATROL STATE:
- NavMeshAgent loopt naar dichtstbijzijnde waypoint
- Speed = returnToPatrolSpeed (3.0)
- Bij waypoint: terug naar normale patrol

GIZMOS VISUALISATIE
------------------

LinearPathBehaviour (Scene view):
- Gele kubus = Startpunt
- Blauwe bolletjes = Waypoints
- Rode/gele lijnen = Route

EnemyFieldOfView (Scene view):
- Rode kegel = Gezichtsveld (normaal)
- Groene kegel = Gezichtsveld (speler gedetecteerd)
- Groene lijn = Naar gedetecteerde speler

EnemyChaseController (Scene view):
- Rode lijn = Chase target lijn
- Gele cirkel = Stop distance

TROUBLESHOOTING
--------------

Q: Enemy beweegt niet
A: - Controleer of NavMesh gebakken is
   - Controleer of enemy op NavMesh staat
   - Controleer of Path Behaviour is ingesteld

Q: Enemy detecteert speler niet
A: - Controleer Target Mask = "Player"
   - Controleer of speler binnen View Radius is
   - Controleer of speler binnen View Angle is
   - Controleer of geen obstacles tussen enemy en speler

Q: Enemy achtervolgt niet met NavMesh
A: - Controleer of NavMeshAgent enabled is
   - Controleer of speler ook op NavMesh staat
   - Controleer NavMesh coverage in scene

Q: Enemy loopt door speler heen
A: - Verhoog Chase Stop Distance
   - Voeg colliders toe aan speler en enemy

Q: Enemy keert niet terug naar patrol
A: - Controleer Lose Target Time instelling
   - Controleer of waypoints op NavMesh staan

TIPS
----
- Toon NavMesh in Scene view voor debuggen
- Gebruik Gizmos om detection en chase te visualiseren
- Pas View Angle aan voor verschillende enemy types
- Gebruik grotere Return To Patrol Speed voor responsief gedrag
- Test verschillende Chase Stop Distance waarden voor combat
