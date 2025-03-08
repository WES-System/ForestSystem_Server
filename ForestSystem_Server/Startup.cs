using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(ForestSystem_Server.Startup))]

namespace ForestSystem_Server
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.MapSignalR();
        }
    }
}
