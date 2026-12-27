using CourseRegistration.Entities;
using Framework.Common.Pagination;

namespace CourseRegistration.Web.Models
{
    public class RegistrationHistoryViewModel
    {
        public PagedRequest Request { get; set; } = new PagedRequest();
        public PagedResult<Registration> Result { get; set; } = new PagedResult<Registration>();
    }
}
