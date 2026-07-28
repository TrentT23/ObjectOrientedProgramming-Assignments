/******************************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                                            ***
*** CLASS : CSC 346                                                                                                                     ***    
*** ASSIGNMENT : 4                                                                                                                      ***
*** DUE DATE : 4/7/25                                                                                                                  ***
*** INSTRUCTOR : GAMRADT                                                                                                                ***  
*******************************************************************************************************************************************
*** DESCRIPTION: This program will deserialize a JSON file and create a list of nodes representing a graph. The program                 ***
*** allows depth first search and breadth first search to be performed on the graph.                                                    ***                                                                                                                                                                   
*******************************************************************************************************************************************/

namespace GraphNS
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string path = "Tiegs4/testingGraphs.json";
                Graph graph = new Graph(path);

               // Console.WriteLine("Breadth First Search:");
                graph.BreadthFS(0);
                Console.Write("\n");
                //Console.WriteLine("\nDepth First Search:");
                graph.DepthFS(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Occurred: " + ex);
            }
        }
    }
}