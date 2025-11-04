using System;
using System.Collections.Generic;
using Domain.SO;
using UnityEngine;

namespace Infrastructure.DI
{
    public class RepositoriesProvider : IRepositoriesProvider
    {
        private readonly Dictionary<Type, RepositoryBase> _repositories;

        public RepositoriesProvider(List<RepositoryBase> repositories)
        {
            _repositories = new Dictionary<Type, RepositoryBase>();
        
            foreach (var repository in repositories)
            {
                var type = repository.GetType();
            
                if (!_repositories.TryAdd(type, repository)) 
                    Debug.LogError($"Duplicate repository of type {type.Name}");
            }
        }

        public bool TryGetRepository<T>(out T repository) where T : RepositoryBase, new()
        {
            repository = null;

            var type = typeof(T);
            
            if (_repositories.TryGetValue(typeof(T), out var baseRepo))
            {
                repository = (T)baseRepo; // прямой каст, будет Exception, если тип неверный
                return true;
            }

            return false;
        }
    }
}