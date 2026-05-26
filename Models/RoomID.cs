using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Models
{
    class RoomID
    {
        public int FloorNumber { get; }
        public int RoomNumber { get; }

        public RoomID(int floorNumber, int roomNumber)
        {
            FloorNumber = floorNumber;
            RoomNumber = roomNumber;
        }

        public override string ToString()
        {
            return $"{FloorNumber} {RoomNumber}";
        }

        public override bool Equals(object? obj)
        {
            return obj is RoomID roomID &&
                FloorNumber == roomID.FloorNumber &&
                RoomNumber == roomID.RoomNumber;
        }

        public static bool operator ==(RoomID roomID1, RoomID roomID2) => object.Equals(roomID1, roomID2);

        public static bool operator !=(RoomID roomID1, RoomID roomID2) => !object.Equals(roomID1, roomID2);

        public override int GetHashCode()
        {
            return HashCode.Combine(FloorNumber, RoomNumber);
        }
    }
}
