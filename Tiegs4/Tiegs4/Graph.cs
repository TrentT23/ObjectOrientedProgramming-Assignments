/******************************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                                            ***
*** CLASS : CSC 346                                                                                                                     ***    
*** ASSIGNMENT : 4                                                                                                                      ***
*** DUE DATE : 4/7/25                                                                                                                  ***
*** INSTRUCTOR : GAMRADT                                                                                                                ***  
*******************************************************************************************************************************************
*** DESCRIPTION: This program will deserialize a JSON file and create a list of nodes representing a graph. The program                 ***
*** allows depth first search and breadth first search to be performed on the graph.                                                    ***
*** Graph.cs -- The graph class defines a list of nodes based on the JSON file that was passed through the ReadData                     ***
*** method. The ReadData, DepthFS, and BreadthFS methods are declared in interfaces, and are implemented in the graph class.            ***
*** The BreadthFS and DepthFS use the ViewNode, FindAdjacentUnvisitedNode, and ResetVisited methods in order to traverse through the    ***
*** graph correctly and provide output to the user.                                                                                     ***                                                                                   
*******************************************************************************************************************************************/
using System.Text.Json;

namespace GraphNS
{
    public class Graph : ISearchAlgorithms, IProcessData
    {
       private List<Node> _nodes { get; set; } = new List<Node>();
      
      /********************************************************************
        *** Graph Constructor ***
        *********************************************************************
        *** DESCRIPTION : Takes in a path to pass to the ReadData method. ***
        *** INPUT ARGS : filePath (string) - the relative path to the JSON file. ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : void ***
        ********************************************************************/
       public Graph(string filePath)
       {
            ReadData(filePath);
       }

        /********************************************************************
        *** METHOD ReadData ***
        *********************************************************************
        *** DESCRIPTION : Reads a JSON file, deserializes it, and populates the graph's node list. ***
        *** INPUT ARGS : filePath (string) - the relative path to the JSON file. ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : void ***
        ********************************************************************/
        public void ReadData (string filePath)
        {
            try
            {
                string jsonData = File.ReadAllText(filePath);

                // Deserialize the JSON data into a list of nodes
                _nodes = JsonSerializer.Deserialize<List<Node>>(jsonData) ?? new List<Node>();
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error reading file: " + ex.Message);
                _nodes = new List<Node>();
            }
        }

        /********************************************************************
        *** METHOD ViewNode ***
        *********************************************************************
        *** DESCRIPTION : Displays the ID of a given node on the console. ***
        *** INPUT ARGS : node (Node) - the node to be displayed. ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : void ***
        ********************************************************************/
        private static void ViewNode(Node node)
        {
            Console.Write(node.Id + " ");
        }

        /********************************************************************
        *** METHOD FindAdjacentUnvisitedNode ***
        *********************************************************************
        *** DESCRIPTION : Finds the first adjacent unvisited node for a given node. ***
        *** INPUT ARGS : node (Node) - the node whose adjacency list is checked. ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : Node? - the first adjacent unvisited node, or null if none exist. ***
        ********************************************************************/
        private Node? FindAdjacentUnvisitedNode(Node node) // Will find the first adjacent unvisited node, used in DepthFS and BreadthFS
        {
            for (int i = 0; i < node.AdjacentNodes.Count; i++) // Search through adjacent nodes list to find the first adjacent node (basically finding the Id)
            {
                if (node.AdjacentNodes[i] == true) // When found...
                {
                    for (int j = 0; j < _nodes.Count; j++) // Search through all nodes to find the matching ID to the index of the adjacent list
                    {
                        if (_nodes[j].Id == i && !_nodes[j].WasVisited) // Check the see if the Id match and it wasn't already visited
                        {
                            return _nodes[j]; 
                        }
                    }
                }
            }
            return null;
        }

        /********************************************************************
        *** METHOD ResetVisitedSet ***
        *********************************************************************
        *** DESCRIPTION : Resets the 'WasVisited' property of all nodes to false. ***
        *** INPUT ARGS : None ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : void ***
        ********************************************************************/
        private void ResetVisitedSet() // Resets each nodes 'wasVisited' boolean to false, allowing DepthFS and BreadthFS to be ran again by the user
        { 
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].WasVisited = false;
            }
        }

        public Queue<Node> Queue{get; set;} = new Queue<Node>();
        public Stack<Node> Stack{get; set;} = new Stack<Node>();

        /********************************************************************
        *** METHOD DepthFS ***
        *********************************************************************
        *** DESCRIPTION : Performs a depth-first search traversal starting from a given node. ***
        *** INPUT ARGS : start (int) - the index of the starting node. ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : void ***
        ********************************************************************/
        public void DepthFS(int start)
        {
            Node root = new Node();

            for (int i = 0; i < _nodes.Count; i++)
            {
                if (_nodes[i].Id == start)
                {
                    root = _nodes[i];
                    break;
                }
            }

            ViewNode(root);
            Stack.Clear();
            Stack.Push(root); 
            root.WasVisited = true;

            while(Stack.Count > 0)
            {
                Node current = Stack.Peek();
                Node? adjacent = FindAdjacentUnvisitedNode(current);
                if (adjacent != null)
                {
                    adjacent.WasVisited = true;
                    ViewNode(adjacent);
                    Stack.Push(adjacent);
                }
                else
                {
                    Stack.Pop();
                }
            }  
            ResetVisitedSet();
            Console.WriteLine();
        }

        /********************************************************************
        *** METHOD BreadthFS ***
        *********************************************************************
        *** DESCRIPTION : Performs a breadth-first search traversal starting from a given node. ***
        *** INPUT ARGS : start (int) - the index of the starting node. ***
        *** OUTPUT ARGS : None ***
        *** IN/OUT ARGS : None ***
        *** RETURN : void ***
        ********************************************************************/
        public void BreadthFS(int start)
        {
            Node root = new Node();

            for (int i = 0; i < _nodes.Count; i++) // iterate through the _nodes list
            {
                if (_nodes[i].Id == start) // find the node who's ID matches with the ID passed through
                {
                    root = _nodes[i]; // set the root equal to it
                    break;
                }
            }

            ViewNode(root); // Print out the node
            Queue.Clear();
            Queue.Enqueue(root);
            root.WasVisited = true;

            while(Queue.Count > 0)
            {
                Node current = Queue.Dequeue();
                Node? adjacent;
                while ((adjacent = FindAdjacentUnvisitedNode(current)) != null)
                {
                    adjacent.WasVisited = true;
                    ViewNode(adjacent);
                    Queue.Enqueue(adjacent);
                }
            }    
            ResetVisitedSet();
            Console.WriteLine();
        }
    }
}