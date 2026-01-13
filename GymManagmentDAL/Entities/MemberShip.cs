using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entities
{
	public class MemberShip : BaseEntity
	{
		//start date => created at
		public DateTime EndDate { get; set; }
        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
        public int MemberID { get; set; }
		public Member Member { get; set; } = null!;

		public int PlaneId { get; set; }
		public Plane Plane { get; set; } = null!;

	}
}
