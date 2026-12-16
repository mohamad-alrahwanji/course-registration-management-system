using CourseRegistration.Entities;
using Framework.Common.Pagination;

namespace CourseRegistration.Web.Models
{
    public class CourseListViewModel
    {
        public PagedRequest Request { get; set; } = new PagedRequest();
        public PagedResult<Course> Result { get; set; } = new PagedResult<Course>();
    }
}
