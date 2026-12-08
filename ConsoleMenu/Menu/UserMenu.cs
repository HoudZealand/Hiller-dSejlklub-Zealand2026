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

        // ok so the format is as follows:
        // the key is a tuple of strings. a tuple is literally just two objects in one object.
        // the value is a membertype.
        // the first string is the name of the method. so the method "Void AddMember()" becomes "AddMember".
        // it's very important that it's completely in-line with the method, because the method is called using this string.
        // the second string is what shows up on the menu, so that's the one that needs to look pretty.

        // an element:
        // { new Tuple<string,string>("MethodName", "Menu Option"), MemberType.Type }
        Dictionary<Tuple<string, string>, MemberType> _menuOptions = new Dictionary<Tuple<string, string>, MemberType>()
        {
            { new Tuple<string,string>("AddMember", "Add Member"), MemberType.Admin },
            { new Tuple<string,string>("UpdateMember", "Update Member"), MemberType.Admin },
            { new Tuple<string,string>("RemoveMember", "Remove Member"), MemberType.Admin },
            { new Tuple<string,string>("ViewAllMembers", "View All Members"), MemberType.Member },
            { new Tuple<string,string>("AdminViewAllMembers", "View All Members (Admin)"), MemberType.Admin },
            { new Tuple<string,string>("AddEvent", "Create New Event"), MemberType.Admin },
            { new Tuple<string,string>("RemoveEvent", "Remove Event"), MemberType.Admin },
            { new Tuple<string,string>("ViewAllEvents", "View All Events"), MemberType.Member },
            { new Tuple<string,string>("EditEvent", "Edit Event"), MemberType.Admin },
            { new Tuple<string,string>("AddBoat", "Add boat"), MemberType.Admin },
            { new Tuple<string,string>("UpdateBoat", "Update boat"), MemberType.Admin },
            { new Tuple<string,string>("RemoveBoat", "Remove boat"), MemberType.Admin },
            { new Tuple<string,string>("ViewAllBoats", "See all boats"), MemberType.Member },
            { new Tuple<string,string>("AddBlogPost", "Add Blog Post"), MemberType.Admin },
            { new Tuple<string,string>("EditBlogPost", "Edit Blog Post"), MemberType.Admin },
            { new Tuple<string,string>("RemoveBlogPost", "Remove Blog Post"), MemberType.Admin },
            { new Tuple<string,string>("BookBoat", "Book A Boat"), MemberType.Member },
            { new Tuple<string,string>("ViewActiveBookings", "View Active Bookings"), MemberType.Member },
            { new Tuple<string,string>("EndBooking", "End Booking"), MemberType.Member },
            { new Tuple<string,string>("ViewMemberStats", "View Member Statistics"), MemberType.Admin },
            { new Tuple<string,string>("ViewBoatStats", "View Boat Statistics"), MemberType.Admin },
            { new Tuple<string,string>("RegisterForEvent", "Register For Event"), MemberType.Member },
            { new Tuple<string,string>("ViewRegistered", "View All Registered For Event"), MemberType.Member }
            
        };
        Dictionary<int, string> _activeMenu;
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

            _activeMenu = new Dictionary<int, string>();
            int choiceNo = 1;
            foreach (Tuple<string, string> s in _menuOptions.Keys)
            {
                if (_accessors[memberType].Contains(_menuOptions[s]))
                {
                    _activeMenu.Add(choiceNo, s.Item1);
                    _choices += $"\t{choiceNo}. {s.Item2}\n";
                    choiceNo++;
                }
            }
            _choices += "\t99. Switch User Type\n";
            _activeMenu.Add(999, "AddMockData");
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
                    if(selectionInt == 99)
                    {
                        Console.Clear();
                        LoadMenuOptions();
                        continue;
                    }
                    try
                    {
                        Type thisType = this.GetType();
                        MethodInfo method = thisType.GetMethod(_activeMenu[selectionInt]);
                        method.Invoke(this, null);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.StackTrace);
                    }
                }
            }
        }

        public void ViewAllEvents()
        {
            _eventRepository.PrintAll();
            if (_eventRepository.Count == 0) Console.WriteLine("nothing here :(");
            Console.ReadLine();
        }
        public void EditEvent()
        {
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
                return;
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
                    return;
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
                    return;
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
                    return;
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
                    return;
                }
                endDate = new DateTime(year, month, day, endHour, endMinute, 0);
            }
            else
            {
                startDate = null;
                endDate = null;
            }

            _eventRepository.UpdateEvent(selectedInt, info, startDate, endDate);
        }
        public void AddBoat()
        {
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
        }
        public void UpdateBoat()
        {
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
                return;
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
        }
        public void RemoveBoat()
        {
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
        }
        public void ViewAllBoats()
        {
            _boatRepository.PrintAll();
            Console.ReadKey();
        }
        public void AddBlogPost()
        {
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
                return;
            }

            Console.WriteLine("Enter post info");
            string info = Console.ReadLine();
            while (info == "")
            {
                Console.WriteLine("Enter post info");
                info = Console.ReadLine();
            }

            _blogPostRepository.AddPost(new BlogPost(creationDate, creator, info));
        }
        public void EditBlogPost()
        {
            Console.WriteLine("Select blog post by ID");
            try
            {
                _blogPostRepository.PrintAll();
            }
            catch (NullReferenceException e)
            {
                Console.WriteLine(e.Message);
                Console.ReadLine();
                return;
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
                return;
            }

            Console.WriteLine("Enter edited info:");
            Console.WriteLine(_blogPostRepository.GetByID(id).Info);

            string info = Console.ReadLine();

            _blogPostRepository.UpdatePost(id, info);
        }
        public void RemoveBlogPost()
        {
            Console.WriteLine("Select blog post by ID");
            try
            {
                _blogPostRepository.PrintAll();
            }
            catch (NullReferenceException e)
            {
                Console.WriteLine(e.Message);
                Console.ReadLine();
                return;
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
        }
        public void BookBoat()
        {
            // View list of members
            Console.WriteLine("Choice 17");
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
                return;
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
                return;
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
                return;
            }
            else { return; }
        }
        public void ViewActiveBookings()
        {
            // Show all boats that have IsBooked = true
            foreach (IMember member in _memberRepository.GetAll())
            {
                if (member.TheBooking != null)
                {
                    Console.WriteLine($"Boat name: {member.TheBooking.TheBoat.Name}; Is booked: {member.TheBooking.TheBoat.IsBooked}; Destination: {member.TheBooking.Destination}; Booked by: {member.Name}");
                    Console.ReadKey();
                }
            }
        }
        public void EndBooking()
        {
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
        }
        public void ViewMemberStats()
        {
            // Show the amount of bookings a member has made next to their name
            foreach (IMember member in _memberRepository.GetAll())
            {
                Console.WriteLine($"Name: {member.Name}; Booking count: {member.BookingCount}");
            }
            Console.ReadKey();
        }
        public void ViewBoatStats()
        {
            // Show the amount of bookings a boat had next to its name
            foreach (IBoat boat in _boatRepository.GetAll())
            {
                Console.WriteLine($"Name: {boat.Name}; Booking count: {boat.BookingCount}");
            }
            Console.ReadKey();
        }
        public void RegisterForEvent()
        {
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
                return;
            }

            _eventRepository.PrintAll();
            if (_eventRepository.Count == 0)
            {
                Console.WriteLine("nothing here :(");
                Console.ReadLine();
                return;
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
                return;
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
        }
        public void ViewRegistered()
        {
            _eventRepository.PrintAll();
            if (_eventRepository.Count == 0)
            {
                Console.WriteLine("nothing here :(");
                Console.ReadLine();
                return;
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
                return;
            }

            _eventRepository.ViewAllRegistered(selectedInt);
            Console.ReadLine();
        }
        public void RemoveEvent()
        {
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
                return;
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
        }
        public void AddEvent()
        {
            Console.WriteLine("Enter event info");
            string info = Console.ReadLine();
            if (info == null)
            {
                Console.WriteLine("Event info cannot be empty");
                Console.ReadLine();
                return;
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
                return;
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
                return;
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
                return;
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
                return;
            }
            DateTime endDate = new DateTime(year, month, day, endHour, endMinute, 0);

            _eventRepository.AddEvent(new Event(info, creator, startDate, endDate));
            return;
        }
        public void AdminViewAllMembers()
        {
            _memberRepository.AdminPrintAll();
            Console.ReadKey();
        }
        public void ViewAllMembers()
        {
            _memberRepository.PrintAll();
            Console.ReadKey();
        }
        public void RemoveMember()
        {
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
        }
        public void UpdateMember()
        {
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
        }
        public void AddMember()
        {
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
        }
        public void AddMockData()
        {
            MockData.AddToRepository(_memberRepository);
            MockData.AddToRepository(_eventRepository);
            MockData.AddToRepository(_boatRepository);
        }
    }

}
