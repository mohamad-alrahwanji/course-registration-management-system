using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Common.Exceptions
{
    public class DataProviderException:BaseException
    {
        public DataProviderException(string message , Exception? exception = null) :base(message,exception)
        {
            
        }
    }
}
