using System;

namespace FactoryMethod
{
    /// <summary>
    /// Реализация месенджера Твиттера
    /// </summary>
    public class TwitterMessanger : MessangerBase
    {
        /// <summary>
        /// Создать экземпляр мессенджера
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="password">Пароль</param>
        public TwitterMessanger(string name, string password) : base(name, password)
        {
        }
        /// <summary>
        /// Авторизация пользователя в Твиттере
        /// </summary>
        /// <returns>Успех\нет</returns>
        public override bool Autorize()
        {
            // Типа подключились к Твитеру через API
            Console.WriteLine($"Авторизация в Twitter пользователя @{UserName} c паролем {Password} !\n");
            return true;
        }
        /// <summary>
        ///Создать сообщение
        /// </summary>
        /// <param name="text">Сообщение</param>
        /// <param name="source">Отправитель</param>
        /// <param name="target">Получатель</param>
        /// <returns>Готовое сообщение</returns>
        public override IMEssage CreateMessage(string text, string source, string target)
        {
          // Тут можно отправить копию в МВД 
           var message = new TwitterMessage(text, source, target);
            return message;
        }
    }
}
