# SpaceInvader

At the title screen, press Enter to start or Escape to exit. Move with the arrow
keys and shoot with Z. When the game ends, press Enter to play again or Escape to exit. The high score
is saved under the user's local application data directory in
`TypeO/SpaceInvader/highscore.txt` and persists between runs. If the file cannot
be read or written, the game displays a warning and keeps the best score for the
current session.

The title and score screens use the reusable `Scenes/MenuScreen` component.
Its panel and stars, and each screen's text, are editable drawable child nodes.
The menu scales to fit the viewport; gameplay textures are configured on
drawable nodes instead of being loaded by a separate asset cache.

The spaceship has a flame exhaust that gets stronger while moving up. Destroyed
aliens (including collisions with the player) produce explosions, and non-lethal
bullet hits produce short spark bursts. The ground player has no engine exhaust.

`Entities/ParticleEmitter` is an editor component with emission rate, direction
and spread (degrees), speed (pixels/second), lifetime (seconds), particle size,
and start/end colors. Particles travel independently of the emitter and shrink
and interpolate their color as they age. Each emitter is capped at 512 particles.

At runtime, `Emit(count)` creates a burst, `Emitting` controls continuous emission,
and `FollowAnchor` follows an entity without dragging already emitted particles.
`ParticleEmitter.Burst(scene, position, ...)` creates a scene-owned, self-removing
effect that survives destruction of the source entity. `AutoRemove` removes an
emitter once emission is stopped and all its particles have expired.
