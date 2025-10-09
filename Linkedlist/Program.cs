using MovieLinkedListApp.Controller;

namespace MovieLinkedListApp
{
	class Program
	{
		static void Main(string[] args)
		{
			MovieController controller = new MovieController();
			controller.Run();
		}
	}
}