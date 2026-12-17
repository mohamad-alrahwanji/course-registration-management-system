using CourseRegistration.Entities;
using Framework.Common.Pagination;

namespace CourseRegistration.Web.Models
{
    public class StudentListViewModel
    {
        public PagedRequest Request { get; set; } = new PagedRequest();
        public PagedResult<Student> Result { get; set; } = new PagedResult<Student>();
    }
}
