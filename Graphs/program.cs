using SocialGraphApp.Model;
using SocialGraphApp.Controller;
using SocialGraphApp.View;

namespace SocialGraphApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var network = new SocialNetwork();
            var display = new NetworkDisplay();
            var manager = new SocialGraphManager(network, display);

            manager.SetupNetwork();
            manager.Execute();
        }
    }
}
