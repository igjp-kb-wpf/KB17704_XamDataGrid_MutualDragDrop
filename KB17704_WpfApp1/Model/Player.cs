using KB17704_WpfApp1.Infrastructure;

namespace KB17704_WpfApp1.Model;

internal class Player : ObservableObject
{
    private int _registrationNo;

    public int RegistrationNo
    {
        get => _registrationNo;
        set => SetProperty(ref _registrationNo, value);
    }

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _position = string.Empty;
    public string Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }
}
