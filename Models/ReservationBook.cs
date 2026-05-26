using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Exeptions;

namespace WpfApp1.Models
{
    class ReservationBook
    {
        private readonly List<Reservation> _reservations;

        public ReservationBook()
        {
            _reservations = new List<Reservation>();
        }

        public IEnumerable<Reservation> GetReservationForUser(string userName) => _reservations.Where(r => r.UserName == userName);
        public void AddReservation(Reservation reservation)
        {
            foreach (var existingsReservation in _reservations)
            {
                if (existingsReservation.Conflict(reservation))
                {
                    throw new ReservationConflictExeption(existingsReservation, reservation);
                }
            }

            _reservations.Add(reservation);
        }
    }
}
