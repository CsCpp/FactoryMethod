
using System.Dynamic;

namespace FactoryMethod
{
    // Интерфейс для подключения к IP месенджера
    public interface IMEssage
    {
        string Text { get; }
        string Target { get; }
        string Source { get; }
        void Send();
    }
}
