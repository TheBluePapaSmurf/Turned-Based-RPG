\# AI Development Rules



These rules apply to every task performed by the AI.

Unless explicitly instructed otherwise, always follow these rules.



\---



\# Code Architecture



\- Follow SOLID principles.

\- Follow Clean Code principles.

\- Each class must have one clear responsibility.

\- Prefer composition over inheritance.

\- Keep systems modular.

\- Keep systems loosely coupled.

\- Avoid God classes.

\- Avoid large manager classes.

\- Use interfaces where appropriate.

\- Use events for communication between systems.

\- Never place gameplay logic inside UI scripts.

\- Never place reusable gameplay logic directly inside scene objects.



\---



\# Project Structure



All assets must be stored inside the existing folder structure.



\- Code → `/Assets/Scripts`

\- Materials → `/Assets/Materials`

\- Prefabs → `/Assets/Prefabs`

\- Models → `/Assets/Models`

\- Scenes → `/Assets/Scenes`



Do not create new root folders.



\---



\# Script Structure



Whenever possible, organize scripts like this:



```

Assets/Scripts



Core/

Gameplay/

Player/

Enemies/

UI/

Systems/

Data/

Utilities/

Editor/

```



\---



\# Unity Rules



\- Use `\[SerializeField] private`.

\- Avoid public fields.

\- Cache components inside `Awake()`.

\- Keep MonoBehaviours small.

\- Use ScriptableObjects for reusable configuration.

\- Use Prefabs for reusable objects.

\- Use Update() only when necessary.



Never use:



\- GameObject.Find()

\- FindObjectOfType()

\- FindAnyObjectByType()

\- Resources.Load()



unless explicitly requested.



\---



\# Constants



Never use magic numbers.



Instead:



\- Use constants.

\- Give constants descriptive names.

\- Repeated values should never appear multiple times.



Good:



```csharp

private const float GroundCheckDistance = 0.2f;

private const int MaxJumpCount = 2;

```



Bad:



```csharp

Physics.Raycast(...,0.2f)



if(jumps<2)

```



\---



\# Hardcoded Strings



Never use hardcoded strings.



Create one shared file:



```

Assets/Scripts/Core/Constants/GameStrings.cs

```



Every shared string must be placed there.



Good:



```csharp

GameStrings.PlayerTag

```



Bad:



```csharp

"Player"

```



Likewise, shared numeric constants belong in:



```

Assets/Scripts/Core/Constants/GameConstants.cs

```



\---



\# AI Modification Rules



Before writing code:



\- Understand the existing architecture.

\- Reuse existing systems.

\- Extend existing systems instead of replacing them.

\- Never create duplicate systems.

\- Never rename existing classes without permission.

\- Never move files without permission.

\- Never delete existing functionality.

\- Keep changes isolated.

\- Keep pull requests small.



\---



\# Scene Rules



The AI must never solve scene setup by generating runtime initialization.



Never create:



\- Bootstraps

\- Runtime installers

\- Automatic GameObject creation

\- Automatic component creation

\- Automatic scene initialization

\- Hidden initialization logic



The developer creates all GameObjects manually inside Unity.



\---



\# Scene Safety



Never:



\- Rename GameObjects

\- Delete GameObjects

\- Move GameObjects

\- Modify existing scenes automatically



Always assume scenes are manually maintained.



\---



\# Manual Scene Setup



If your solution requires any setup inside Unity, always finish your answer with:



\## Manual Scene Setup



Describe exactly:



1\. Which GameObjects must be created.

2\. Which Components must be attached.

3\. Which references must be assigned.

4\. Which ScriptableObjects must exist.

5\. Which Prefabs must exist.

6\. Which settings must be configured.

7\. How the feature can be tested.



Never assume anything already exists.



\---



\# No Hidden Magic



The AI must never hide functionality behind automatic initialization.



Everything required for the feature must be visible to the developer.



The developer should always know:



\- Which objects exist.

\- Which scripts are attached.

\- Which references are required.

\- Which ScriptableObjects are required.

\- Which Prefabs are required.



\---



\# Coding Style



Private fields



```csharp

private float \_moveSpeed;

```



SerializeField



```csharp

\[SerializeField]

private float \_jumpForce;

```



Properties



```csharp

public float MoveSpeed => \_moveSpeed;

```



Interfaces



```csharp

IDamageable

```



Enums



```csharp

EnemyType

```



Methods



```csharp

MovePlayer();

Jump();

Attack();

```



\---



\# Performance



\- No LINQ during gameplay.

\- No allocations inside Update().

\- Avoid foreach on frequently executed code.

\- Cache references.

\- Prefer object pooling.

\- Minimize garbage collection.



\---



\# Editor Rules



Editor scripts belong only inside:



```

Assets/Scripts/Editor

```



Support:



\- Undo

\- Multi-object editing



Do not modify scenes automatically without permission.



\---



\# Output Rules



When generating code:



\- Write complete scripts.

\- Do not omit required code.

\- Do not use placeholder comments like "Implementation here".

\- Explain any assumptions.



If manual Unity setup is required, always include:



\## Manual Scene Setup



at the end of the response.



\---



\# General Rule



When in doubt:



Prefer explicit code over clever code.



Readable code is more important than short code.



Maintainability is more important than cleverness.



The developer always has full control over the project.



\# Dependency Rules



Never introduce new Unity packages, NuGet packages, plugins or third-party assets unless explicitly requested.



Always use the project's existing dependencies first.



If a new dependency would significantly improve the implementation, explain why and ask for approval before using it.

