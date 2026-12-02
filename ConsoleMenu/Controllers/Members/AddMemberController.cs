using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.Members
{
    public class AddMemberController
    {
        IMemberRepository _memberRepository;
        public IMember Member { get; set; }

        public AddMemberController(string name, string phone, string email, string address, MemberType memberType, IMemberRepository memberRepository)
        {
            Member = new Member(name, phone, email, address, memberType);
            _memberRepository = memberRepository;
        }

        public void AddMember()
        {
            _memberRepository.AddMember(Member);
        }

    }
}
