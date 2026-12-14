using SailingLibrary.Interfaces;
using SailingLibrary.Data;
using SailingLibrary.Services;

IMemberRepository _memberRepository = new MemberRepository();
IEventRepository _eventRepository = new EventRepository();

MockData.AddToRepository(_memberRepository);
MockData.AddToRepository(_eventRepository);

Console.WriteLine("--- PRINT ALL ---");
_memberRepository.PrintAll();

Console.WriteLine("--- PRINT SORTED ---");
_memberRepository.PrintSorted();

Console.WriteLine("--- REGISTER FOR EVENT ---");
int id = 0;
bool registered = true;
int noOfPeople = 2;
IMember member = _memberRepository.GetMemberByName("Lars Olivarius");
string comment = "yeah";

_eventRepository.RegisterForEvent(id, registered, noOfPeople, member, comment);