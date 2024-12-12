using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class DeviceFactoryManager
    {
        private IIoDeviceFactory _fact;

        static DeviceFactoryManager _instance;

        private DeviceFactoryManager()
        {

        }


        public static DeviceFactoryManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DeviceFactoryManager();
                }

                return _instance;
            }
        }


        public void RegisterFactory<TI>(TI fact) where TI : IIoDeviceFactory
        {
            _fact = fact;
        }


        public IIoDeviceFactory Factory
        {
            get
            {
                return _fact;
            }
        }
    }
}
