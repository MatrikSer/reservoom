using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Models
{
    class Hotel
    {
        private readonly ReservationBook _reservationBook;

        public string Name { get; set; }
        public Hotel(string name)
        {
            _reservationBook = new ReservationBook();
            Name = name;
        }
        public IEnumerable<Reservation> GetReservationForUser(string userName) => _reservationBook.GetReservationForUser(userName);

        public void MakeReservation(Reservation reservation) => _reservationBook.AddReservation(reservation);
    }
}
