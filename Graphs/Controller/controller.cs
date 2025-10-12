using System;
using SocialGraphApp.Model;
using SocialGraphApp.View;

namespace SocialGraphApp.Controller
{
    public class SocialGraphManager
    {
        private SocialNetwork network;
        private NetworkDisplay display;

        public SocialGraphManager(SocialNetwork network, NetworkDisplay display)
        {
            this.network = network;
            this.display = display;
        }

        public void SetupNetwork()
        {
            for (int i = 1; i <= 6; i++)
                network.AddPerson(i);

            network.ConnectPeople(1, 2, 2);
            network.ConnectPeople(1, 3, 4);
            network.ConnectPeople(2, 4, 1);
            network.ConnectPeople(3, 4, 3);
            network.ConnectPeople(4, 5, 2);
            network.ConnectPeople(5, 6, 1);

            network.BuildConnectionsMatrix();
        }

        public void Execute()
        {
            display.ShowConnectionsList(network.ConnectionsList);
            display.ShowConnectionsMatrix(network.ConnectionsMatrix, network.People);

            Console.Write("\nenter start user ID: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("\nenter destination user ID: ");
            int end = int.Parse(Console.ReadLine());

            var bfs = network.BreadthFirstSearch(start);
            display.ShowTraversalResult("BFS", bfs);

            var dfs = network.DepthFirstSearch(start);
            display.ShowTraversalResult("DFS", dfs);

            var (path, distance) = network.FindShortestPath(start, end);
            display.ShowShortestPath(path, distance);
        }
    }
}
