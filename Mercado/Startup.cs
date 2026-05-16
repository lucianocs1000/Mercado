using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Mercado.Startup))]
namespace Mercado
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
