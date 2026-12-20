using CourseRegistration.Entities;
using Framework.Common.Pagination;

namespace CourseRegistration.Web.Models
{
    public class UserListViewModel
    {
        public PagedRequest Request { get; set; } = new PagedRequest();
        public PagedResult<User> Result { get; set; } = new PagedResult<User>();
    }
}
