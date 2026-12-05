using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Common.Results
{
    public class TransactionResult
    {
        public bool IsSucceeded { get; set; }
        public List<ActionResult>? Errors { get; set; }
    }

    public class TransactionResult<T> : TransactionResult
    {
        public T? Data { get; set; }
    }
}
