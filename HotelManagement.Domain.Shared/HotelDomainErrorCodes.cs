namespace HotelManagement.Domain.Shared
{
    public static class HotelDomainErrorCodes
    {
        private const string Prefix = "Hotel.Error:";
        //USER ERRORS
        public const string UserAlreadyExists = $"{Prefix}10001";
        public const string UserNotFound = $"{Prefix}10002";
        public const string UserNotChanged = $"{Prefix}10003";
        public const string UserMustLogin = $"{Prefix}10004";
        public const string NegativeBalance = $"{Prefix}10005";
        public const string IncorrectInputs = $"{Prefix}10006";
        public const string UserNullInputs = $"{Prefix}10007";
        //HOTEL ERRORS
        public const string UserNotOwner = $"{Prefix}20001";
        public const string HotelNotFound = $"{Prefix}20002";
        public const string HotelAlreadyExists = $"{Prefix}20003";
        public const string HotelNotChanged = $"{Prefix}20004";

        //ROOM ERRORS
        public const string RoomNotFound = $"{Prefix}30001";
        public const string RoomAlreadyExists = $"{Prefix}30002";
        public const string RoomAlreadyDeleted = $"{Prefix}30003";
        public const string RoomNotChanged = $"{Prefix}30004";


        //RESERVATION ERRORS
        public const string ReservationNotExist = $"{Prefix}40001";
        public const string ReservationDatesFaulty = $"{Prefix}40002";
        public const string ReservationCantUpdate = $"{Prefix}40003";
        public const string ReservationDatesCollide = $"{Prefix}40004";
        public const string ReservationAlreadyExists = $"{Prefix}40005";
        public const string ReservationAlreadyDeleted = $"{Prefix}40006";
        public const string ReservationCantCreate = $"{Prefix}40007";

        //TRANSACTION ERRORS
        public const string NotEnoughMoney = $"{Prefix}50001";
        
    }
}
