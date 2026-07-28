/*****************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                               ***   
*** CLASS : CSC 346                                                                                                        ***                      
*** ASSIGNMENT : 3                                                                                                         ***    
*** DUE DATE : 3/7/25                                                                                                      ***           
*** INSTRUCTOR : GAMRADT                                                                                                   ***                     
******************************************************************************************************************************
*** DESCRIPTION : The assigmnent was to create an Abstract Data Type defining role-based chararcters in Namespace RoleNS.  ***
*** Consists of three main files -- Hero.cs, Global.cs, and Role.cs                                                        ***
*** Role.cs -- Role.cs implements an abstract class, defining the name, race, and health attribute, as well as a ToString  ***
*** method for printing out Role information.                                                                              ***                                                                        
*****************************************************************************************************************************/


namespace RoleNS{
    public abstract class Role //Represents a role with different attributes such as Name, Race, Health, 
    {
        public string Name { get; set; }//Gets and sets name of role
        public Global.Race Race { get; set; }//Gets and sets race of role
        public short Health { get; set; }//Gets and sets health points of the role

        //Constructor
        //Inizliazes the instance for Role class with specific values or the default ones
        public Role(string name = "Geralt", Global.Race race = Global.Race.WITCHER , short health = 200)
        {
            Name = name;
            Race = race;
            Health = health;
        }

        // Copy Constructor
        //Builds new instance for Role class with copying from the previous existing role.
        public Role(Role role)
        {
            Name = role.Name;
            Race = role.Race;
            Health = role.Health;
        }


        /********************************************************************
         *** METHOD ToString ***
        *********************************************************************
        *** DESCRIPTION : This method overrides the base classes ToString 
        *** method. 
        *** It includes the properties(Name, Race, Health)
        *** INPUT ARGS : None
        *** OUTPUT ARGS : None
        *** IN/OUT ARGS : None
        *** RETURN : string - A string representation of the Role object
        ********************************************************************/
        public override string ToString()
        {
            return $"{"Name:",-13} {Name}\n" +
            $"{"Race:",-13} {Race}\n" +
            $"{"Health:",-13} {Health}\n";
        }
    }
}