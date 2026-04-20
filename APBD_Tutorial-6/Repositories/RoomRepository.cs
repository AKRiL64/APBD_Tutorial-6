using APBD_Tutorial_6.Models;

namespace APBD_Tutorial_6.Repositories;


public class RoomRepository
{
    private static List<Room> rooms = new List<Room>()
    {
        new Room
        {
            Id = 1,
            Name = "Room A101",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 20,
            HasProjector = true,
            IsActive = true,
        },

        new Room
        {
            Id = 2,
            Name = "Room A102",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 15,
            HasProjector = false,
            IsActive = true
        },

        new Room
        {
            Id = 3,
            Name = "Room A201",
            BuildingCode = "A",
            Floor = 2,
            Capacity = 150,
            HasProjector = true,
            IsActive = true
        },

        new Room
        {
            Id = 4,
            Name = "Room B_Deprecated",
            BuildingCode = "B",
            Floor = -1,
            Capacity = 42,
            HasProjector = false,
            IsActive = false
        }
    };
    

    public List<Room> GetAllRooms()
    {
        return rooms;
    }

    public Room GetRoomById(int id)
    {
        return rooms.FirstOrDefault(r => r.Id == id);
    }

    public List<Room> GetRoomsByBuildingCode(string buildingCode)
    {
        return rooms.Where(r => r.BuildingCode.Equals(buildingCode))
            .ToList();
    }

    public List<Room> GetAllRoomsFilteredMinCapacityHasProjectorIsActive(int minCapacity, bool hasProjector,
        bool isActive)
    {
        return rooms.Where(room => room.Capacity >= minCapacity 
                                   && room.HasProjector == hasProjector 
                                   && room.IsActive == isActive)
            .ToList();
    }

    public void AddRoom(Room room)
    {
        room.Id = rooms.Max(r => r.Id) + 1;
        rooms.Add(room);
    }

    public void UpdateRoom(Room room)
    {
        var existingRoom = rooms.FirstOrDefault(r => r.Id == room.Id);

        if (existingRoom != null)
        {
            existingRoom.Name = room.Name;
            existingRoom.BuildingCode = room.BuildingCode;
            existingRoom.Floor = room.Floor;
            existingRoom.Capacity = room.Capacity;
            existingRoom.HasProjector = room.HasProjector;
            existingRoom.IsActive = room.IsActive;
        }
    }

    public void DeleteRoom(Room room)
    {
        rooms.Remove(room);
    }

    
    
}