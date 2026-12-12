using UnityEngine;

namespace BumperTanks.Gameplay
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class GemPickup : MonoBehaviour
    {
        private void OnEnable() => ActiveGameplayRegistry.Add(ActiveGameplayRegistry.Gems, this);

        private void OnDisable() => ActiveGameplayRegistry.Remove(ActiveGameplayRegistry.Gems, this);

        private void Awake()
        {
            var sprite = gameObject.AddComponent<SpriteRenderer>();
            sprite.sprite = RuntimeSprite.White;
            sprite.color = new Color(0.2f, 1f, 0.85f);
            transform.localScale = Vector3.one * 0.18f;
            GetComponent<CircleCollider2D>().isTrigger = true;
        }

        private void Update()
        {
            var tanks = ActiveGameplayRegistry.Tanks;
            for (var i = 0; i < tanks.Count; i++)
            {
                var tank = tanks[i];
                if (tank == null) continue;
                if (!tank.HasMagnet) continue;
                var offset = tank.Position - (Vector2)transform.position;
                if (offset.sqrMagnitude > 16f) continue;
                transform.position = Vector2.MoveTowards(transform.position, tank.Position, 7f * Time.deltaTime);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var tank = other.GetComponent<TankController2D>();
            if (tank == null) return;
            MatchDirector.Instance?.AwardGem(tank);
            Destroy(gameObject);
        }
    }
}
