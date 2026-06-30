using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Corse_Project;

public partial class ClientsPage : UserControl
{
    public ClientsPage()
    {
        InitializeComponent();
        DataContext = new ClientsPageViewModel();
    }

    private ClientsPageViewModel ViewModel => (ClientsPageViewModel)DataContext!;

    private void SaveClient_Click(object? sender, RoutedEventArgs e)
    {
        ViewModel.SaveClient();
    }

    private void ClearForm_Click(object? sender, RoutedEventArgs e)
    {
        ViewModel.ClearForm();
    }

    private void EditClient_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Control control && control.DataContext is Clients client)
        {
            ViewModel.StartEdit(client);
        }
    }

    private void DeleteClient_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Control control && control.DataContext is Clients client)
        {
            ViewModel.DeleteClient(client);
        }
    }
}

public class ClientsPageViewModel : INotifyPropertyChanged
{
    private readonly DatabaseInitializer _database = new DatabaseInitializer();
    private int? _editingClientId;
    private string _searchText = string.Empty;
    private string _fullName = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _birthDayText = string.Empty;
    private string _registrationDateText = string.Empty;
    private string _status = "Активен";
    private string _note = string.Empty;

    public ObservableCollection<Clients> Clients { get; } = new ObservableCollection<Clients>();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                LoadClients();
            }
        }
    }

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set => SetProperty(ref _phoneNumber, value);
    }

    public string BirthDayText
    {
        get => _birthDayText;
        set => SetProperty(ref _birthDayText, value);
    }

    public string RegistrationDateText
    {
        get => _registrationDateText;
        set => SetProperty(ref _registrationDateText, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string Note
    {
        get => _note;
        set => SetProperty(ref _note, value);
    }

    public string SaveButtonText => _editingClientId == null ? "Добавить клиента" : "Сохранить изменения";

    public ClientsPageViewModel()
    {
        LoadClients();
    }

    public void LoadClients()
    {
        Clients.Clear();

        foreach (var client in _database.GetAllClients(SearchText))
        {
            Clients.Add(client);
        }
    }

    public void SaveClient()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(PhoneNumber))
        {
            return;
        }

        DateTime? birthDay = ParseDate(BirthDayText);
        DateTime? registrationDate = ParseDate(RegistrationDateText);
        string status = string.IsNullOrWhiteSpace(Status) ? "Активен" : Status.Trim();

        if (_editingClientId == null)
        {
            _database.AddClient(FullName.Trim(), PhoneNumber.Trim(), birthDay, registrationDate, status, Note);
        }
        else
        {
            _database.UpdateClient(_editingClientId.Value, FullName.Trim(), PhoneNumber.Trim(), birthDay, registrationDate, status, Note);
        }

        ClearForm();
        LoadClients();
    }

    public void StartEdit(Clients client)
    {
        _editingClientId = client.Id;
        FullName = client.FullName;
        PhoneNumber = client.PhoneNumber;
        BirthDayText = client.BirthDay?.ToString("yyyy-MM-dd") ?? string.Empty;
        RegistrationDateText = client.RegistrationDate?.ToString("yyyy-MM-dd") ?? string.Empty;
        Status = client.Status ?? "Активен";
        Note = client.Note ?? string.Empty;
        OnPropertyChanged(nameof(SaveButtonText));
    }

    public void DeleteClient(Clients client)
    {
        _database.DeleteClient(client.Id);
        ClearForm();
        LoadClients();
    }

    public void ClearForm()
    {
        _editingClientId = null;
        FullName = string.Empty;
        PhoneNumber = string.Empty;
        BirthDayText = string.Empty;
        RegistrationDateText = string.Empty;
        Status = "Активен";
        Note = string.Empty;
        OnPropertyChanged(nameof(SaveButtonText));
    }

    private static DateTime? ParseDate(string value)
    {
        return DateTime.TryParse(value, out var date) ? date : null;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
