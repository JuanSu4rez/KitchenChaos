using UnityEngine;

namespace _Project.Scripts
{
    public class Flammable : MonoBehaviour, ICanStartAFire
    {
        [SerializeField] private ParticleSystem fireParticles;
        [SerializeField] private float propagationDelay = 5f;
        [SerializeField] private float propagationDistance = 1f;
        private float _timeOfFireStart;

        public bool IsOnFire { get; private set; }

        private void Awake()
        {
            enabled = false;
            fireParticles?.gameObject.SetActive(false);
        }

        public void StartFire()
        {
            if (IsOnFire)
                return;

            IsOnFire = true;
            _timeOfFireStart = Time.time;
            enabled = true;

            if (fireParticles is null)
                return;
            
            fireParticles.gameObject.SetActive(true);
            fireParticles.Play();
        }

        // TODO - Call when implementing the fire extinguishing mechanic
        public void StopFire()
        {
            IsOnFire = false;
            enabled = false;

            if (fireParticles is null)
                return;
            
            fireParticles.Stop();
            fireParticles.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (Time.time >= _timeOfFireStart + propagationDelay)
                Propagate();
        }

        private void Propagate()
        {
            bool didHit = Physics.Raycast(transform.position, transform.right, out RaycastHit hit, propagationDistance);
            Debug.DrawRay(transform.position, transform.right * propagationDistance, didHit ? Color.green : Color.red);
            if(didHit)
            {
                if (hit.transform.TryGetComponent(out Flammable flammable))
                {
                    flammable.StartFire();
                }
            }
            
            didHit = Physics.Raycast(transform.position, -transform.right, out hit, propagationDistance);
            Debug.DrawRay(transform.position, -transform.right * propagationDistance, didHit ? Color.green : Color.red);
            if(didHit)
            {
                if (hit.transform.TryGetComponent(out Flammable flammable))
                {
                    flammable.StartFire();
                }
            }
        }
    }
}
