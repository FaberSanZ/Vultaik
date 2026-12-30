using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Vultaik
{
    public sealed class World
    {
        private int _nextId = 1;
        private readonly Dictionary<Type, object> _pools = new();

        public Entity CreateEntity() => new(_nextId++);


        public ref T Set<T>(Entity entity) where T : struct
        {
            return ref CollectionsMarshal.GetValueRefOrAddDefault(GetPool<T>(), entity.Id, out _);
        }

        public ref T Get<T>(Entity entity) where T : struct
        {
            Dictionary<int, T> pool = GetPool<T>();

            return ref CollectionsMarshal.GetValueRefOrNullRef(pool, entity.Id);
        }


        public bool Has<T>(Entity entity) where T : struct => GetPool<T>().ContainsKey(entity.Id);



        public IEnumerable<Entity> Query<T1, T2>() where T1 : struct where T2 : struct
        {
            for (int id = 1; id < _nextId; id++)
            {
                Entity entity = new(id);

                if (Has<T1>(entity) && Has<T2>(entity))
                    yield return entity;
            }
        }


        private Dictionary<int, T> GetPool<T>() where T : struct
        {
            if (!_pools.TryGetValue(typeof(T), out object? pool))
            {
                pool = new Dictionary<int, T>();
                _pools.Add(typeof(T), pool);
            }

            return (Dictionary<int, T>)pool;
        }

    }
}
