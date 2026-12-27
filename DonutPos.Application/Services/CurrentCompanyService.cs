
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DonutPos.Application.Services;

public class CurrentCompanyService : INotifyPropertyChanged
{
    private string? _businessName;

    public string? BusinessName
    {
        get => _businessName;
        private set
        {
            if (_businessName == value)
                return;

            _businessName = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetCompany(string businessName)
    {
        BusinessName = businessName;
    }

    public void Clear()
    {
        BusinessName = null;
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
