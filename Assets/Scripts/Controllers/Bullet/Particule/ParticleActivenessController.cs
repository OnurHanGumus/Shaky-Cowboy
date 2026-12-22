using System;
using System.Collections.Generic;
using UnityEngine;

class ParticleActivenessController : MonoBehaviour
{
    [SerializeField] List<ParticleSystem> particleSystems;
    [SerializeField] private GameObject bulletLight;
    private ParticleSystem _sparks;

    private void Awake()
    {
        _sparks = particleSystems.Find(p => p.name.StartsWith("FireEmbers"));
    }
    private void OnEnable()
    {
        ChangeActiveness(true);
    }

    private void ChangeActiveness(bool isActive)
    {
        foreach (var ps in particleSystems)
        {
            var main = ps.main;
            main.loop = isActive;
        }

        bulletLight.SetActive(isActive);
    }


    public void Disable()
    {
        ChangeActiveness(false);

    }

    public void Impact(Vector3 direction)
    {
        // Reuse the pooled trail's world-space ember renderer.
        if (!_sparks) return;
        var spark = new ParticleSystem.EmitParams
        {
            position = transform.position,
            startColor = new Color32(255, 209, 94, 255)
        };
        for (int i = 0; i < 12; i++)
        {
            float angle = (i * 137.5f % 145f - 72f);
            var axis = i % 4 == 0 ? -direction : direction;
            spark.velocity = Quaternion.AngleAxis(angle, Vector3.forward) * axis * (2f + i % 5);
            spark.startLifetime = 0.13f + i % 4 * 0.035f;
            spark.startSize = 0.09f + i % 3 * 0.035f;
            _sparks.Emit(spark, 1);
        }
    }
}
