using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{

    public class IdExistDalExeption : Exception
    {
        public IdExistDalExeption(string? message):base(message) { }
        public IdExistDalExeption(string? message, Exception? innerException):base(message, innerException) { }
    }

    public class IdNotExistDalExeption : Exception
    {
        public IdNotExistDalExeption(string? message):base(message) { }
        public IdNotExistDalExeption(string? message, Exception? innerException):base(message, innerException) { }

    }

}
