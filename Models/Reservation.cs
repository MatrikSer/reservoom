using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Models
{
    class Reservation
    {
        public RoomID RoomId { get; }
        public DateTime StartTime { get; }
        public DateTime EndTime { get; }
        public TimeSpan Length => EndTime.Subtract(StartTime);

        public string UserName { get; }

        public Reservation(RoomID roomId, DateTime startTime, DateTime endTime, string userName)
        {
            RoomId = roomId;
            StartTime = startTime;
            EndTime = endTime;
            UserName = userName;
        }

        internal bool Conflict(Reservation reservation)
        {
            if (reservation.RoomId != RoomId) 
                return false;
            return reservation.StartTime < EndTime && reservation.EndTime > StartTime;
        }
    }
}
