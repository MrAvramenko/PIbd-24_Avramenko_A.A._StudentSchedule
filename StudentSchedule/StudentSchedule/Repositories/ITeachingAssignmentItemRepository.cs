using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentSchedule.Entities;

namespace StudentSchedule.Repositories;

public interface ITeachingAssignmentItemRepository
{
	IEnumerable<TeachingAssignmentItem>ReadTeachingAssignmentItems(int? teachingAssignmentId = null);

	void CreateTeachingAssignmentItem(int teachingAssignmentId, TeachingAssignmentItem teachingAssignmentItem);
}
