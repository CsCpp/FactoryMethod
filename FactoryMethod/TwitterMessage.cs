using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public class TwitterMessage : MessageBase
    {
        /// <summary>
        /// Новый экземпляр  сообщения для Твитера
        /// </summary>
        /// <param name="text">Текст ограничен 140 симвалами</param>
        /// <param name="source">Отправитель</param>
        /// <param name="target">Получатель</param>
        public TwitterMessage(string text, string source, string target) : base(text, source, target)
        {
            if (text.Length < +140)
            {
                Text = text;
            }
            else
            {
                Text = text.Substring(0, 140);
            }
        }
        /// <summary>
        /// Отправка сообщения
        /// </summary>
        public override void Send()
        {
            //Типа отправили в твиттер :)
            Console.WriteLine($"Twitter : твит от @{Target} : {Text}");
        }
    }
}
