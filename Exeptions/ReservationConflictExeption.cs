using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.Exeptions
{
    class ReservationConflictExeption : Exception
    {
        public Reservation ExistingReservation { get; }
        public Reservation Incomingreserevation { get; }

        public ReservationConflictExeption(Reservation existingReservation, Reservation incomingreserevation)
        {
            ExistingReservation = existingReservation;
            Incomingreserevation = incomingreserevation;
        }

        public ReservationConflictExeption(string? message, Reservation existingReservation, Reservation incomingreserevation) : base(message)
        {
            ExistingReservation = existingReservation;
            Incomingreserevation = incomingreserevation;
        }

        public ReservationConflictExeption(string? message, Exception? innerException, Reservation existingReservation, Reservation incomingreserevation) : base(message, innerException)
        {
            ExistingReservation = existingReservation;
            Incomingreserevation = incomingreserevation;
        }
    }
}
