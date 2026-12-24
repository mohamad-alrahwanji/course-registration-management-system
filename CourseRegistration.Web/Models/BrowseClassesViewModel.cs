using CourseRegistration.Entities;
using Framework.Common.Pagination;

namespace CourseRegistration.Web.Models
{
    public class BrowseClassesViewModel
    {
        public List<Registration> ActiveRegistrations { get; set; } = new();
        public PagedRequest Request { get; set; } = new();
        public PagedResult<Class> Result { get; set; } = new();
    }
}
