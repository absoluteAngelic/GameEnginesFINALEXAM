# GameEnginesFINALEXAM

References/Citations: The Singleton.cs file that I use to inherit from for my scripts to be singletons is taken from the class slides. The object pooling code was taken from the class slides or the lecture video for the optimization week (I genuinely don't fully remember, I took it from a project that I made previously that also used the object pooling code from the class slides or video).

I copied the green separator at the bottom along with the player lives from the screenshot shown in the instructions pdf, as it was fairly easy and gives it the vibe of the original Space Invaders game. I also put the score text on the top left of the screen for the same reason.

Unfortunately I ran out of time before I added code for the enemies to shoot back at the player, though if a bullet did hit the player, it should work as expected and take a player life away until there are none, then once hit again the lose screen would be triggered.

I made the player script a singleton so that I could decouple UI from the player by having a separate script to update UI that simply accesses the player globally

I made the EnemyGroupManager a singleton so that it could be accessed for new enemies to be added to its list easily at low cost, so that enemies could easily tell the manager that they hit a boundary to go down and switch direction, and so the UI updater could easily check for the enemy list count to end the game once it's complete.

I made the UIandGameManager a singleton for easy access in the enemy script when it contacts the player, and for dirty flags to be set easily.

And of course, for all above singleton cases, preventing different copies of the same class from existing prevents potential data-desync issues, and saves on some memory. The singletons were made by inheriting from the Singleton.cs file, and accessing with the .Instance property.

I use dirty flags for score and player lives in the UIandGameManager script to not waste resources (albeit not that much) comparing variables when we know they haven't changed. Dirty flag is also used in the enemy script for checking if the enemy should die so we don't check the enemy health when we know it hasn't changed. The flags are simple booleans that are set by other scripts, and the comparisons are only done if the bool has been set.

The enemies are spawned using a factory that uses a factory method, which is easily configurable with how closely spaced they should be, and how many should spawn. You could easily make a different enemy factory with differently looking and behaving enemies by dragging a new enemy prefab into the objToSpawn slot in the inspector. There's a base factory that calls Spawn on game start and passes a game object from the inspector, and other factories simply inherit from that base then implement their own logic into the Spawn method.

Player bullets use object pooling, so they are simply disabled and reused. The pool is set to start with 10 slots. If more are shot than the pool is "supposed" to hold, it will simply make more, then remove them when they're no longer being used. This avoids severe/regular garbage collection due to bullets being spawned and cleaned up later, and can improve performance (though likely not noticeably in a game this small in unity). The code uses unity's own built in pooling system from the namespace UnityEngine.Pool.

