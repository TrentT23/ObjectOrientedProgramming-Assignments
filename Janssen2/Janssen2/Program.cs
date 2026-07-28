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

using System;
using RoleNS;

class Program()
{
    static void Main()//main is where programs get built from and exectution part starts
    {
        Role newRole = new Role(); // Test Default Role
        Role anotherRole = new Role("Orianna", Global.Race.VAMPIRE, 225, 35, Global.Weapon.SPELL);

        //More Roles possibilties with specific values
        Role role1 = new Role("Trent", Global.Race.DRAGON, 150, 50, Global.Weapon.SWORD);
        Role role2 = new Role("Kasen", Global.Race.WITCHER, 90, 190, Global.Weapon.SPELL);
        Role role3 = new Role("Samweli", Global.Race.VAMPIRE, 140, 20, Global.Weapon.AXE);

        //Will display the properties with the horizontal format
        newRole.ViewH();
        anotherRole.ViewV();

        //Displays the roles which is each character in horizontal format
        role1.ViewH();
        role2.ViewH();
        role3.ViewH();

        //Displays the roles which is each character in vertical format
        role1.ViewV();
        role2.ViewV();
        role3.ViewV();
    }
}
