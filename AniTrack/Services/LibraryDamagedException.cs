using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    internal class LibraryDamagedException : Exception
    {
        public LibraryDamagedException(string message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
