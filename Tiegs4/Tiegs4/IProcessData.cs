/******************************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                                            ***
*** CLASS : CSC 346                                                                                                                     ***    
*** ASSIGNMENT : 4                                                                                                                      ***
*** DUE DATE : 4/7/25                                                                                                                  ***
*** INSTRUCTOR : GAMRADT                                                                                                                ***  
*******************************************************************************************************************************************
*** DESCRIPTION: This program will deserialize a JSON file and create a list of nodes representing a graph. The program                 ***
*** allows depth first search and breadth first search to be performed on the graph.                                                    ***
*** IProcessData.cs -- Interface that declares the ReadData method. This is implemented in the Graph.cs file.                                                                                                                                                         
*******************************************************************************************************************************************/


namespace GraphNS
{  public interface IProcessData
    {
        void ReadData(string path);
    }
}