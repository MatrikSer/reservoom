using System.Configuration;
using System.Data;
using System.Windows;
using WpfApp1.Exeptions;
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var hotel = new Hotel("Very nice hotel!");
            try
            {
                hotel.MakeReservation(new Reservation(
                new RoomID(1, 1),
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 4),
                "Sina"));

                hotel.MakeReservation(new Reservation(
                    new RoomID(1, 2),
                    new DateTime(2026, 5, 1),
                    new DateTime(2026, 5, 4),
                    "Sina"));

                hotel.MakeReservation(new Reservation(
                    new RoomID(1, 2),
                    new DateTime(2026, 5, 1),
                    new DateTime(2026, 5, 4),
                    "Sina"));

                var reservations = hotel.GetReservationForUser("Sina");
            }
            catch (ReservationConflictExeption ex) { }

            base.OnStartup(e);
        }
    }

}
