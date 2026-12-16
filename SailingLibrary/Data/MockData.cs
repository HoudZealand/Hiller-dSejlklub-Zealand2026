using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace SailingLibrary.Data
{
    public class MockData
    {
        #region Instance fields
        static List<IMember> _memberData;
        static List<IBoat> _boatData;
        static List<IEvent> _eventData;
        static List<IDamage> _damageData;
        #endregion
        #region methods
        private static void CreateData()
        {
            _memberData = new List<IMember>();
            _boatData = new List<IBoat>();
            _eventData = new List<IEvent>();
            _damageData = new List<IDamage>();

            _memberData.Add(new Member(name: "Niels Henrik Meedom", phone: "31659882", email: "meedom73@gmail.com", address: "Kulsvier Huse 1, Gadevang, 3400 Hillerød", memberType: MemberType.Admin));
            _memberData.Add(new Member(name: "Michael Krejbjerg", phone: "21 64 98 32", email: "michael_kreiberg@hotmail.com", address: "Nødebovej 28, Nødebo, 3480 Fredensborg", memberType: MemberType.Admin));
            _memberData.Add(new Member(name: "Poul Henriksen", phone: "6831268", email: "pohe@zealand.dk", address: "40, 3400 Hillerød", memberType: MemberType.Member));
            _memberData.Add(new Member(name: "Mads", phone: "5385 7444", email: "mads@gmail.com", address: "34 Hillerødvej, Odense", memberType: MemberType.Coach));
            _memberData.Add(new Member(name: "Lars Olivarius", phone: "4617823", email: "lao@gmail.com", address: "Rensdyrvej 47, 4000 Roskilde", memberType: MemberType.Member));

            _boatData.Add(new Boat(name: "søren", model: "jolle #579836981", theBoatType: BoatType.LASERJOLLE));
            _boatData.Add(new Boat(name: "Alkoholmisbrug!", model: "Ford Focus 2009", theBoatType: BoatType.EUROPAJOLLE));
            _boatData.Add(new Boat(name: "GIGA", model: "meget lille", theBoatType: BoatType.WAYFARER));
            _boatData.Add(new Boat(name: "Konrad (er dens navn)", model: "blå", theBoatType: BoatType.FERA));
            _boatData.Add(new Boat(name: "Alkoholmisbrug II!", model: "Ford Focus 2011", theBoatType: BoatType.SNIPEJOLLE));

            _eventData.Add(new Event(info: "Sejle", creator: _memberData[0], 
                startDate: new DateTime(year: 2026, month: 12, day: 24, hour:15, minute:0, second:0), 
                endDate: new DateTime(year: 2026, month: 12, day: 24, hour: 16, minute: 30, second: 0)));
            _eventData.Add(new Event(info: "Vedligeholdelse af både", creator: _memberData[0],
                startDate: new DateTime(year: 2026, month: 12, day: 31, hour: 22, minute: 0, second: 0),
                endDate: new DateTime(year: 2027, month: 1, day: 1, hour: 2, minute: 0, second: 0)));
            _eventData.Add(new Event(info: "JEG VIL SEJLE PLEEAAASSEEEE", creator: _memberData[2],
                startDate: new DateTime(year: 2027, month: 2, day: 14, hour: 0, minute: 0, second: 0),
                endDate: new DateTime(year: 2027, month: 2, day: 14, hour: 0, minute: 1, second: 0)));
            _eventData.Add(new Event(info: "pizza party!", creator: _memberData[1],
                startDate: new DateTime(year: 4053, month: 6, day: 29, hour: 1, minute: 0, second: 3),
                endDate: new DateTime(year: 4053, month: 6, day: 29, hour: 1, minute: 0, second: 5)));
            _eventData.Add(new Event(info: "Programmering-B", creator: _memberData[3],
                startDate: new DateTime(year: 2027, month: 1, day: 13, hour: 13, minute: 45, second: 0),
                endDate: new DateTime(year: 2027, month: 1, day: 13, hour: 15, minute: 15, second: 0)));

            Member damageMan = new("Klodshans", "34343434", "hans@gmail.com", "adressevej 123", MemberType.Member);
            Boat damagedBoat = new("unlucky", "yacht", BoatType.WAYFARER);
            _damageData.Add(new Damage(new DateTime(2026, 12, 8, 12, 36, 49), damageMan, "ramte sten under sejlads"));
            damagedBoat.Damages.Add(_damageData[0]);
            _boatData.Add(damagedBoat);

        }

        public static void AddToRepository(IMemberRepository repo)
        {
            /*if (_memberData.Count == 0)*/ CreateData();
            foreach (IMember m in _memberData)
            {
                repo.AddMember(m);
            }
        }
        public static void AddToRepository(IBoatRepository repo)
        {
            if (_boatData.Count == 0) CreateData();
            foreach (IBoat b in _boatData)
            {
                repo.AddBoat(b);
            }
        }
        public static void AddToRepository(IEventRepository repo)
        {
            if (_eventData.Count == 0) CreateData();
            foreach (IEvent e in _eventData)
            {
                repo.AddEvent(e);
            }
        }
        #endregion
    }
}
