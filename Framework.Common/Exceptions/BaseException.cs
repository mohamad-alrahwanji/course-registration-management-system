using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Common.Exceptions
{
    public  class BaseException : Exception
    {

        /// <summary>
        /// Initializes a new instance of the BaseException class.
        /// </summary>
        public BaseException()
        {
        }

        /// <summary>
        ///  Initializes a new instance of the BaseException class.
        /// </summary>
        /// <param name="message">Message of the exception.</param>
        public BaseException(string message)
            : base(message)
        {
            
        }

        /// <summary>
        ///  Initializes a new instance of the BaseException class.
        /// </summary>
        /// <param name="message">Message of the exception.</param>
        /// <param name="exception">Inneer exception value.</param>
        public BaseException(string message, Exception? exception)
            : base(message, exception)
        {
            
        }
    }
}
