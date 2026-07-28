/******************************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                                            ***
*** CLASS : CSC 346                                                                                                                     ***    
*** ASSIGNMENT : 4                                                                                                                      ***
*** DUE DATE : 4/7/25                                                                                                                 ***
*** INSTRUCTOR : GAMRADT                                                                                                                ***  
*******************************************************************************************************************************************
*** DESCRIPTION: This program will deserialize a JSON file and create a list of nodes representing a graph. The program                 ***
*** allows depth first search and breadth first search to be performed on the graph.                                                    ***
*** Node.cs -- Defines a Node Class that contains the attributes ID (int), WasVisited (bool), and a List of booleans called             ***
*** AdjacentNodes                                                                                                                       ***                                                            
*******************************************************************************************************************************************/
namespace GraphNS
{
    public class Node
    {
       public int Id {get; set;}
       public Boolean WasVisited {get; set;}
       public List <Boolean> AdjacentNodes {get; set;} = new List<bool>();
    }
}