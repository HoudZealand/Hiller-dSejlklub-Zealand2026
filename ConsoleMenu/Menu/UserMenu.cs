using ConsoleMenu.Controllers.Members;
using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using SailingLibrary.Services;

namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        private MemberRepository _memberRepository = new();

        private static string mainMenuChoices = "\t1. Add Member\n\t" +
                                                "2. Update Member\n\t" +
                                                "3. Remove Member\n\t" +
                                                "4. See All Members (non-admin)\n\t" +
                                                "5. See All Members (admin)\n\t" +
                                                "6.----\n\t" +
                                                "7.----\n\t" +
                                                "8.----\n\t" +
                                                "Q.Afslut\n\n\t" +
                                                "Indtast valg:";
        private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }
        public void ShowMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        // Add Member
                        Console.WriteLine("Choice 1");
                        Console.WriteLine("Enter name:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Enter phone number:");
                        string phone = Console.ReadLine();
                        Console.WriteLine("Enter email:");
                        string email = Console.ReadLine();
                        Console.WriteLine("Enter address:");
                        string address = Console.ReadLine();
                        Console.WriteLine("Enter member type:");
                        foreach (MemberType thisMemberType in Enum.GetValues(typeof(MemberType)))
                        {
                            Console.Write((int)thisMemberType + " ");
                            Console.WriteLine(thisMemberType);
                        }
                        MemberType memberType = (MemberType)Convert.ToInt32(Console.ReadLine());
                        AddMemberController addMemberController = new(name, phone, email, address, memberType, _memberRepository);
                        addMemberController.AddMember();
                        Console.WriteLine($"Member {name} has been added");
                        Console.ReadKey();
                        break;
                    case "2":
                        // Update Member
                        Console.WriteLine("Choice 2");
                        Console.WriteLine("Enter phone number of member to update:");
                        foreach (IMember member in _memberRepository.GetAll())
                        {
                            Console.Write(member.Name + " ");
                            Console.WriteLine(member.Phone);
                        }
                        string oldPhone = Console.ReadLine();
                        Console.WriteLine("Enter new member type:");
                        foreach (MemberType thisMemberType in Enum.GetValues(typeof(MemberType)))
                        {
                            Console.Write((int)thisMemberType + " ");
                            Console.WriteLine(thisMemberType);
                        }
                        MemberType updatedMemberType = (MemberType)Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter new name:");
                        string? updatedName = Console.ReadLine();
                        Console.WriteLine("Enter new phone number:");
                        string? updatedPhone = Console.ReadLine();
                        Console.WriteLine("Enter new email:");
                        string? updatedEmail = Console.ReadLine();
                        Console.WriteLine("Enter new address:");
                        string? updatedAddress = Console.ReadLine();
                        _memberRepository.UpdateMember(oldPhone, updatedMemberType, updatedName, updatedPhone, updatedEmail, updatedAddress);
                        break;
                    case "3":
                        // Remove Member
                        Console.WriteLine("Choice 3");
                        Console.WriteLine("Enter phone number of member to remove:");
                        foreach (IMember member in _memberRepository.GetAll())
                        {
                            Console.Write(member.Name + " ");
                            Console.WriteLine(member.Phone);
                        }
                        string removingPhone = Console.ReadLine();
                        _memberRepository.RemoveMember(removingPhone);
                        Console.WriteLine("Member removed");
                        Console.ReadKey();
                        break;
                    case "4":
                        // See All Members (non-admin)
                        Console.WriteLine("Choice 4");
                        _memberRepository.PrintAll();
                        Console.ReadKey();
                        break;
                    case "5":
                        // See All Members (admin)
                        Console.WriteLine("Choice 5");
                        _memberRepository.AdminPrintAll();
                        Console.ReadKey();
                        break;
                    case "6":
                        // Add Event


                        break;
                    case "7":
                        // Remove Event


                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..4 eller q for afslut");
                        break;
                }
                theChoice = ReadChoice(mainMenuChoices);
            }
        }

    }

}
