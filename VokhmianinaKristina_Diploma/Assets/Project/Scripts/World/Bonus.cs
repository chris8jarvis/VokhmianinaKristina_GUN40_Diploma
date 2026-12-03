using UnityEngine;
using Zenject;
using Project.Core;
using Project.Core.Upgrades; 

namespace Project.World
{
    public class Bonus : MonoBehaviour, IPoolable<IMemoryPool>, IPoolableObject
    {
        public enum BonusType { Magnet, Shield, Boost }
        public BonusType Type;

        private IMemoryPool _pool;
        private SignalBus _signalBus;
        private IBonusEffect _effect;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void Start()
        {
            //Выбор стратегии в зависимости от типа
            switch (Type)
            {
                case BonusType.Magnet: _effect = new MagnetEffect(); break;
                case BonusType.Shield: _effect = new ShieldEffect(); break;
                case BonusType.Boost: _effect = new BoostEffect(); break;
            }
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
                _signalBus.Fire(new BonusCollectedSignal(_effect));
                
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
