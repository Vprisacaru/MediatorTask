using System;
using System.Collections.Generic;
using System.Text;

namespace MediatorTask
{
    public class HandlerNotRegisteredException:Exception
    {
        public HandlerNotRegisteredException() { }

        public HandlerNotRegisteredException(string message) : base(message) { }

        public HandlerNotRegisteredException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
