namespace Ex12_DialogService.Models;

public class Contact : ViewModelBase
{
    private string _name = "";
    private string _phone = "";
    private string _email = "";

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
}
