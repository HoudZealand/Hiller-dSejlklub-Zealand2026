using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IMemberRepository
    {
        int Count { get; }
        void AddMember(IMember member);
        void DeleteMember(IMember member);

    }
}
