using StudentSchedule.Entities;
using StudentSchedule.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace StudentSchedule.Implementations;

internal class TeachingAssignmentItemRepository : ITeachingAssignmentItemRepository
{
	public void	CreateTeachingAssignmentItem(int teachingAssignmentId, TeachingAssignmentItem teachingAssignmentItem)
	{
	}

	public IEnumerable<TeachingAssignmentItem> ReadTeachingAssignmentItems(int? teachingAssignmentId = null)
	{
		return [];
	}
}
