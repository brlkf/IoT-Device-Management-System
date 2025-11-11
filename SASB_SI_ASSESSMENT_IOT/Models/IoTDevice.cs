using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace SASB_SI_ASSESSMENT_IOT.Models
{
    
        public enum DeviceStatus
        {
            Online,
            Offline

        }

        public class IoTDevice : INotifyPropertyChanged
        {
            private string _id;
            private string _name;
            private string _type;
            private DeviceStatus _status;
            private DateTime _lastUpdated;

            public string Id
            {
                get => _id;
                set
                {
                    if (_id != value)
                    {
                        _id = value;
                        OnPropertyChanged(nameof(Id));
                    }
                }
            }

            public string Name
            {
                get => _name;
                set
                {
                    if (_name != value)
                    {
                        _name = value;
                        OnPropertyChanged(nameof(Name));
                    }
                }
            }

            public string Type
            {
                get => _type;
                set
                {
                    if (_type != value)
                    {
                        _type = value;
                        OnPropertyChanged(nameof(Type));
                    }
                }
            }

            public DeviceStatus Status
            {
                get => _status;
                set
                {
                    if (_status != value)
                    {
                        _status = value;
                        OnPropertyChanged(nameof(Status));
                        OnPropertyChanged(nameof(StatusText));
                    }
                }
            }

            public string StatusText => Status.ToString();

            public DateTime LastUpdated
            {
                get => _lastUpdated;
                set
                {
                    if (_lastUpdated != value)
                    {
                        _lastUpdated = value;
                        OnPropertyChanged(nameof(LastUpdated));
                    }
                }
            }



            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            public class ActionLog
            {
                public DateTime Timestamp { get; set; }
                public string Action { get; set; }
                public string Description { get; set; }

                public string FormattedLog => $"[{Timestamp:HH:mm:ss}] {Action}: {Description}";
            }
        }

    }

