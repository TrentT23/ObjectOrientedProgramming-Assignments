/***************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                             ***   
*** CLASS : CSC 346                                                                                                      ***                      
*** ASSIGNMENT : 2                                                                                                       ***    
*** DUE DATE : 2/21/25                                                                                                   ***           
*** INSTRUCTOR : GAMRADT                                                                                                 ***                     
****************************************************************************************************************************
*** DESCRIPTION : The assignment was to create an Abstract Data Type defining role-based characters using a              ***
*** namespace RoleNS. The namespace consists of three main files:                                                        ***
*** Global.cs -- Contains enumerations for the RACE and WEAPON of the Role                                               ***
*** IView.cs -- Contains the interface for the view methods, vertical view and horizontal view                           ***
*** Role.cs -- Defines the IView interface methods, as well as the constructor for the role, containing the attributes   ***
*** Name, Race, Health, Protection, and Weapon.                                                                          ***
***************************************************************************************************************************/


namespace RoleNS
{
    //Global class gives single location for data type used and manage easier
    public class Global
    {
        //Enumeration for a character to have a different type of Race
        public enum Race 
        {
            DRAGON, WITCHER, VAMPIRE
        }
        //Enumeration for a character to have a different type of Race
        public enum Weapon 
        {
            AXE, MACE, SWORD, SPELL
        }
    }
}