using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.Members
{
    public class AddMemberController
    {
        #region Instance fields
        IMemberRepository _memberRepository;
        #endregion Instance fields

        #region Properties
        public IMember Member { get; set; }
        #endregion Properties

        #region Constructor
        public AddMemberController(string name, string phone, string email, string address, MemberType memberType, IMemberRepository memberRepository)
        {
            Member = new Member(name, phone, email, address, memberType);
            _memberRepository = memberRepository;
        }
        #endregion Constructor

        #region Methods
        public void AddMember()
        {
            _memberRepository.AddMember(Member);
        }
        #endregion Methods
    }
}
