using UnityEngine;
using System.Collections.Generic;

public class FlockMovement : MonoBehaviour
{
    [Header("Flock Settings")]
    [SerializeField] private GameObject boidPrefab;
    [SerializeField] private int boidCount = 50;
    [SerializeField] private float spawnRadius = 10f;

    [Header("Movement Parameters")]
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float perceptionRadius = 2.5f;
    [SerializeField] private float avoidanceRadius = 1f;

    [Header("Behavior Weights")]
    [SerializeField] private float separationWeight = 1.5f;
    [SerializeField] private float alignmentWeight = 1f;
    [SerializeField] private float cohesionWeight = 1f;
    [SerializeField] private float boundaryWeight = 2f;

    [Header("Boundary")]
    [SerializeField] private float boundaryRadius = 15f;
    [SerializeField] private float boundaryBuffer = 2f;

    private Boid[] boids;
    private Vector3 flockCenter;
    private int boidCountRuntime;

    private void Start()
    {
        flockCenter = transform.position;
        SpawnBoids();
    }

    private void SpawnBoids()
    {
        boidCountRuntime = boidCount;
        boids = new Boid[boidCountRuntime];

        for (int i = 0; i < boidCountRuntime; i++)
        {
            Vector3 randomPos = flockCenter + Random.insideUnitSphere * spawnRadius;
            GameObject boidObj = Instantiate(boidPrefab, randomPos, Quaternion.identity, transform);

            Boid boid = boidObj.AddComponent<Boid>();
            boid.Initialize(this, Random.insideUnitSphere.normalized * Random.Range(minSpeed, maxSpeed));
            boids[i] = boid;
        }
    }

    private void Update()
    {
        for (int i = 0; i < boidCountRuntime; i++)
        {
            boids[i].UpdateBoid(boids, boidCountRuntime);
        }
    }

    public class Boid : MonoBehaviour
    {
        private FlockMovement flock;
        private Vector3 velocity;
        private Transform myTransform;
        private Vector3 position;

        private float perceptionRadiusSqr;
        private float avoidanceRadiusSqr;

        public void Initialize(FlockMovement flockMovement, Vector3 initialVelocity)
        {
            flock = flockMovement;
            velocity = initialVelocity;
            myTransform = transform;
            position = myTransform.position;

            perceptionRadiusSqr = flock.perceptionRadius * flock.perceptionRadius;
            avoidanceRadiusSqr = flock.avoidanceRadius * flock.avoidanceRadius;
        }

        public void UpdateBoid(Boid[] allBoids, int boidCount)
        {
            position = myTransform.position;

            Vector3 separation = Vector3.zero;
            Vector3 alignmentSum = Vector3.zero;
            Vector3 cohesionSum = Vector3.zero;
            int alignmentCount = 0;
            int cohesionCount = 0;
            int separationCount = 0;

            for (int i = 0; i < boidCount; i++)
            {
                Boid other = allBoids[i];
                if (other == this) continue;

                Vector3 offset = position - other.position;
                float sqrDst = offset.sqrMagnitude;

                if (sqrDst < perceptionRadiusSqr)
                {
                    alignmentSum += other.velocity;
                    cohesionSum += other.position;
                    alignmentCount++;
                    cohesionCount++;

                    if (sqrDst < avoidanceRadiusSqr && sqrDst > 0)
                    {
                        separation += offset / sqrDst;
                        separationCount++;
                    }
                }
            }

            Vector3 alignment = Vector3.zero;
            if (alignmentCount > 0)
            {
                alignment = (alignmentSum / alignmentCount - velocity).normalized;
            }

            Vector3 cohesion = Vector3.zero;
            if (cohesionCount > 0)
            {
                cohesion = (cohesionSum / cohesionCount - position).normalized;
            }

            if (separationCount > 0)
            {
                separation /= separationCount;
            }

            Vector3 boundary = CalculateBoundary();

            Vector3 acceleration = separation * flock.separationWeight +
                                   alignment * flock.alignmentWeight +
                                   cohesion * flock.cohesionWeight +
                                   boundary * flock.boundaryWeight;

            velocity += acceleration * Time.deltaTime;
            velocity = Vector3.ClampMagnitude(velocity, flock.maxSpeed);

            float speed = velocity.sqrMagnitude;
            if (speed < flock.minSpeed * flock.minSpeed)
            {
                velocity = velocity.normalized * flock.minSpeed;
            }

            myTransform.position += velocity * Time.deltaTime;

            if (velocity.sqrMagnitude > 0.001f)
            {
                myTransform.rotation = Quaternion.LookRotation(velocity);
            }
        }

        private Vector3 CalculateBoundary()
        {
            Vector3 toCenter = flock.flockCenter - position;
            float distance = toCenter.magnitude;
            float boundaryStart = flock.boundaryRadius - flock.boundaryBuffer;

            if (distance > boundaryStart)
            {
                float strength = (distance - boundaryStart) / flock.boundaryBuffer;
                return toCenter.normalized * strength;
            }

            return Vector3.zero;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, boundaryRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, boundaryRadius - boundaryBuffer);
    }
}
