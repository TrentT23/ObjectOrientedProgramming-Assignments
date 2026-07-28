/*****************************************************************************************************************************
*** TEAM MEMBERS: Trent Tiegs, Kasen Janssen, Samweli Yoweli                                                               ***   
*** CLASS : CSC 346                                                                                                        ***                      
*** ASSIGNMENT : 3                                                                                                         ***    
*** DUE DATE : 3/7/25                                                                                                      ***           
*** INSTRUCTOR : GAMRADT                                                                                                   ***                     
******************************************************************************************************************************
*** DESCRIPTION : The assigmnent was to create an Abstract Data Type defining role-based chararcters in Namespace RoleNS.  ***
*** Consists of three main files -- Hero.cs, Global.cs, and Role.cs                                                        ***
*** Program.cs -- Used for testing and debugging on Assignment 3. Tested default constructor, as well as parameterized     ***
*** constructor.                                                                                                           ***                                                                        
*****************************************************************************************************************************/


using RoleNS;

class Program
{
static void Main()
    {
        Console.WriteLine("Testing Role Class:");
            Hero hero1  = new Hero();
            Console.WriteLine(hero1);

            Console.WriteLine("Testing Role Class:");
            Hero hero2  = new Hero("Trent", Global.Race.DWARF, 150, 50, Global.Weapon.SWORD);
            //Role role2 = new Role("Jerry", Global.Race.WITCHER);
            Console.WriteLine(hero2);
           // Console.WriteLine(role2);

            Console.WriteLine("Testing Role Class:");
            Hero hero3  = new Hero("Kasen", Global.Race.HUMAN, 90, 100, Global.Weapon.MACE);
            Console.WriteLine(hero3);

            Console.WriteLine("Testing Role Class:");
            Hero hero4  = new Hero("Sam", Global.Race.VAMPIRE, 250, 15, Global.Weapon.SPELL);
            Console.WriteLine(hero4);
    

    }   

}