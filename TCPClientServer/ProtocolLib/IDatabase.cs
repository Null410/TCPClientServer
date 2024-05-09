using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public interface IDatabase
    {
        /// <summary>
        /// Подключение к БД
        /// </summary>
        void Connect();
        /// <summary>
        /// Попытка получения информации о пользователе по логину
        /// </summary>
        /// <param name="login">Логин</param>
        /// <param name="user">Пользователь</param>
        /// <returns>Значение true, если пользователь найден, иначе - false</returns>
        bool TryGetUser(string login, out User user);
        /// <summary>
        /// Добавление сессионного ключа
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <param name="device">Устройство</param>
        /// <param name="key">Ключ</param>
        /// <returns>Идентификатор сессии</returns>
        int WriteSessionKey(int userId, DateTime dateUtc, string device, byte[] key);
        /// <summary>
        /// Попытка добавление пользователя (регистрация)
        /// </summary>
        /// <param name="login">Логин</param>
        /// <param name="HSP">Представление пароля</param>
        /// <returns>Значение true, если пользователь добавлен, иначе - false</returns>
        bool TryAddUser(string login, byte[] HSP);
        bool TryGetSessionKey(int sessionId, out Session session, out bool needChange);
        /// <summary>
        /// Отключение от БД
        /// </summary>
        bool TryUpdateSessionKey(int sessionId, DateTime dateUtc, byte[] key);
        void Disconnect();
    }
}
