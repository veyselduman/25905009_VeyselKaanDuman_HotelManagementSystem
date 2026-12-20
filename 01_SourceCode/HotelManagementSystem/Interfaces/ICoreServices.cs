using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces
{
    public interface IRoomTypeService
    {
        List<RoomType> GetAll();
        RoomType GetById(int id);
        RoomType Add(RoomType roomType);
        void Update(RoomType roomType);
        void Delete(int id);
    }

    public interface IRoomService
    {
        List<Room> GetAll();
        Room GetById(int id);
        Room Add(Room room);
        void Update(Room room);
        void Delete(int id);
        List<Room> Filter(string searchText, RoomStatus? status, int? roomTypeId);
        void UpdateStatus(int roomId, RoomStatus newStatus);
    }

    public interface ICustomerService
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        Customer Add(Customer customer);
        void Update(Customer customer);
        void Delete(int id);
        List<Customer> Search(string keyword);
        List<Reservation> GetCustomerReservations(int customerId);
        List<Stay> GetCustomerStays(int customerId);
    }
}
