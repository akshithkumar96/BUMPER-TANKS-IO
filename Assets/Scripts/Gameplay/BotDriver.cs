using UnityEngine;

namespace BumperTanks.Gameplay
{
    [RequireComponent(typeof(TankController2D))]
    public sealed class BotDriver : MonoBehaviour
    {
        private const float AbilityUseRange = 6f;
        private TankController2D tank;
        private TankAbilityController ability;
        private float nextShot;

        private void Awake()
        {
            tank = GetComponent<TankController2D>();
            ability = GetComponent<TankAbilityController>();
        }

        private void Update()
        {
            TankController2D player = null;
            var tanks = ActiveGameplayRegistry.Tanks;
            for (var i = 0; i < tanks.Count; i++)
            {
                var candidate = tanks[i];
                if (candidate == null) continue;
                if (candidate.IsPlayer)
                {
                    player = candidate;
                    break;
                }
            }
            if (player == null || player == tank) return;
            var towardPlayer = player.Position - tank.Position;
            var movementTarget = FindNearestCollectible(tank.Position, player.Position);
            tank.Drive((movementTarget - tank.Position).normalized, towardPlayer);
            TryUseAbility(towardPlayer.magnitude);
            if (towardPlayer.sqrMagnitude < 100f && Time.time >= nextShot)
            {
                tank.Fire();
                nextShot = Time.time + Random.Range(0.5f, 1.2f);
            }
        }

        public bool TryUseAbility(float targetDistance)
        {
            if (targetDistance < 0f || targetDistance > AbilityUseRange) return false;
            return ability != null && ability.ReadyIn <= 0f && ability.Activate();
        }

        private static Vector2 FindNearestCollectible(Vector2 origin, Vector2 fallback)
        {
            var target = fallback;
            var bestDistanceSquared = 64f;
            var gems = ActiveGameplayRegistry.Gems;
            for (var i = 0; i < gems.Count; i++)
            {
                var gem = gems[i];
                if (gem == null) continue;
                var position = (Vector2)gem.transform.position;
                var distanceSquared = (origin - position).sqrMagnitude;
                if (distanceSquared >= bestDistanceSquared) continue;
                bestDistanceSquared = distanceSquared;
                target = position;
            }
            var powerUps = ActiveGameplayRegistry.PowerUps;
            for (var i = 0; i < powerUps.Count; i++)
            {
                var powerUp = powerUps[i];
                if (powerUp == null) continue;
                var position = (Vector2)powerUp.transform.position;
                var distanceSquared = (origin - position).sqrMagnitude;
                if (distanceSquared >= bestDistanceSquared) continue;
                bestDistanceSquared = distanceSquared;
                target = position;
            }
            return target;
        }
    }
}
