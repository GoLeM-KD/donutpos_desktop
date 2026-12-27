
using DonutPos.Application.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DonutPos.Application.Services;

public class CurrentUserService : INotifyPropertyChanged
{
    private string? _userId;
    private string? _username;

    private bool _invo;
    private bool _grn;
    private bool _addItem;
    private bool _changeItem;
    private bool _addCus;
    private bool _addSup;
    private bool _settleCredits;
    private bool _handleUsers;
    private bool _isAuthenticated;

    public string? UserId
    {
        get => _userId;
        private set => SetProperty(ref _userId, value);
    }

    public string? Username
    {
        get => _username;
        private set => SetProperty(ref _username, value);
    }

    public bool Invo
    {
        get => _invo;
        private set => SetProperty(ref _invo, value);
    }

    public bool Grn
    {
        get => _grn;
        private set => SetProperty(ref _grn, value);
    }

    public bool AddItem
    {
        get => _addItem;
        private set => SetProperty(ref _addItem, value);
    }

    public bool ChangeItem
    {
        get => _changeItem;
        private set => SetProperty(ref _changeItem, value);
    }

    public bool AddCus
    {
        get => _addCus;
        private set => SetProperty(ref _addCus, value);
    }

    public bool AddSup
    {
        get => _addSup;
        private set => SetProperty(ref _addSup, value);
    }

    public bool SettleCredits
    {
        get => _settleCredits;
        private set => SetProperty(ref _settleCredits, value);
    }

    public bool HandleUsers
    {
        get => _handleUsers;
        private set => SetProperty(ref _handleUsers, value);
    }

    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        private set => SetProperty(ref _isAuthenticated, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetCurrentUser(UserLoginResult user)
    {
        if (!user.Success)
        {
            throw new InvalidOperationException(
                "Cannot create a session for an unsuccessful login.");
        }

        UserId = user.UserId;
        Username = user.Username;

        Invo = user.Invo;
        Grn = user.Grn;
        AddItem = user.AddItem;
        ChangeItem = user.ChangeItem;
        AddCus = user.AddCus;
        AddSup = user.AddSup;
        SettleCredits = user.SettleCredits;
        HandleUsers = user.HandleUsers;

        IsAuthenticated = true;
    }

    public void Clear()
    {
        UserId = null;
        Username = null;

        Invo = false;
        Grn = false;
        AddItem = false;
        ChangeItem = false;
        AddCus = false;
        AddSup = false;
        SettleCredits = false;
        HandleUsers = false;

        IsAuthenticated = false;
    }

    private void SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;

        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
