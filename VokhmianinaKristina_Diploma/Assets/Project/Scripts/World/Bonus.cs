using UnityEngine;
using Zenject;
using Project.Core;

namespace Project.World
{
    public class Bonus : MonoBehaviour, IPoolable<IMemoryPool>, IPoolableObject
    {
        public enum BonusType { Magnet, Shield, Boost }
        public BonusType Type;

        private IMemoryPool _pool;
        private SignalBus _signalBus;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public void OnSpawned(IMemoryPool pool)
        {
            _pool = pool;
        }

        public void OnDespawned() { }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _signalBus.Fire(new BonusCollectedSignal(Type));
                
                if (_pool != null) _pool.Despawn(this);
            }
        }

        public void Despawn()
        {
            if (_pool == null) return;
            _pool.Despawn(this);
        }

        public class Pool : MemoryPool<Bonus> { }
    }
}
