using System;
using System.Collections.Generic;
using System.Web.Http.Dependencies;
using Apitest.Api.Controllers;
using Apitest.BLL.Interfaces;
using Apitest.BLL.Services;
using Apitest.DAL.Interfaces;
using Apitest.DAL.Repositories;

namespace Apitest.Api
{
    /// <summary>
    /// Resolveur de dependances simple pour injecter les services dans les controleurs.
    /// Dans un vrai projet, utiliser un conteneur IoC (Autofac, Unity, etc.).
    /// </summary>
    public class SimpleDependencyResolver : IDependencyResolver
    {
        public object GetService(Type serviceType)
        {
            if (serviceType == typeof(InterventionController))
            {
                var repository = new InterventionRepository();
                var service = new InterventionService(repository);
                return new InterventionController(service);
            }

            return null;
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return new List<object>();
        }

        public IDependencyScope BeginScope()
        {
            return this;
        }

        public void Dispose()
        {
        }
    }
}
