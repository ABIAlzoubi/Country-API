using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryTask.Application.Validation
{
    public class NotEmptyService
    {

        public Boolean IsEmpty(string value) {

            if (string.IsNullOrWhiteSpace(value)){ 
                return true;
            }

            return false;
        }
    }
}
