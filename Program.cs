using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace NewTask
{
    //Task 1.

    // public class SmartLamp
    // {
    //     private bool _isOn;
    //     private int _brightness;
    //     private string _color;

    //     public int Brightness
    //     {
    //         get { return _brightness; }
    //         set
    //         {
    //             if (value >= 0 && value <= 100)
    //             {
    //                 _brightness = value;
    //             }
    //             else
    //             {
    //                 Console.WriteLine(" Brightness 0 ve 100 arasinda olmalidir!");
    //             }
    //         }
    //     }

    //     public string Color
    //     {
    //         get { return _color; }
    //         set
    //         {
    //             if (!string.IsNullOrWhiteSpace(value))
    //             {
    //                 _color = value;
    //             }
    //             else
    //             {
    //                 Console.WriteLine("yalnis reng!");
    //             }
    //         }
    //     }

    //     public void TurnOn()
    //     {
    //         _isOn = true;
    //         Console.WriteLine("Lampa yanilidir");
    //     }

    //     public void TurnOff()
    //     {
    //         _isOn = false;
    //         Console.WriteLine("Lampa sonuldur");
    //     }

    //     public void ShowStatus()
    //     {
    //         string status = _isOn ? "yanilidir" : "sonuludur";
    //         Console.WriteLine($"Lamp status: {status}, Brightness: {_brightness}, Reng: {_color}");
    //     }
    // }

    // public class Program
    // {
    //     public static void Main()
    //     {
    //         SmartLamp lamp = new SmartLamp();

    //         lamp.TurnOn();
    //         lamp.Brightness = 75;
    //         lamp.Color = "mavi";
    //         lamp.ShowStatus();

    //         lamp.Brightness = 150;
    //         lamp.Color = "";

    //         lamp.TurnOff();
    //         lamp.ShowStatus();
    //     }
    // }



    //Task 2

    // public class CarDashboard
    // {
    //     private int _speed;
    //     private int _fuelLevel;
    //     private bool _engineOn;

    //     public int Speed
    //     {
    //         get { return _speed; }
    //         set
    //         {
    //             if (!_engineOn)
    //             {
    //                 Console.WriteLine("Mühərrik söndürülüb!");
    //                 return;
    //             }

    //             if (value >= 0 && value <= 200)
    //             {
    //                 _speed = value;
    //             }
    //             else
    //             {
    //                 Console.WriteLine("Sürət 0 ilə 200 km/saat arasında olmalıdır!");
    //             }
    //         }
    //     }

    //     public int FuelLevel
    //     {
    //         get { return _fuelLevel; }
    //         set
    //         {
    //             if (value >= 0 && value <= 100)
    //             {
    //                 _fuelLevel = value;
    //                 if (_fuelLevel < 10)
    //                 {
    //                     Console.WriteLine("Yanacaq azdır!");
    //                 }
    //             }
    //             else
    //             {
    //                 Console.WriteLine("Yanacaq səviyyəsi 0% ilə 100% arasında olmalıdır!");
    //             }
    //         }
    //     }

    //     public void StartEngine()
    //     {
    //         _engineOn = true;
    //         Console.WriteLine("Mühərrik işə salındı");
    //     }

    //     public void StopEngine()
    //     {
    //         _engineOn = false;
    //         _speed = 0;
    //         Console.WriteLine("Mühərrik söndürüldü");
    //     }

    //     public void ShowStatus()
    //     {
    //         string engineStatus = _engineOn ? "AÇIQ" : "SÖNÜK";
    //         Console.WriteLine($"Mühərrik: {engineStatus}, Sürət: {_speed} km/saat, Yanacaq səviyyəsi: {_fuelLevel}%");
    //     }
    // }

    // public class Program
    // {
    //     public static void Main()
    //     {
    //         CarDashboard car = new CarDashboard();

    //         car.FuelLevel = 50;
    //         car.ShowStatus();

    //         car.Speed = 100;

    //         car.StartEngine();
    //         car.Speed = 120;
    //         car.ShowStatus();

    //         car.FuelLevel = 5;

    //         car.StopEngine();
    //         car.ShowStatus();
    //     }
    // }


    //Task 3

    public class SmartDoor
    {
        private bool _isLocked;
        private bool _isOpen;
        private string _password;

        public string Password
        {
            get { return _password; }
            set
            {
                if (value.Length >= 4)
                {
                    _password = value;
                }
                else
                {
                    Console.WriteLine("Şifrə çox qısadır!");
                }
            }
        }

        public void LockDoor()
        {
            _isLocked = true;
            _isOpen = false;
            Console.WriteLine("Qapı kilidləndi");
        }

        public void UnlockDoor(string password)
        {
            if (password == _password)
            {
                _isLocked = false;
                Console.WriteLine("Qapı kiliddən açıldı");
            }
            else
            {
                Console.WriteLine("Şifrə yanlışdır!");
            }
        }

        public void OpenDoor()
        {
            if (_isLocked)
            {
                Console.WriteLine("Qapı kilidlidir!");
            }
            else
            {
                _isOpen = true;
                Console.WriteLine("Qapı açıldı");
            }
        }

        public void CloseDoor()
        {
            _isOpen = false;
            Console.WriteLine("Qapı bağlandı");
        }

        public void ShowStatus()
        {
            string lockStatus = _isLocked ? "Kilidli" : "Açıq";
            string openStatus = _isOpen ? "Bəli" : "Xeyr";
            Console.WriteLine($"Qapının vəziyyəti: {lockStatus}, Açıqdır: {openStatus}");
        }
    }

    public class Program
    {
        public static void Main()
        {
            SmartDoor door = new SmartDoor();

            door.Password = "123";      // Qısa şifrə
            door.Password = "1234";     // Düzgün şifrə

            door.LockDoor();
            door.ShowStatus();

            door.UnlockDoor("0000");    // Yanlış şifrə
            door.UnlockDoor("1234");    // Düzgün şifrə

            door.OpenDoor();
            door.ShowStatus();

            door.CloseDoor();
            door.LockDoor();
            door.ShowStatus();
        }


    }
}