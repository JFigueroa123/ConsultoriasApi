using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consultorias.Core.Exceptions
{
    public class AppException : Exception
    {
        private int _status;
        public AppException()
        {

        }
        // Default badrequest
        public AppException(string message) : base(message)
        {
            _status = 400;
        }

        // custom errors
        public AppException(string message, int status) : base(message)
        {
            _status = status;
        }

        public int status
        {
            get { return _status; }
        }
    }
}
