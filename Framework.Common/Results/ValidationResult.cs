using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Common.Results
{
    public class ValidationResult
    {
        public bool IsSucceeded { get; set; }
        public List<ActionResult>? Validations { get; set; }
    }
}
