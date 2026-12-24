using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class AnimeApiException : Exception
    {
        public AnimeApiException(string message, Exception innerException) : base(message, innerException)
        {

        }
    }
}
