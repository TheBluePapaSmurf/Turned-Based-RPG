using UnityEngine;

namespace Soulcast.UI
{
    [RequireComponent(typeof(ParticleSystem))]
    public class FogBackgroundEffect : MonoBehaviour
    {
        [Header("Fog Settings")]
        [SerializeField] private int maxParticles = 50;
        [SerializeField] private float emissionRate = 5f;
        [SerializeField] private float particleLifetime = 15f;
        [SerializeField] private float particleSize = 8f;
        [SerializeField] private Vector3 boxSize = new Vector3(20f, 10f, 5f);
        [SerializeField] private float particleSpeed = 0.5f;
        [SerializeField] private Color fogColor = new Color(0.8f, 0.8f, 0.9f, 0.3f);

        [Header("Animation")]
        [SerializeField] private bool animateOverLifetime = true;
        [SerializeField] private float rotationSpeed = 10f;

        private ParticleSystem particleSystem;
        private ParticleSystemRenderer particleRenderer;

        private void Awake()
        {
            particleSystem = GetComponent<ParticleSystem>();
            particleRenderer = GetComponent<ParticleSystemRenderer>();
            ConfigureFogEffect();
        }

        private void ConfigureFogEffect()
        {
            if (particleSystem == null) return;

            var main = particleSystem.main;
            main.startLifetime = particleLifetime;
            main.startSpeed = particleSpeed;
            main.startSize = particleSize;
            main.startColor = fogColor;
            main.maxParticles = maxParticles;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Local;

            var emission = particleSystem.emission;
            emission.rateOverTime = emissionRate;

            var shape = particleSystem.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;

            var velocityOverLifetime = particleSystem.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
            velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            if (animateOverLifetime)
            {
                var rotationOverLifetime = particleSystem.rotationOverLifetime;
                rotationOverLifetime.enabled = true;
                rotationOverLifetime.z = new ParticleSystem.MinMaxCurve(rotationSpeed, -rotationSpeed);

                var sizeOverLifetime = particleSystem.sizeOverLifetime;
                sizeOverLifetime.enabled = true;
                AnimationCurve sizeCurve = new AnimationCurve();
                sizeCurve.AddKey(0f, 0f);
                sizeCurve.AddKey(0.2f, 1f);
                sizeCurve.AddKey(0.8f, 1f);
                sizeCurve.AddKey(1f, 0f);
                sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

                var colorOverLifetime = particleSystem.colorOverLifetime;
                colorOverLifetime.enabled = true;
                Gradient gradient = new Gradient();
                gradient.SetKeys(
                    new GradientColorKey[] { 
                        new GradientColorKey(Color.white, 0f), 
                        new GradientColorKey(Color.white, 1f) 
                    },
                    new GradientAlphaKey[] { 
                        new GradientAlphaKey(0f, 0f), 
                        new GradientAlphaKey(1f, 0.2f), 
                        new GradientAlphaKey(1f, 0.8f), 
                        new GradientAlphaKey(0f, 1f) 
                    }
                );
                colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
            }

            if (particleRenderer != null)
            {
                particleRenderer.sortingOrder = -100;
                particleRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                particleRenderer.receiveShadows = false;
            }

            if (!particleSystem.isPlaying)
            {
                particleSystem.Play();
            }
        }

        public void SetFogColor(Color color)
        {
            fogColor = color;
            var main = particleSystem.main;
            main.startColor = color;
        }

        public void SetEmissionRate(float rate)
        {
            emissionRate = rate;
            var emission = particleSystem.emission;
            emission.rateOverTime = rate;
        }

        public void SetParticleSize(float size)
        {
            particleSize = size;
            var main = particleSystem.main;
            main.startSize = size;
        }

        private void OnValidate()
        {
            if (Application.isPlaying && particleSystem != null)
            {
                ConfigureFogEffect();
            }
        }
    }
}
