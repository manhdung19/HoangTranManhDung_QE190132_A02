using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Implementations
{
    public class RoomRepository : IRoomRepository
    {
        //Singleton Pattern
        private static RoomRepository instance = null;
        private static readonly object instanceLock = new object();
        private RoomRepository() { }
        public static RoomRepository Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new RoomRepository();
                    }
                    return instance;
                }
            }
        }
        public List<RoomInformation> GetRooms()
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.RoomInformations.Include(r => r.RoomType).Where(r => r.RoomStatus == 1).ToList();
            }
        }

        public RoomInformation GetRoomById(int id)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                return context.RoomInformations.Include(r => r.RoomType).FirstOrDefault(r => r.RoomID == id);
            }
        }

        public void AddRoom(RoomInformation room)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                room.RoomStatus = 1;
                context.RoomInformations.Add(room);
                context.SaveChanges();
            }
        }

        public void UpdateRoom(RoomInformation room)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                context.RoomInformations.Update(room);
                context.SaveChanges();
            }
        }

        public void DeleteRoom(int id)
        {
            using (var context = new FUMiniHotelManagementContext())
            {
                var room = context.RoomInformations.Find(id);
                if (room == null) return;

                bool isInBookingDetail = context.BookingDetails.Any(bd => bd.RoomID == id);

                if (isInBookingDetail)
                {
                    room.RoomStatus = 2;
                    context.RoomInformations.Update(room);
                }
                else
                {
                    context.RoomInformations.Remove(room);
                }
                context.SaveChanges();
            }
        }
    }
}