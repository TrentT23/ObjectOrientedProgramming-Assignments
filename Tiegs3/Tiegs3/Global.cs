/*****************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                               ***   
*** CLASS : CSC 346                                                                                                        ***                      
*** ASSIGNMENT : 3                                                                                                         ***    
*** DUE DATE : 3/7/25                                                                                                      ***           
*** INSTRUCTOR : GAMRADT                                                                                                   ***                     
******************************************************************************************************************************
*** DESCRIPTION : The assigmnent was to create an Abstract Data Type defining role-based chararcters in Namespace RoleNS.  ***
*** Consists of three main files -- Hero.cs, Global.cs, and Role.cs                                                        ***
*** Global.cs -- Global.cs contains the enumerations for Race and Weapon used by the Role and Hero class                   ***                                                                        
*****************************************************************************************************************************/


namespace RoleNS
{
    //Global class gives single location for data type used and manage easier
    public static class Global
    {
        //Enumeration for a character to have a different type of Race
        public enum Race 
        {
            DRAGON, DWARF, HUMAN, WITCHER, VAMPIRE
        }
        //Enumeration for a character to have a different type of Race
        public enum Weapon 
        {
            AXE, MACE, SPELL, SWORD
        }
    }
}