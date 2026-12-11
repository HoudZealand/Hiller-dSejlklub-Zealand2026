using SailingLibrary.Interfaces;
using SailingLibrary.Data;
using SailingLibrary.Services;

IMemberRepository _memberRepository = new MemberRepository();

MockData.AddToRepository(_memberRepository);

Console.WriteLine("--- PRINT ALL ---");
_memberRepository.PrintAll();

Console.WriteLine("--- PRINT SORTED ---");
_memberRepository.PrintSorted();