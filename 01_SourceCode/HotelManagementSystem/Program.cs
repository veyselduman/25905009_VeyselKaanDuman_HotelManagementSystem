using System.Windows.Forms;
using HotelManagementSystem.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;
using HotelManagementSystem.Services;

namespace HotelManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IRepository<RoomType> roomTypeRepo = new InMemoryRepository<RoomType>();
            IRepository<Room> roomRepo = new InMemoryRepository<Room>();
            IRepository<Customer> customerRepo = new InMemoryRepository<Customer>();
            IRepository<Reservation> reservationRepo = new InMemoryRepository<Reservation>();
            IRepository<Stay> stayRepo = new InMemoryRepository<Stay>();
            IRepository<Payment> paymentRepo = new InMemoryRepository<Payment>();

            IActivityNotifier notifier = new ActivityNotifier();
            var pricingSelector = new PricingStrategySelector(
                new StandardPricingStrategy(),
                new VipCustomerPricingStrategy(),
                new WeeklyStayPricingStrategy(),
                new MonthlyStayPricingStrategy());

            IRoomTypeService roomTypeService = new RoomTypeService(roomTypeRepo, roomRepo, notifier);
            IRoomService roomService = new RoomService(roomRepo, roomTypeRepo, reservationRepo, stayRepo, notifier);
            ICustomerService customerService = new CustomerService(customerRepo, reservationRepo, stayRepo, notifier);
            IReservationService reservationService = new ReservationService(reservationRepo, roomRepo, roomTypeRepo, customerRepo, pricingSelector, notifier);
            IStayService stayService = new StayService(stayRepo, reservationRepo, roomRepo, customerRepo, notifier);
            IPaymentService paymentService = new PaymentService(paymentRepo, reservationRepo, stayRepo, customerRepo, roomRepo, notifier);
            IReportService reportService = new ReportService(roomRepo, roomTypeRepo, customerRepo, reservationRepo, stayRepo, paymentRepo);

            SeedDataLoader.Load(
                roomTypeService,
                roomService,
                customerService,
                reservationService,
                stayService,
                paymentService);

            Application.Run(new MainForm(
                roomTypeService,
                roomService,
                customerService,
                reservationService,
                stayService,
                paymentService,
                reportService,
                notifier));
        }
    }
}
