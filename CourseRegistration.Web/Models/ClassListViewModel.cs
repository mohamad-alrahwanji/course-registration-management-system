using CourseRegistration.Entities;
using Framework.Common.Pagination;

namespace CourseRegistration.Web.Models
{
    public class ClassListViewModel
    {
        public PagedRequest Request { get; set; } = new PagedRequest();
        public PagedResult<Class> Result { get; set; } = new PagedResult<Class>();
    }
}