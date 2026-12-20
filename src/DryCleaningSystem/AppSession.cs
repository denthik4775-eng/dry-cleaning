using System;
using DryCleaningSystem.Data;

namespace DryCleaningSystem
{
    /// Сведения о пользователе, вошедшем в систему в текущем сеансе.
    internal static class AppSession
    {
        public static UserInfo User { get; set; }

        public static bool IsAdmin
        {
            get { return User != null && User.Role == "Администратор"; }
        }

        public static bool IsManager
        {
            get { return User != null && User.Role == "Менеджер"; }
        }

        public static bool IsReceiver
        {
            get { return User != null && User.Role == "Приёмщик"; }
        }
    }
}
