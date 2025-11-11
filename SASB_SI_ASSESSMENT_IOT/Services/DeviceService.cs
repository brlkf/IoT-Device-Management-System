using SASB_SI_ASSESSMENT_IOT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SASB_SI_ASSESSMENT_IOT.Services
{
    public class DeviceService
    {
        private readonly ObservableCollection<IoTDevice> _devices;
        private readonly ObservableCollection<IoTDevice.ActionLog> _actionLogs;
        private int _nextDeviceId = 4;

        public DeviceService()
        {
            _devices = new ObservableCollection<IoTDevice> //initial dummy devices
            {
                new IoTDevice { Id = "1", Name = "Temperature Sensor", Type = "Sensor", Status = DeviceStatus.Online, LastUpdated = DateTime.Now.AddMinutes(-5) },
                new IoTDevice { Id = "2", Name = "Smart Light", Type = "Actuator", Status = DeviceStatus.Offline, LastUpdated = DateTime.Now.AddHours(-1) },
                new IoTDevice { Id = "3", Name = "Security Camera", Type = "Camera", Status = DeviceStatus.Online, LastUpdated = DateTime.Now.AddMinutes(-10) }
            };
            _actionLogs = new ObservableCollection<IoTDevice.ActionLog>();
            LogAction("System", "Device service initialized.");

        }

        public ObservableCollection<IoTDevice> GetDevices() => _devices; //get all devices
        public ObservableCollection<IoTDevice.ActionLog> GetActionLogs() => _actionLogs; //get action logs

        public void AddDevice(IoTDevice device) //add new device
        {
            device.Id = _nextDeviceId.ToString();
            _nextDeviceId++;
            device.LastUpdated = DateTime.Now;
            _devices.Add(device);
            LogAction("Add Device", $"Device '{device.Name}' (ID: {device.Id}) added. ");

        }

        public void UpdateDevice(IoTDevice device) //update device
        {
            device.LastUpdated = DateTime.Now;
            LogAction("Update Device", $"Device '{device.Name}' (ID: {device.Id}) updated. ");
        }

        public void DeleteDevice(IoTDevice device) //delete device
        {
            _devices.Remove(device);
            LogAction("Delete Device", $"Device '{device.Name}' (ID: {device.Id}) deleted. ");
        }

        public void ToggleDeviceStatus(IoTDevice device) //toggle device status
        {
            device.Status = device.Status == DeviceStatus.Online ? DeviceStatus.Offline : DeviceStatus.Online;
            device.LastUpdated = DateTime.Now;
            LogAction("Toggle Status", $"Device '{device.Name}' (ID: {device.Id}) status changed to {device.Status}. ");
        }

        private void LogAction(string action, string details) //add entry to action log (latest at top)
        {
            _actionLogs.Insert(0, new IoTDevice.ActionLog
            {
                Timestamp = DateTime.Now,
                Action = action,
                Description = details
            });

            while (_actionLogs.Count > 50) //keep only the latest 50 logs
            {
                _actionLogs.RemoveAt(_actionLogs.Count - 1);
            }
        }
    }
}
