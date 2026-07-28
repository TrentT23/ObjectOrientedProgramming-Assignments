/*****************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                               ***   
*** CLASS : CSC 346                                                                                                        ***                      
*** ASSIGNMENT : 3                                                                                                         ***    
*** DUE DATE : 3/7/25                                                                                                      ***           
*** INSTRUCTOR : GAMRADT                                                                                                   ***                     
******************************************************************************************************************************
*** DESCRIPTION : The assigmnent was to create an Abstract Data Type defining role-based chararcters in Namespace RoleNS.  ***
*** Consists of three main files -- Hero.cs, Global.cs, and Role.cs                                                        ***
*** Hero.cs -- Hero.cs implements a class with the attributes of protection and weapon, as well as inheriting attributes   ***
*** from the role class. Hero also containes a ToString method for displaying all character information                    ***                                                                        
*****************************************************************************************************************************/


namespace RoleNS
{
    public class Hero : Role 
    {
        public short Protection { get; set; }//Gets or sets the protection ponts for the role
        public Global.Weapon Weapon { get; set; }//Gets or sets the weapon equiped by role

    // Default constructor for Hero Class
    public Hero() : base()
    {
        Protection = 50;
        Weapon = Global.Weapon.AXE;
    }

    // Parameterized constructor for Hero class
    public Hero(string name, Global.Race race, short health, short protection = 50, Global.Weapon weapon = Global.Weapon.AXE) : base(name, race, health)
    {
        Protection = protection;
        Weapon = weapon;
    }

    // Copy constructor for Hero class
    public Hero(Hero hero) : base(hero)
    {
        Protection = hero.Protection;
        Weapon = hero.Weapon;
    }

    /********************************************************************
    *** METHOD ToString ***
    *********************************************************************
    *** DESCRIPTION : This method overrides the ToString method from the
    *** base class to provide a string representation of the Hero object.
    *** It includes the properties from the base Role class (Name, Race,
    *** Health) as well as the Hero-specific properties (Protection, Weapon).
    *** INPUT ARGS : None
    *** OUTPUT ARGS : None
    *** IN/OUT ARGS : None
    *** RETURN : string - A string representation of the Hero object, 
    *** along with the information from the Role Class
    ********************************************************************/
    public override string ToString()
    {
        return base.ToString() + $"{"Protection:",-13} {Protection}\n" +
        $"{"Weapon:",-13} {Weapon}\n";
    }

    }
}