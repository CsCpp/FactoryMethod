using System;

namespace FactoryMethod
{
    public abstract class MessangerBase : IMEssanger
    {
        /// <summary>
        /// Имя пользователя
        /// </summary>
        public string UserName { get; }
        /// <summary>
        /// Пароль пользователя
        /// </summary>
        public string Password { get; }
        /// <summary>
        /// Успешность подключения
        /// </summary>
        public bool Connected { get; }
        /// <summary>
        /// Создание экземпляра мессенджера  и авторизация
        /// </summary>
        /// <param name="name">Имя пользователя </param>
        /// <param name="password">Пароль пользователя</param>
        public MessangerBase(string name, string password)
        {
            if (!(string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(password)))
            {
                UserName = name;
                Password = password;
                Connected = Autorize();
            }
            else
            {
                Connected = false;
            }
        }
        /// <summary>
        /// Выполнить авторизацию в мессенджере
        /// </summary>
        /// <returns> ВЫполнена авторизация или нет</returns>
        public abstract bool Autorize();
        /// <summary>
        /// Обьявили фабричный метод для создания сообщения
        /// </summary>
        /// <param name="text"> Текст сообщения</param>
        /// <param name="source">Отправитель</param>
        /// <param name="target">Получатель</param>
        /// <returns>Сообщение готовое к отправке</returns>
        public abstract IMEssage CreateMessage(string text, string source, string target);

    }
}
