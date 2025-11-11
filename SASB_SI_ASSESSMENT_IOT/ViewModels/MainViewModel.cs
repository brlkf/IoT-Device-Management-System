using SASB_SI_ASSESSMENT_IOT.Models;
using SASB_SI_ASSESSMENT_IOT.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using static SASB_SI_ASSESSMENT_IOT.Models.IoTDevice;

namespace SASB_SI_ASSESSMENT_IOT.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DeviceService _deviceService;
        private IoTDevice _selectedDevice;
        private string _deviceName;
        private string _deviceType;
        private bool _isEditMode;

        // For device communication simulation
        private DispatcherTimer _simulationTimer;
        private Random _random;

        public MainViewModel()
        {
            // Initialize services
            _deviceService = new DeviceService();
            _random = new Random();

            // Initialize commands
            AddDeviceCommand = new RelayCommand(ExecuteAddDevice, CanExecuteAddDevice);
            UpdateDeviceCommand = new RelayCommand(ExecuteUpdateDevice, CanExecuteUpdateDevice);
            DeleteDeviceCommand = new RelayCommand(ExecuteDeleteDevice, CanExecuteDeleteDevice);
            ToggleStatusCommand = new RelayCommand(ExecuteToggleStatus, CanExecuteToggleStatus);
            ClearFormCommand = new RelayCommand(ExecuteClearForm);

            // START DEVICE COMMUNICATION SIMULATION
            StartSimpleSimulation();
        }

        // PROPERTIES
        public ObservableCollection<IoTDevice> Devices => _deviceService.GetDevices();
        public ObservableCollection<ActionLog> ActionLogs => _deviceService.GetActionLogs();

        public IoTDevice SelectedDevice
        {
            get => _selectedDevice;
            set
            {
                _selectedDevice = value;
                OnPropertyChanged(nameof(SelectedDevice));

                if (value != null)
                {
                    DeviceName = value.Name;
                    DeviceType = value.Type;
                    IsEditMode = true;
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string DeviceName
        {
            get => _deviceName;
            set
            {
                _deviceName = value;
                OnPropertyChanged(nameof(DeviceName));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string DeviceType
        {
            get => _deviceType;
            set
            {
                _deviceType = value;
                OnPropertyChanged(nameof(DeviceType));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
            }
        }

        // COMMANDS
        public ICommand AddDeviceCommand { get; }
        public ICommand UpdateDeviceCommand { get; }
        public ICommand DeleteDeviceCommand { get; }
        public ICommand ToggleStatusCommand { get; }
        public ICommand ClearFormCommand { get; }

        // DEVICE COMMUNICATION SIMULATION

        /// Start simple device communication simulation
        /// Sends fake data every 5 seconds
        private void StartSimpleSimulation()
        {
            _simulationTimer = new DispatcherTimer();
            _simulationTimer.Interval = TimeSpan.FromSeconds(5); // Every 5 seconds
            _simulationTimer.Tick += SimulationTimer_Tick;
            _simulationTimer.Start();
        }

        /// Timer tick - simulates receiving data from devices
        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            // Loop through all devices
            foreach (var device in Devices)
            {
                // Only send data if device is online
                if (device.Status == DeviceStatus.Online)
                {
                    // Generate fake sensor data
                    string fakeData = GenerateFakeData(device);

                    // Add to action log
                    ActionLogs.Insert(0, new ActionLog
                    {
                        Timestamp = DateTime.Now,
                        Action = "Data Received",
                        Description = $"{device.Name}: {fakeData}"
                    });
                }
                else
                {
                    // Device is offline - log that no data is being received
                    // This only logs once every 30 seconds to avoid spam
                    if (_random.Next(0, 100) < 17) // ~1 in 6 chance = once per 30 sec
                    {
                        ActionLogs.Insert(0, new ActionLog
                        {
                            Timestamp = DateTime.Now,
                            Action = "⚠️ No Data - Device Offline",
                            Description = $"{device.Name} (ID: {device.Id}): Device is offline. No data being received."
                        });
                    }
                }
            }

            // Keep only last 50 logs
            while (ActionLogs.Count > 50)
            {
                ActionLogs.RemoveAt(ActionLogs.Count - 1);
            }
        }

        /// Handle device disconnection - logs error and updates status
        private void HandleDeviceDisconnection(IoTDevice device)
        {
            // Change device status to Offline
            _deviceService.ToggleDeviceStatus(device);

            // Log the error in Action Log (no popup)
            ActionLogs.Insert(0, new ActionLog
            {
                Timestamp = DateTime.Now,
                Action = "⚠️ ERROR - Connection Lost",
                Description = $"{device.Name} (ID: {device.Id}): Device disconnected - No response from device. Status changed to OFFLINE."
            });
        }

        /// Handle device reconnection - logs success
        private void HandleDeviceReconnection(IoTDevice device)
        {
            // Change device status to Online
            _deviceService.ToggleDeviceStatus(device);

            // Log the reconnection in Action Log (no popup)
            ActionLogs.Insert(0, new ActionLog
            {
                Timestamp = DateTime.Now,
                Action = "✓ Device Reconnected",
                Description = $"{device.Name} (ID: {device.Id}): Connection restored successfully. Status changed to ONLINE."
            });
        }

        /// Generate fake sensor data based on device type
        private string GenerateFakeData(IoTDevice device)
        {
            switch (device.Type.ToLower())
            {
                case "sensor":
                case "temperature sensor":
                    // Random temperature between 20-30°C
                    double temp = 20 + (_random.NextDouble() * 10);
                    return $"Temperature: {temp:F1}°C";

                case "actuator":
                case "smart light":
                    // Random brightness 0-100%
                    int brightness = _random.Next(0, 101);
                    return $"Brightness: {brightness}%";

                case "camera":
                case "motion sensor":
                case "security camera":
                    // Random motion detection
                    bool motion = _random.Next(0, 2) == 1;
                    return motion ? "Motion Detected!" : "No Motion";

                case "thermostat":
                    // Random target temperature
                    int targetTemp = _random.Next(20, 26);
                    return $"Target Temp: {targetTemp}°C";

                default:
                    // Generic data
                    return $"Value: {_random.Next(0, 100)}";
            }
        }

        // VALIDATION METHODS

        /// Validates device name and type inputs
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = string.Empty;

            // Trim whitespace
            var trimmedName = DeviceName?.Trim() ?? string.Empty;
            var trimmedType = DeviceType?.Trim() ?? string.Empty;

            // Check if empty
            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                errorMessage = "Device Name cannot be empty or whitespace only.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(trimmedType))
            {
                errorMessage = "Device Type cannot be empty or whitespace only.";
                return false;
            }

            // Check for excessive spacing
            if (trimmedName.Contains("  "))
            {
                errorMessage = "Device Name contains excessive spacing. Please use single spaces.";
                return false;
            }

            if (trimmedType.Contains("  "))
            {
                errorMessage = "Device Type contains excessive spacing. Please use single spaces.";
                return false;
            }

            // Check minimum length
            if (trimmedName.Length < 3)
            {
                errorMessage = "Device Name must be at least 3 characters long.";
                return false;
            }

            if (trimmedType.Length < 2)
            {
                errorMessage = "Device Type must be at least 2 characters long.";
                return false;
            }

            // Check maximum length
            if (trimmedName.Length > 50)
            {
                errorMessage = "Device Name cannot exceed 50 characters.";
                return false;
            }

            if (trimmedType.Length > 30)
            {
                errorMessage = "Device Type cannot exceed 30 characters.";
                return false;
            }

            return true;
        }

        /// Checks if device name already exists (case-insensitive)
        private bool IsDuplicateDeviceName(string deviceName, string currentDeviceId = null)
        {
            var trimmedName = deviceName.Trim();

            return Devices.Any(d =>
                d.Name.Equals(trimmedName, StringComparison.OrdinalIgnoreCase) &&
                d.Id != currentDeviceId
            );
        }

        // ADD DEVICE COMMAND
        private bool CanExecuteAddDevice(object parameter)
        {
            return !IsEditMode &&
                   !string.IsNullOrWhiteSpace(DeviceName) &&
                   !string.IsNullOrWhiteSpace(DeviceType);
        }

        private void ExecuteAddDevice(object parameter)
        {
            // Validate input
            if (!ValidateInput(out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Trim inputs
            var trimmedName = DeviceName.Trim();
            var trimmedType = DeviceType.Trim();

            // Check for duplicate
            if (IsDuplicateDeviceName(trimmedName))
            {
                MessageBox.Show(
                    $"A device with the name '{trimmedName}' already exists.\nPlease use a different name.",
                    "Duplicate Device",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Create and add device
            var newDevice = new IoTDevice
            {
                Name = trimmedName,
                Type = trimmedType,
                Status = DeviceStatus.Online
            };

            _deviceService.AddDevice(newDevice);
            ClearForm();
        }

        // UPDATE DEVICE COMMAND
        private bool CanExecuteUpdateDevice(object parameter)
        {
            return IsEditMode &&
                   SelectedDevice != null &&
                   !string.IsNullOrWhiteSpace(DeviceName) &&
                   !string.IsNullOrWhiteSpace(DeviceType);
        }

        private void ExecuteUpdateDevice(object parameter)
        {
            // Validate input
            if (!ValidateInput(out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Trim inputs
            var trimmedName = DeviceName.Trim();
            var trimmedType = DeviceType.Trim();

            // Check for duplicate (excluding current device)
            if (IsDuplicateDeviceName(trimmedName, SelectedDevice.Id))
            {
                MessageBox.Show(
                    $"A device with the name '{trimmedName}' already exists.\nPlease use a different name.",
                    "Duplicate Device",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Update device
            SelectedDevice.Name = trimmedName;
            SelectedDevice.Type = trimmedType;
            _deviceService.UpdateDevice(SelectedDevice);
            ClearForm();
        }

        // DELETE DEVICE COMMAND
        private bool CanExecuteDeleteDevice(object parameter)
        {
            return IsEditMode && SelectedDevice != null;
        }

        private void ExecuteDeleteDevice(object parameter)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{SelectedDevice.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _deviceService.DeleteDevice(SelectedDevice);
                ClearForm();
            }
        }

        // TOGGLE STATUS COMMAND
        private bool CanExecuteToggleStatus(object parameter)
        {
            return IsEditMode && SelectedDevice != null;
        }

        private void ExecuteToggleStatus(object parameter)
        {
            _deviceService.ToggleDeviceStatus(SelectedDevice);
        }

        // CLEAR FORM COMMAND
        private void ExecuteClearForm(object parameter = null)
        {
            SelectedDevice = null;
            DeviceName = string.Empty;
            DeviceType = string.Empty;
            IsEditMode = false;
            CommandManager.InvalidateRequerySuggested();
        }

        private void ClearForm()
        {
            ExecuteClearForm(null);
        }

        // PROPERTY CHANGED NOTIFICATION

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}