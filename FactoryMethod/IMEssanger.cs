
namespace FactoryMethod
{
    //Базовый интерфейс мессенджера
    public interface IMEssanger
    {
        string UserName { get; }
        string Password { get; }
        bool Connected { get; }
        IMEssage CreateMessage(string text, string source, string target);
        bool Autorize();
    }
}
