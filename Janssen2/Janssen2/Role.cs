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

namespace RoleNS{
    public class Role : IView //Represents a role with different attributes such as Name, Race, Health, Protection
    {
        // Properties of the Role class
        public string Name { get; set; } // Name of the role 
        public Global.Race Race { get; set; } // Race of the character
        public short Health { get; set; } // Health points of the character
        public short Protection { get; set; } // Protection points of the character
        public Global.Weapon Weapon { get; set; } // Weapon the character is using

        //Constructor to initialize the properties with default values
        public Role(string Name = "Geralt", Global.Race Race = Global.Race.WITCHER , short Health = 200, short Protection = 50, Global.Weapon Weapon = Global.Weapon.AXE)
        {
            this.Name = Name; // Set the name property
            this.Race = Race; // Set the race property
            this.Health = Health; // Set the health property
            this.Protection = Protection; // Set the protection property
            this.Weapon = Weapon; // Set the weapon property
        }

        // Copy Constructor to create a new Role object with the same properties as the original Role object
        public Role(Role role)
        {
            Name = role.Name; // Copy the name property from the original Role
            Race = role.Race; // Copy the Race property from the original Role 
            Health = role.Health; // Copy the Health property from the original Role
            Protection = role.Protection; // Copy the Protection property from the original Role
            Weapon = role.Weapon; // Copy the Weapon property from the original Role
        }

        /******************************************************
        *** METHOD ViewH
        *******************************************************
        *** DESCRIPTION : This method prints the attributes of the Role object in a horizontal format
        *** INPUT ARGS : None
        *** OUTPUT ARGS : None
        *** IN/OUT ARGS : None
        *** RETURN : None
        *****************************************************/

        public void ViewH()
        {
            Console.WriteLine("{0,-15} {1,-15} {2,-15} {3,-15} {4, -15}", "Name", "Race", "Health", "Protection", "Weapon"); // Allows for 15 spaces to print between each title word
            Console.WriteLine("---------------------------------------------------------------------------"); // Prints a bar below the title words
            Console.WriteLine("{0,-15} {1,-15} {2,-15} {3,-15} {4, -15}", Name, Race, Health, Protection, Weapon); // Prints the actual information, aligns with the title words
            Console.WriteLine(""); // Prints an empty line for readability
        }

        /******************************************************
        *** METHOD ViewV
        *******************************************************
        *** DESCRIPTION : This method prints the attributes of the Role object in a vertical format
        *** INPUT ARGS : None
        *** OUTPUT ARGS : None
        *** IN/OUT ARGS : None
        *** RETURN : None
        *****************************************************/
        
        public void ViewV()
        {
            Console.WriteLine("{0,-13} {1}", "Name:", Name); // Allows for thirteen spaces between the Title word and the information itself.
            Console.WriteLine("{0,-13} {1}", "Race:", Race);
            Console.WriteLine("{0,-13} {1}", "Health:", Health);
            Console.WriteLine("{0,-13} {1}", "Protection:", Protection);
            Console.WriteLine("{0,-13} {1}", "Weapon:", Weapon);
            Console.WriteLine(""); // Prints an empty line for readability

        }
    }
}
