using EmployeeService.Web.Service;
using System;
using System.Net.Http;
using System.Web.Mvc;
using Unity;
using Unity.Lifetime;
using Unity.Mvc5;

namespace EmployeeService.Web
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();
            var httpClient = new HttpClient
            {
                BaseAddress = new System.Uri("http://localhost:5000/api/employees/")
            };
            container.RegisterInstance<HttpClient>(httpClient, new ContainerControlledLifetimeManager());
            
            // Register IEmployeeApiService
            container.RegisterType<IEmployeeApiService, EmployeeApiService>(new HierarchicalLifetimeManager());
            
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}