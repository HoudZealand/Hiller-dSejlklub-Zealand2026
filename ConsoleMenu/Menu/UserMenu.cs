using ConsoleMenu.Controllers.Boats;
using ConsoleMenu.Controllers.Members;
using SailingLibrary.Data;
using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using SailingLibrary.Services;
using System.Globalization;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        #region Instance fields
        private MemberRepository _memberRepository = new();
        private EventRepository _eventRepository = new();
        private BoatRepository _boatRepository = new();
        private BlogPostRepository _blogPostRepository = new();

        private static string mainMenuChoices = "\t0. View Club Info\n\t" +
                                                "1. Add Member\n\t" +
                                                "2. Update Member\n\t" +
                                                "3. Remove Member\n\t" +
                                                "4. See All Members (non-admin)\n\t" +
                                                "5. See All Members (admin)\n\t" +
                                                "6. Add New Event\n\t" +
                                                "7. Remove Event\n\t" +
                                                "8. View All Events\n\t" +
                                                "9. Edit Event\n\t" +
                                                "10. Add boat\n\t" +
                                                "11. Update boat\n\t" + 
                                                "12. Remove boat\n\t" +
                                                "13. See all boats\n\t" +
                                                "14. See all boats of a given type\n\t" +
                                                "15. Add Blog Post\n\t" +
                                                "16. Edit Blog Post\n\t" +
                                                "17. Remove Blog Post\n\t" +
                                                "18. Book A Boat\n\t" +
                                                "19. View Active Bookings\n\t" +
                                                "20. End Booking\n\t" +
                                                "21. View Member Statistics\n\t" +
                                                "22. View Boat Statistics\n\t" +
                                                "23. Register For Event\n\t" +
                                                "24. View All Registered For Event\n\t" +
                                                "25. Report damage to boat\n\t" +
                                                "26. Report repair of a damaged boat\n\t" +
                                                "27. View boat damages\n\t" +
                                                "99. Add MockData to Repositories\n\t" +
                                                "Q. Afslut\n\n\t" +
                                                "Indtast valg:";
        #endregion
        #region methods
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
                    // hey jeg har tilføjet curly brackets til alle dele af switch statementet.
                    // basically uden dem vil alle lokale variabler der bliver lavet være delt mellem
                    // alle cases i switch statementet.
                    // f.eks. name fra case 1 kan tilgås fra alle steder, hvilket kan være irriterende.
                    case "0":
                        {
                            //print club info
                            Console.WriteLine(ClubInfo.getInstance().ToString());
                            Console.ReadLine();
                            break;
                        }
                    case "1":
                        {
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
                            string chosenMember;
                            while (true)
                            {
                                Console.WriteLine("Enter member type:");
                                foreach (MemberType thisMemberType in Enum.GetValues(typeof(MemberType)))
                                {
                                    Console.Write((int)thisMemberType + " ");
                                    Console.WriteLine(thisMemberType);
                                }
                                chosenMember = Console.ReadLine();

                                if (int.TryParse(chosenMember, out int memberIndex) && memberIndex >0 && memberIndex <= Enum.GetValues(typeof(MemberType)).Length)
                                    break;

                                Console.WriteLine($"Invalid input. Please enter digits between 1-{Enum.GetValues(typeof(MemberType)).Length} only.");
                            }
                            MemberType memberType = (MemberType)Convert.ToInt32(chosenMember);
                            AddMemberController addMemberController = new(name, phone, email, address, memberType, _memberRepository);
                            addMemberController.AddMember();
                            Console.WriteLine($"Member {name} has been added");
                            Console.ReadKey();
                            break;
                        }
                    case "2":
                        {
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
                            Console.WriteLine("Choice 3");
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
                            Console.WriteLine("Choice 4");
                            _memberRepository.PrintAll();
                            Console.ReadKey();
                            break;
                        }
                    case "5":
                        {
                            // See All Members (admin)
                            Console.WriteLine("Choice 5");
                            _memberRepository.AdminPrintAll();
                            Console.ReadKey();
                            break;
                        }
                    case "6":
                        {
                            // Add Event
                            Console.WriteLine("Choice 6");
                            Console.WriteLine("Enter event info");
                            string info = Console.ReadLine();
                            if(info == null)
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
                            catch(ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadLine();
                                break;
                            }

                            string[] fullDate = {""};
                            int year, month, day;

                            while (fullDate.Length < 3)
                            {
                                Console.WriteLine("Enter the day of the event (dd-mm-yyyy format)");
                                fullDate = Console.ReadLine().Split('-');
                            }
                            try
                            {
                                year = int.Parse(fullDate[2]);
                                month = int.Parse(fullDate[1]);
                                day = int.Parse(fullDate[0]);
                            }
                            catch (FormatException e)
                            {
                                Console.WriteLine("Bad format");
                                Console.ReadLine();
                                break;
                            }

                            string[] fullStartTime = { "" };
                            while (fullStartTime.Length < 2)
                            {
                                Console.WriteLine("Enter the start-time of the event (hh:mm format)");
                                fullStartTime = Console.ReadLine().Split(':');
                            }
                            int startHour, startMinute;
                            try
                            {
                                startHour = int.Parse(fullStartTime[0]);
                                startMinute = int.Parse(fullStartTime[1]);
                            }
                            catch(FormatException e)
                            {
                                Console.WriteLine("Bad format");
                                Console.ReadLine();
                                break;
                            }
                            DateTime startDate = new DateTime(year, month, day, startHour, startMinute, 0);


                            string[] fullEndTime = { "" };
                            while (fullEndTime.Length < 2)
                            {
                                Console.WriteLine("Enter the end-time of the event (hh:mm format)");
                                fullEndTime = Console.ReadLine().Split(':');
                            }
                            int endHour, endMinute;
                            try
                            {
                                endHour = int.Parse(fullEndTime[0]);
                                endMinute = int.Parse(fullEndTime[1]);
                            }
                            catch(FormatException e)
                            {
                                Console.WriteLine("Bad format");
                                Console.ReadLine();
                                break;
                            }
                            DateTime endDate = new DateTime(year, month, 
                                                            endHour < startHour ? day + 1 : day, 
                                                            endHour, endMinute, 0);

                            _eventRepository.AddEvent(new Event(info, creator, startDate, endDate));

                            break;
                        }
                    case "7":
                        {
                            // Remove Event
                            Console.WriteLine("Choice 7");
                            _eventRepository.PrintAll();
                            if (_eventRepository.Count == 0) Console.WriteLine("nothing here :(");
                            Console.WriteLine("Select event by ID");
                            string selectedString = Console.ReadLine();
                            while(selectedString == null)
                            {
                                Console.WriteLine("Enter an ID");
                                selectedString = Console.ReadLine();
                            }
                            int selectedInt;
                            try
                            {
                                selectedInt = int.Parse(selectedString);
                            }
                            catch(Exception e)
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
                            Console.WriteLine("Choice 8");
                            _eventRepository.PrintAll();
                            if(_eventRepository.Count == 0) Console.WriteLine("nothing here :(");
                            Console.ReadLine();

                            break;
                        }
                    case "9":
                        {
                            // Edit event
                            Console.WriteLine("Choice 9");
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
                            catch (FormatException e)
                            {
                                Console.WriteLine("Not a number");
                                Console.ReadLine();
                                break;
                            }

                            Console.WriteLine("Enter event info (leave empty if you don't want to edit)");
                            string? info = Console.ReadLine();

                            Console.WriteLine("Enter the day of the event (dd-mm-yyyy format) (leave empty if you don't want to edit)");
                            string? fullDateString = Console.ReadLine();
                            DateTime? startDate, endDate;
                            
                            if (fullDateString != "")
                            {
                                string[] fullDate = { "" };
                                int year, month, day;

                                while (fullDate.Length < 3)
                                {
                                    Console.WriteLine("Enter the day of the event (dd-mm-yyyy format)");
                                    fullDate = Console.ReadLine().Split('-');
                                }
                                try
                                {
                                    year = int.Parse(fullDate[2]);
                                    month = int.Parse(fullDate[1]);
                                    day = int.Parse(fullDate[0]);
                                }
                                catch (FormatException e)
                                {
                                    Console.WriteLine("Bad format");
                                    Console.ReadLine();
                                    break;
                                }
                                string[] fullStartTime = { "" };
                                while (fullStartTime.Length < 3)
                                {
                                    Console.WriteLine("Enter the start-time of the event (hh:mm format)");
                                    fullStartTime = Console.ReadLine().Split(':');
                                }
                                int startHour, startMinute;
                                try
                                {
                                    startHour = int.Parse(fullStartTime[1]);
                                    startMinute = int.Parse(fullStartTime[0]);
                                }
                                catch (FormatException e)
                                {
                                    Console.WriteLine("Bad format");
                                    Console.ReadLine();
                                    break;
                                }
                                startDate = new DateTime(year, month, day, startHour, startMinute, 0);


                                string[] fullEndTime = { "" };
                                while (fullEndTime.Length < 3)
                                {
                                    Console.WriteLine("Enter the end-time of the event (hh:mm format)");
                                    fullEndTime = Console.ReadLine().Split(':');
                                }
                                int endHour, endMinute;
                                try
                                {
                                    endHour = int.Parse(fullEndTime[1]);
                                    endMinute = int.Parse(fullEndTime[0]);
                                }
                                catch (FormatException e)
                                {
                                    Console.WriteLine("Bad format");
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
                            Console.WriteLine("Choice 10");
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
                            if(boatType == BoatType.MOTOR)
                            {
                                Console.WriteLine("Enter horsepower:");
                                int horsepower = int.Parse(Console.ReadLine());
                                Console.WriteLine("Enter fuel capacity:");
                                double fuelCapacity = double.Parse(Console.ReadLine());
                                Console.WriteLine("Enter fuel type:");
                                foreach (FuelType theFuelType in Enum.GetValues(typeof(FuelType)))
                                {
                                    Console.Write((int)theFuelType + " ");
                                    Console.WriteLine(theFuelType);
                                }
                                FuelType fuelType = (FuelType)Convert.ToInt32(Console.ReadLine());
                                AddMotorboatController addMotorboatController = new(name, model, boatType, horsepower, fuelCapacity, fuelType, _boatRepository);
                                addMotorboatController.AddBoat();

                                Console.WriteLine($"Motorboat {name} has been added");
                                Console.ReadKey();
                                break;
                            }
                            AddBoatController addBoatController = new(name, model, boatType, _boatRepository);
                            addBoatController.AddBoat();
                            
                            Console.WriteLine($"Boat {name} has been added");
                            Console.ReadKey();
                            break;
                        }
                    case "11":
                        {
                            // update boat
                            Console.WriteLine("Choice 11");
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
                            Console.WriteLine("Choice 12");
                            if (_boatRepository.Count == 0)
                            {
                                Console.WriteLine("no boats are added");
                                Console.ReadLine();
                                break;
                            }
                            Console.WriteLine("Enter ID of boat to remove:");
                            foreach (IBoat boat in _boatRepository.GetAll())
                            {
                                Console.Write(boat.Name + " ");
                                Console.WriteLine("ID: " + boat.ID);
                            }
                            string stringRemovalID = Console.ReadLine();
                            while (stringRemovalID == null)
                            {
                                Console.WriteLine("Enter an ID");
                                stringRemovalID = Console.ReadLine();
                            }
                            int removalID;
                            try
                            {
                                removalID = int.Parse(stringRemovalID);
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadLine();
                                break;
                            }
                            try
                            {
                                _boatRepository.RemoveBoat(removalID);
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadLine();
                                break;
                            }
                            Console.WriteLine("boat removed");
                            Console.ReadLine();
                            break;
                            
                        }
                    case "13":
                        {
                            // see all boats
                            Console.WriteLine("Choice 13");
                            _boatRepository.PrintAll();
                            Console.ReadKey();
                            break;
                        }
                    case "14":
                        {
                            // see all boats of given type
                            Console.WriteLine("Choice 14");
                            Console.WriteLine("Enter type of boat to view");
                            Console.WriteLine("Enter boat type:");
                            foreach (BoatType theBoatType in Enum.GetValues(typeof(BoatType)))
                            {
                                Console.Write((int)theBoatType + " ");
                                Console.WriteLine(theBoatType);
                            }
                            BoatType boatType;
                            while (!Enum.TryParse(Console.ReadLine(), out boatType) || !Enum.IsDefined(typeof(BoatType), boatType))
                            {
                                Console.WriteLine("Invalid boat type, try again");
                            }
                            List<IBoat> BoatsByType = new();
                            BoatsByType = _boatRepository.GetBoatsByType(boatType);
                            if (BoatsByType.Count == 0)
                            {
                                Console.WriteLine("No boats of given type");
                            }
                            else
                            {
                                foreach (Boat boat in BoatsByType)
                                {
                                    Console.WriteLine(boat.ToString());
                                }
                            }
                            Console.ReadKey();
                            break;
                        }
                    case "15":
                        {
                            // add blogpost
                            Console.WriteLine("Choice 15");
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
                            while(info == "")
                            {
                                Console.WriteLine("Enter post info");
                                info = Console.ReadLine();
                            }

                            _blogPostRepository.AddPost(new BlogPost(creationDate, creator, info));

                            break;
                        }
                    case "16":
                        {
                            // edit blogpost
                            Console.WriteLine("Choice 16");
                            Console.WriteLine("Select blog post by ID");
                            try {
                                _blogPostRepository.PrintAll();
                            }
                            catch (NullReferenceException e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadLine();
                                break;
                            }
                            int id;
                            while(!int.TryParse(Console.ReadLine(), out id))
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
                    case "17":
                        {
                            // remove blogpost
                            Console.WriteLine("Choice 17");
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
                    case "18":
                        {
                            // Book boat
                            // View list of members
                            Console.WriteLine("Choice 18");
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
                    case "19":
                        {
                            // View active bookings
                            Console.WriteLine("Choice 19");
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
                    case "20":
                        {
                            // End booking
                            Console.WriteLine("Choice 20");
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
                    case "21":
                        {
                            // View member statistics
                            Console.WriteLine("Choice 21");
                            // Show the amount of bookings a member has made next to their name
                            foreach (IMember member in _memberRepository.GetAll())
                            {
                                Console.WriteLine($"Name: {member.Name}; Booking count: {member.BookingCount}");
                            }
                            Console.ReadKey();
                            break;
                        }
                    case "22":
                        {
                            // View boat statistics
                            Console.WriteLine("Choice 22");
                            // Show the amount of bookings a boat had next to its name
                            foreach (IBoat boat in _boatRepository.GetAll())
                            {
                                Console.WriteLine($"Name: {boat.Name}; Booking count: {boat.BookingCount}");
                            }
                            Console.ReadKey();
                            break;
                        }
                    case "23":
                        {
                            // Register for event
                            Console.WriteLine("Choice 23");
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
                                Console.ReadKey();
                                break;
                            }

                            _eventRepository.PrintAll();
                            if (_eventRepository.Count == 0)
                            {
                                Console.WriteLine("nothing here :(");
                                Console.ReadKey();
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
                                Console.ReadKey();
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
                    case "24":
                        {
                            // View all registered for event
                            Console.WriteLine("Choice 24");
                            _eventRepository.PrintAll();
                            if (_eventRepository.Count == 0)
                            {
                                Console.WriteLine("nothing here :(");
                                Console.ReadKey();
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
                                Console.ReadKey();
                                break;
                            }

                            _eventRepository.ViewAllRegistered(selectedInt);
                            Console.ReadKey();

                            break;
                        }
                    case "25":
                        {
                            Console.WriteLine("Choice 25");
                            if (_boatRepository.Count == 0)
                            {
                                Console.WriteLine("no boats avaliable");
                                Console.ReadKey();
                                break;
                            }
                            Console.WriteLine("Enter ID of boat to add damage to:");
                            foreach (IBoat boat in _boatRepository.GetAll())
                            {
                                Console.Write(boat.Name + " ");
                                Console.WriteLine("ID: " + boat.ID);
                            }
                            int boatID = Convert.ToInt32(Console.ReadLine());
                            
                            Console.WriteLine("Enter responsible member by name");
                            _memberRepository.PrintAll();
                            IMember responsible;
                            try
                            {
                                responsible = _memberRepository.GetMemberByName(Console.ReadLine());
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadKey();
                                break;
                            }

                            Console.WriteLine("Describe the incident");
                            string description = Console.ReadLine();
                            _boatRepository._boats[boatID].AddDamage(new Damage(DateTime.Today, responsible, description));
                            Console.WriteLine("Damage succsesfully added");
                            Console.ReadKey();
                            break;
                        }
                    case "26":
                        {
                            Console.WriteLine("Choice 26");
                            if (_boatRepository.Count == 0)
                            {
                                Console.WriteLine("no boats avaliable");
                                Console.ReadKey();
                                break;
                            }
                            Console.WriteLine("Enter ID of boat to add repairs to:");
                            foreach (IBoat boat in _boatRepository.GetAll())
                            {
                                Console.Write(boat.Name + " ");
                                Console.Write("ID: " + boat.ID);
                                Console.WriteLine(", damages count: " + boat.Damages.Count());
                            }
                            int boatID = Convert.ToInt32(Console.ReadLine());

                            if (_boatRepository._boats[boatID].Damages.Count() == 0)
                            {
                                Console.WriteLine("Specified boat has no current damages to repair");
                                Console.ReadKey();
                                break;
                            }

                            Console.WriteLine("Which damage would you like to repair?");
                            for (int i = 0; i < _boatRepository._boats[boatID].Damages.Count(); i++)
                            {
                                Console.WriteLine($"damage {i+1}: {_boatRepository._boats[boatID].Damages[i].ToString()}");
                            }
                            int damageNumber = Convert.ToInt32(Console.ReadLine())-1;

                            Console.WriteLine("Enter repairing member by name");
                            _memberRepository.PrintAll();
                            IMember responsible;
                            try
                            {
                                responsible = _memberRepository.GetMemberByName(Console.ReadLine());
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                                Console.ReadKey();
                                break;
                            }

                            Console.WriteLine("Enter price of repair");
                            double price = Convert.ToDouble(Console.ReadLine());
                            _boatRepository._boats[boatID].AddRepair(new Repair(DateTime.Today, responsible, price, _boatRepository._boats[boatID].Damages[damageNumber]));
                            Console.WriteLine("repair succsesfully added");
                            Console.ReadKey();
                            break;
                        }
                    case "27":
                        {
                            Console.WriteLine("Choice 27");
                            if (_boatRepository.Count == 0)
                            {
                                Console.WriteLine("no boats avaliable");
                                Console.ReadKey();
                                break;
                            }
                            Console.WriteLine("Enter ID of boat to view damages and repairs of:");
                            foreach (IBoat boat in _boatRepository.GetAll())
                            {
                                Console.Write(boat.Name + " ");
                                Console.Write("ID: " + boat.ID);
                                Console.WriteLine(", damages and repairs count: " + (boat.Damages.Count() + boat.Repairs.Count()));
                            }
                            int boatID = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine($"current damages of {_boatRepository._boats[boatID].Name}");
                            _boatRepository._boats[boatID].PrintDamages();
                            Console.WriteLine($"current repairs of {_boatRepository._boats[boatID].Name}");
                            _boatRepository._boats[boatID].PrintRepairs();
                            Console.ReadKey();
                            break;
                        }
                    case "28":
                        {
                            // print all members sorted alphabetically

                            _memberRepository.PrintSorted();
                            Console.ReadKey();

                            break;
                        }
                    case "99":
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
                theChoice = ReadChoice(mainMenuChoices);
            }
        }
        #endregion
    }

}
