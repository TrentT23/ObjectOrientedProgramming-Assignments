/*******************************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                                             ***
*** CLASS : CSC 346                                                                                                                      ***    
*** ASSIGNMENT : 4                                                                                                                       ***
*** DUE DATE : 4/7/25                                                                                                                    ***
*** INSTRUCTOR : GAMRADT                                                                                                                 ***  
********************************************************************************************************************************************
*** DESCRIPTION: This program will deserialize a JSON file and create a list of nodes representing a graph. The program                  ***
*** allows depth first search and breadth first search to be performed on the graph.                                                     ***
*** ISearchAlgorithms.cs -- Interface that defines a stack and queue data type, as well as the declarations of the methods BreadthFS and ***
*** DepthFS. This is all implemented into the Graph.cs file                                                                              ***                                                                                                  ***                             
*******************************************************************************************************************************************/

namespace GraphNS
{
    public interface ISearchAlgorithms
    {
        Queue<Node> Queue{get; set;}
        Stack<Node> Stack{get; set;}

        void BreadthFS(int start);
        void DepthFS(int start);
    }
    
}


 