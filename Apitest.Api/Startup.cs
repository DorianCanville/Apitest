using System.Web.Http;
using Apitest.BLL.Interfaces;
using Apitest.BLL.Services;
using Apitest.DAL.Interfaces;
using Apitest.DAL.Repositories;
using Owin;

namespace Apitest.Api
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            var config = new HttpConfiguration();

            // Activer le routage par attributs
            config.MapHttpAttributeRoutes();

            // Route par defaut (fallback)
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Enregistrement des dependances (DI simple sans conteneur externe)
            config.DependencyResolver = new SimpleDependencyResolver();

            config.EnsureInitialized();
            app.UseWebApi(config);
        }
    }
}
