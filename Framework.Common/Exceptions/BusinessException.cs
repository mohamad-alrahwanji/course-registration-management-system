using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Common.Exceptions
{
    public class BusinessException : BaseException
    {
        public BusinessException(string message, Exception? exception = null) : base(message, exception)
        {

        }
    }
}
