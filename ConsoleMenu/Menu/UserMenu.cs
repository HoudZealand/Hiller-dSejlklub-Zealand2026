using ConsoleMenu.Controllers.Boats;
using ConsoleMenu.Controllers.Members;
using SailingLibrary.Data;
using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using SailingLibrary.Services;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        private static int optNo;
        private static int NewNo { get { return ++optNo; } }
        private MemberRepository _memberRepository = new();
        private EventRepository _eventRepository = new();
        private BoatRepository _boatRepository = new();
        private BlogPostRepository _blogPostRepository = new();

        private static Dictionary<MemberType, List<MemberType>> _accessors = new Dictionary<MemberType, List<MemberType>>()
        {
            { MemberType.Admin, new List<MemberType>() {MemberType.Admin, MemberType.Coach, MemberType.Member} },
            { MemberType.Coach, new List<MemberType>() {MemberType.Coach, MemberType.Member} },
            { MemberType.Member, new List<MemberType>() {MemberType.Member} }
        };

        private List<Tuple<string, MemberType>> _menuOptions = new List<Tuple<string, MemberType>>()
        {
            new Tuple<string,MemberType>("Add Member", MemberType.Admin),
            new Tuple<string,MemberType>("Update Member", MemberType.Admin),
            new Tuple<string,MemberType>("Remove Member", MemberType.Admin),
            new Tuple<string,MemberType>("View All Members", MemberType.Member),
            new Tuple<string,MemberType>("View All Members (Admin)", MemberType.Admin),
            new Tuple<string,MemberType>("Create New Event", MemberType.Admin),
            new Tuple<string,MemberType>("Remove Event", MemberType.Admin),
            new Tuple<string,MemberType>("View All Events", MemberType.Member),
            new Tuple<string,MemberType>("Edit Event", MemberType.Admin),
            new Tuple<string,MemberType>("Add boat", MemberType.Admin),
            new Tuple<string,MemberType>("Update boat", MemberType.Admin),
            new Tuple<string,MemberType>("Remove boat", MemberType.Admin),
            new Tuple<string,MemberType>("See all boats", MemberType.Member),
            new Tuple<string,MemberType>("Add Blog Post", MemberType.Admin),
            new Tuple<string,MemberType>("Edit Blog Post", MemberType.Admin),
            new Tuple<string,MemberType>("Remove Blog Post", MemberType.Admin),
            new Tuple<string,MemberType>("Book A Boat", MemberType.Member),
            new Tuple<string,MemberType>("View Active Bookings", MemberType.Member),
            new Tuple<string,MemberType>("End Booking", MemberType.Member),
            new Tuple<string,MemberType>("View Member Statistics", MemberType.Admin),
            new Tuple<string,MemberType>("View Boat Statistics", MemberType.Admin),
            new Tuple<string,MemberType>("Register For Event", MemberType.Member),
            new Tuple<string,MemberType>("View All Registered For Event", MemberType.Member)
        };
        Dictionary<int, int> _activeMenu;
        private string _choices;

        private void LoadMenuOptions()
        {
            Console.WriteLine("Enter member type");
            _choices = "";
            MemberType memberType;
            while(!Enum.TryParse(Console.ReadLine(), out memberType))
            {
                Console.WriteLine("Enter member type");
            }

            _activeMenu = new Dictionary<int, int>();
            int choiceNo = 1;
            for(int i = 0; i<_menuOptions.Count; i++)
            {
                if (_accessors[memberType].Contains(_menuOptions[i].Item2))
                {
                    _activeMenu.Add(choiceNo, i + 1);
                    _choices += $"\t{choiceNo}. {_menuOptions[i].Item1}\n";
                    choiceNo++;
                }
            }
            _activeMenu.Add(99, 99);
            _choices += "\t99. Switch User Type\n";
            _activeMenu.Add(999, 999);
            _choices += "\t999. Add Mock Data\n";
            _choices += "\tQ. Afslut\n\n\tIndtast Valg: ";
        }

        public void ShowMenu()
        {
            LoadMenuOptions();
            string selection = "";
            int selectionInt;
            while(selection != "q")
            {
                Console.Clear();
                Console.Write(_choices);
                selection = Console.ReadLine();
                if (int.TryParse(selection, out selectionInt))
                {
                    try
                    {
                        Console.Clear();
                        Console.WriteLine($"Choice {selectionInt}");

                        SelectOption(_activeMenu[selectionInt].ToString());
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.StackTrace);
                    }
                }
            }
        }

        private void SelectOption(string s)
        {
            switch (s)
            {
                // hey jeg har tilføjet curly brackets til alle dele af switch statementet.
                // basically uden dem vil alle lokale variabler der bliver lavet være delt mellem
                // alle cases i switch statementet.
                // f.eks. name fra case 1 kan tilgås fra alle steder, hvilket kan være irriterende.
                case "1":
                    {
                        // Add Member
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
                    }
                case "2":
                    {
                        // Update Member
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
                        Console.WriteLine("Enter new name (ENTER to skip):");
                        string? updatedName = Console.ReadLine();
                        Console.WriteLine("Enter new phone number (ENTER to skip):");
                        string? updatedPhone = Console.ReadLine();
                        Console.WriteLine("Enter new email (ENTER to skip):");
                        string? updatedEmail = Console.ReadLine();
                        Console.WriteLine("Enter new address (ENTER to skip):");
                        string? updatedAddress = Console.ReadLine();
                        _memberRepository.UpdateMember(oldPhone, updatedMemberType, updatedName, updatedPhone, updatedEmail, updatedAddress);
                        break;
                    }
                case "3":
                    {
                        // Remove Member
                        Console.WriteLine("Enter phone number of member to remove:");
                        foreach (IMember member in _memberRepository.GetAll())
                        {
                            Console.Write(member.Name + " ");
                            Console.WriteLine(member.Phone);
                        }
                        string removingPhone = Console.ReadLine();
                        try
                        {
                            _memberRepository.RemoveMember(removingPhone);
                        }
                        catch (KeyNotFoundException knfe)
                        {
                            Console.WriteLine("Invalid phone number: " + knfe.Message);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        Console.ReadKey();
                        break;
                    }
                case "4":
                    {
                        // See All Members (non-admin)
                        _memberRepository.PrintAll();
                        Console.ReadKey();
                        break;
                    }
                case "5":
                    {
                        // See All Members (admin)
                        _memberRepository.AdminPrintAll();
                        Console.ReadKey();
                        break;
                    }
                case "6":
                    {
                        // Add Event
                        Console.WriteLine("Enter event info");
                        string info = Console.ReadLine();
                        if (info == null)
                        {
                            Console.WriteLine("Event info cannot be empty");
                            Console.ReadLine();
                            break;
                        }

                        _memberRepository.PrintAll();
                        Console.WriteLine("Enter event host by name");
                        IMember creator;
                        try
                        {
                            creator = _memberRepository.GetMemberByName(Console.ReadLine());
                        }
                        catch (ArgumentException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Enter the day of the event (dd-mm-yyyy format)");
                        string[] fullDate = Console.ReadLine().Split('-');
                        int year, month, day;
                        try
                        {
                            year = int.Parse(fullDate[2]);
                            month = int.Parse(fullDate[1]);
                            day = int.Parse(fullDate[0]);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Enter the start-time of the event (hh:mm format)");
                        string[] fullStartTime = Console.ReadLine().Split(':');
                        int startHour, startMinute;
                        try
                        {
                            startHour = int.Parse(fullStartTime[1]);
                            startMinute = int.Parse(fullStartTime[0]);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }
                        DateTime startDate = new DateTime(year, month, day, startHour, startMinute, 0);

                        Console.WriteLine("Enter the end-time of the event (hh:mm format)");
                        string[] fullEndTime = Console.ReadLine().Split(':');
                        int endHour, endMinute;
                        try
                        {
                            endHour = int.Parse(fullEndTime[1]);
                            endMinute = int.Parse(fullEndTime[0]);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }
                        DateTime endDate = new DateTime(year, month, day, endHour, endMinute, 0);

                        _eventRepository.AddEvent(new Event(info, creator, startDate, endDate));

                        break;
                    }
                case "7":
                    {
                        // Remove Event
                        _eventRepository.PrintAll();
                        if (_eventRepository.Count == 0) Console.WriteLine("nothing here :(");
                        Console.WriteLine("Select event by ID");
                        string selectedString = Console.ReadLine();
                        while (selectedString == null)
                        {
                            Console.WriteLine("Enter an ID");
                            selectedString = Console.ReadLine();
                        }
                        int selectedInt;
                        try
                        {
                            selectedInt = int.Parse(selectedString);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }
                        try
                        {
                            _eventRepository.RemoveEvent(selectedInt);
                        }
                        catch (ArgumentException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                        }

                        break;
                    }
                case "8":
                    {
                        // Show All Events
                        _eventRepository.PrintAll();
                        if (_eventRepository.Count == 0) Console.WriteLine("nothing here :(");
                        Console.ReadLine();

                        break;
                    }
                case "9":
                    {
                        // Edit event
                        _eventRepository.PrintAll();
                        if (_eventRepository.Count == 0) Console.WriteLine("nothing here :(");
                        Console.WriteLine("Select event by ID");
                        string selectedString = Console.ReadLine();
                        while (selectedString == null)
                        {
                            Console.WriteLine("Enter an ID");
                            selectedString = Console.ReadLine();
                        }
                        int selectedInt;
                        try
                        {
                            selectedInt = int.Parse(selectedString);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Enter event info (leave empty if you don't want to edit)");
                        string? info = Console.ReadLine();

                        /*_memberRepository.PrintAll();
                        Console.WriteLine("Enter event host by name (leave empty if you don't want to edit)");
                        IMember? creator;
                        string? selectedMember = Console.ReadLine();
                        if (selectedMember != null)
                        {
                            try
                            {
                                creator = _memberRepository.GetMemberByName(Console.ReadLine());
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadLine();
                                break;
                            }
                        }
                        else creator = null;*/

                        Console.WriteLine("Enter the day of the event (dd-mm-yyyy format) (leave empty if you don't want to edit)");
                        string? fullDateString = Console.ReadLine();
                        DateTime? startDate, endDate;

                        if (fullDateString != "")
                        {
                            string[] fullDate = fullDateString.Split('-');
                            int year, month, day;
                            try
                            {
                                year = int.Parse(fullDate[2]);
                                month = int.Parse(fullDate[1]);
                                day = int.Parse(fullDate[0]);
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.StackTrace);
                                Console.ReadLine();
                                break;
                            }

                            Console.WriteLine("Enter the start-time of the event (hh:mm format)");
                            string[] fullStartTime = Console.ReadLine().Split(':');
                            int startHour, startMinute;
                            try
                            {
                                startHour = int.Parse(fullStartTime[1]);
                                startMinute = int.Parse(fullStartTime[0]);
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.StackTrace);
                                Console.ReadLine();
                                break;
                            }
                            startDate = new DateTime(year, month, day, startHour, startMinute, 0);

                            Console.WriteLine("Enter the end-time of the event (hh:mm format)");
                            string[] fullEndTime = Console.ReadLine().Split(':');
                            int endHour, endMinute;
                            try
                            {
                                endHour = int.Parse(fullEndTime[1]);
                                endMinute = int.Parse(fullEndTime[0]);
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.StackTrace);
                                Console.ReadLine();
                                break;
                            }
                            endDate = new DateTime(year, month, day, endHour, endMinute, 0);
                        }
                        else
                        {
                            startDate = null;
                            endDate = null;
                        }

                        _eventRepository.UpdateEvent(selectedInt, info, startDate, endDate);

                        break;
                    }
                case "10":
                    {
                        // add boat
                        Console.WriteLine("Enter name:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Enter model:");
                        string model = Console.ReadLine();
                        Console.WriteLine("Enter boat type:");
                        foreach (BoatType theBoatType in Enum.GetValues(typeof(BoatType)))
                        {
                            Console.Write((int)theBoatType + " ");
                            Console.WriteLine(theBoatType);
                        }
                        BoatType boatType = (BoatType)Convert.ToInt32(Console.ReadLine());
                        AddBoatController addBoatController = new(name, model, boatType, _boatRepository);
                        addBoatController.AddBoat();

                        Console.WriteLine($"Boat {name} has been added");
                        Console.ReadKey();
                        break;
                    }
                case "11":
                    {
                        // update boat
                        Console.WriteLine("Enter ID of boat to update:");
                        foreach (IBoat boat in _boatRepository.GetAll())
                        {
                            Console.Write(boat.Name + " ");
                            Console.WriteLine("ID: " + boat.ID);
                        }
                        int ID = Convert.ToInt32(Console.ReadLine());
                        if (!_boatRepository._boats.ContainsKey(ID))
                        {
                            Console.WriteLine("The given boat ID does not correspond to an existing boat");
                            Console.ReadLine();
                            break;
                        }
                        Console.WriteLine("Enter new boat type:");
                        foreach (BoatType theBoatType in Enum.GetValues(typeof(BoatType)))
                        {
                            Console.Write((int)theBoatType + " ");
                            Console.WriteLine(theBoatType);
                        }
                        BoatType updatedBoatType = (BoatType)Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter new name:");
                        string? updatedName = Console.ReadLine();
                        Console.WriteLine("Enter new model:");
                        string? updatedModel = Console.ReadLine();
                        _boatRepository.UpdateBoat(ID, updatedBoatType, updatedName, updatedModel);
                        break;
                    }
                case "12":
                    {
                        // remove boat
                        Console.WriteLine("Enter ID of boat to remove:");
                        foreach (IBoat boat in _boatRepository.GetAll())
                        {
                            Console.Write(boat.Name + " ");
                            Console.WriteLine("ID: " + boat.ID);
                        }
                        int removalID = Convert.ToInt32(Console.ReadLine());
                        _boatRepository.RemoveBoat(removalID);
                        Console.WriteLine("Boat removed");
                        Console.ReadKey();
                        break;
                    }
                case "13":
                    {
                        // see all boats
                        _boatRepository.PrintAll();
                        Console.ReadKey();
                        break;
                    }
                case "14":
                    {
                        // add blogpost
                        DateTime creationDate = DateTime.Today;

                        Console.WriteLine("Enter post creator by name");
                        _memberRepository.PrintAll();
                        IMember creator;
                        try
                        {
                            creator = _memberRepository.GetMemberByName(Console.ReadLine());
                        }
                        catch (ArgumentException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Enter post info");
                        string info = Console.ReadLine();
                        while (info == "")
                        {
                            Console.WriteLine("Enter post info");
                            info = Console.ReadLine();
                        }

                        _blogPostRepository.AddPost(new BlogPost(creationDate, creator, info));

                        break;
                    }
                case "15":
                    {
                        // edit blogpost
                        Console.WriteLine("Select blog post by ID");
                        try
                        {
                            _blogPostRepository.PrintAll();
                        }
                        catch (NullReferenceException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                            break;
                        }
                        int id;
                        while (!int.TryParse(Console.ReadLine(), out id))
                        {
                            Console.WriteLine("Please enter a valid ID");
                        }
                        try
                        {
                            _blogPostRepository.GetByID(id);
                        }
                        catch (ArgumentException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Enter edited info:");
                        Console.WriteLine(_blogPostRepository.GetByID(id).Info);

                        string info = Console.ReadLine();

                        _blogPostRepository.UpdatePost(id, info);

                        break;
                    }
                case "16":
                    {
                        // remove blogpost
                        Console.WriteLine("Select blog post by ID");
                        try
                        {
                            _blogPostRepository.PrintAll();
                        }
                        catch (NullReferenceException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                            break;
                        }
                        int id;
                        while (!int.TryParse(Console.ReadLine(), out id))
                        {
                            Console.WriteLine("Please enter a valid ID");
                        }
                        try
                        {
                            _blogPostRepository.RemovePost(id);
                        }
                        catch (ArgumentException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                        }

                        break;
                    }
                case "17":
                    {
                        // Book boat
                        // View list of members
                        _memberRepository.PrintAll();
                        Console.WriteLine();
                        Console.WriteLine("Enter name of member that will book:");
                        string bookingMember = Console.ReadLine();
                        // View list of all boats
                        Console.WriteLine("Enter name of boat to book:");
                        foreach (IBoat boat in _boatRepository.GetAll())
                        {
                            Console.Write(boat.Name + "; ");
                            Console.WriteLine("Is booked:" + boat.IsBooked);
                        }
                        string bookedBoat = Console.ReadLine();
                        // Enter start date
                        Console.WriteLine("Enter start date in dd-mm-yyyy format:");
                        string[] fullDate = Console.ReadLine().Split('-');
                        int startYear, startMonth, startDay;
                        try
                        {
                            startYear = int.Parse(fullDate[2]);
                            startMonth = int.Parse(fullDate[1]);
                            startDay = int.Parse(fullDate[0]);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }
                        // Enter end date
                        Console.WriteLine("Enter end date in dd-mm-yyyy format:");
                        string[] fullEndDate = Console.ReadLine().Split('-');
                        int endYear, endMonth, endDay;
                        try
                        {
                            endYear = int.Parse(fullEndDate[2]);
                            endMonth = int.Parse(fullEndDate[1]);
                            endDay = int.Parse(fullEndDate[0]);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }
                        Console.WriteLine();
                        // Create the booking
                        _memberRepository.GetMemberByName(bookingMember).BookBoat(_boatRepository.GetBoatByName(bookedBoat), startDay, startMonth, startYear, endDay, endMonth, endYear);
                        Console.WriteLine("Booking arranged");
                        // Ask if willing to enter destination
                        Console.WriteLine("Would you like to enter destination? y for yes, any other key for no");
                        string destinationChoice = Console.ReadLine().ToLower();
                        // Enter destination (if willing)
                        if (destinationChoice == "y")
                        {
                            Console.WriteLine("Enter destination:");
                            string destination = Console.ReadLine();
                            _memberRepository.GetMemberByName(bookingMember).TheBooking.SetDestination(destination);
                            break;
                        }
                        else { break; }
                    }
                case "18":
                    {
                        // View active bookings
                        // Show all boats that have IsBooked = true
                        foreach (IMember member in _memberRepository.GetAll())
                        {
                            if (member.TheBooking != null)
                            {
                                Console.WriteLine($"Boat name: {member.TheBooking.TheBoat.Name}; Is booked: {member.TheBooking.TheBoat.IsBooked}; Destination: {member.TheBooking.Destination}; Booked by: {member.Name}");
                                Console.ReadKey();
                            }
                        }
                        break;
                    }
                case "19":
                    {
                        // End booking
                        // Show all members that have an active booking
                        foreach (IMember member in _memberRepository.GetAll())
                        {
                            if (member.TheBooking != null)
                            {
                                Console.WriteLine($"Name: {member.Name}; Boat: {member.TheBooking.TheBoat}");
                            }
                        }
                        // Enter name to select member
                        Console.WriteLine("Enter name of member to end the booking for:");
                        string bookMember = Console.ReadLine();
                        // End the booking
                        if (_memberRepository.GetMemberByName(bookMember).TheBooking == null)
                        {
                            Console.WriteLine("Member named has no booking!");
                        }
                        else
                        {
                            _memberRepository.GetMemberByName(bookMember).EndBooking();
                        }
                        Console.ReadKey();
                        break;
                    }
                case "20":
                    {
                        // View member statistics
                        // Show the amount of bookings a member has made next to their name
                        foreach (IMember member in _memberRepository.GetAll())
                        {
                            Console.WriteLine($"Name: {member.Name}; Booking count: {member.BookingCount}");
                        }
                        Console.ReadKey();
                        break;
                    }
                case "21":
                    {
                        // View boat statistics
                        // Show the amount of bookings a boat had next to its name
                        foreach (IBoat boat in _boatRepository.GetAll())
                        {
                            Console.WriteLine($"Name: {boat.Name}; Booking count: {boat.BookingCount}");
                        }
                        Console.ReadKey();
                        break;
                    }
                case "22":
                    {
                        // Register for event
                        Console.WriteLine("Select registering member by name");
                        _memberRepository.PrintAll();
                        IMember register;
                        try
                        {
                            register = _memberRepository.GetMemberByName(Console.ReadLine());
                        }
                        catch (ArgumentException e)
                        {
                            Console.WriteLine(e.Message);
                            Console.ReadLine();
                            break;
                        }

                        _eventRepository.PrintAll();
                        if (_eventRepository.Count == 0)
                        {
                            Console.WriteLine("nothing here :(");
                            Console.ReadLine();
                            break;
                        }
                        Console.WriteLine("Select event by ID");
                        string selectedString = Console.ReadLine();
                        while (selectedString == null)
                        {
                            Console.WriteLine("Enter an ID");
                            selectedString = Console.ReadLine();
                        }
                        int selectedInt;
                        try
                        {
                            selectedInt = int.Parse(selectedString);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Will you be at the event? y/n");
                        string registeredString = Console.ReadLine();
                        bool registered = (registeredString[0] == 'y') ? true : false;

                        int noOfPeople;
                        if (registered)
                        {
                            Console.WriteLine("How many people are you bringing? (excluding yourself)");
                            while (!int.TryParse(Console.ReadLine(), out noOfPeople))
                            {
                                Console.WriteLine("Please enter a number");
                            }
                            noOfPeople++;
                        }
                        else noOfPeople = 0;

                        Console.WriteLine("Leave a comment or leave blank, then press 'Enter' to continue");
                        string commentChoice = Console.ReadLine();
                        string? comment = (commentChoice.Length != 0) ? commentChoice : null;

                        _eventRepository.RegisterForEvent(selectedInt, registered, noOfPeople, register, comment);

                        break;
                    }
                case "23":
                    {
                        // View all registered for event
                        _eventRepository.PrintAll();
                        if (_eventRepository.Count == 0)
                        {
                            Console.WriteLine("nothing here :(");
                            Console.ReadLine();
                            break;
                        }
                        Console.WriteLine("Select event by ID");
                        string selectedString = Console.ReadLine();
                        while (selectedString == null)
                        {
                            Console.WriteLine("Enter an ID");
                            selectedString = Console.ReadLine();
                        }
                        int selectedInt;
                        try
                        {
                            selectedInt = int.Parse(selectedString);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.StackTrace);
                            Console.ReadLine();
                            break;
                        }

                        _eventRepository.ViewAllRegistered(selectedInt);
                        Console.ReadLine();

                        break;
                    }
                case "99":
                    {
                        Console.Clear();
                        LoadMenuOptions();
                        break;
                    }
                case "999":
                    {
                        MockData.AddToRepository(_memberRepository);
                        MockData.AddToRepository(_eventRepository);
                        MockData.AddToRepository(_boatRepository);
                        break;
                    }
                default:
                    Console.WriteLine("Angiv et tal fra 1..4 eller q for afslut");
                    break;
            }
        }