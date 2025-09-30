namespace RestaurantReservation.Db
{
    public class DbInit
    {
        public static void CreateDb()
        {
            using (RestaurantReservationDbContext context = new RestaurantReservationDbContext())
            {
                context.Database.EnsureCreated();
            }
        }
    }
}
