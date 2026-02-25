using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public abstract class MessageBase : IMEssage
    {
        /// <summary>
        /// Текст сообщения
        /// </summary>
        public string Text { get; protected set; }
        /// <summary>
        /// Получатель сообщения
        /// </summary>
        public string Target { get; }
        /// <summary>
        /// Отправитель сообщения
        /// </summary>
        public string Source { get; }
        public MessageBase(string text, string source, string target)
        {
            //TODO: проверяем входящие данные на корректность!
            Text = text;
            Source = source;
            Target = target;
        }
       /// <summary>
       /// Отправить сообщение
       /// </summary>
        public abstract void Send();
    }
}
