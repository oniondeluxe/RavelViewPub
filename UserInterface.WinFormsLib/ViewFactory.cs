using Odl.Tools.VisualStudio;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public class ViewFactory
    {
        private Dictionary<Type, Type> _registry;
        private Dictionary<TargetResolutions, Type> _subViewers;

        private Func<IRepositoryBuilder> RequestBuilder;

        public IIoDeviceFactory DeviceFactory { get; private set; }


        public ViewFactory(IIoDeviceFactory fact, Func<IRepositoryBuilder> requestBuilder)
        {
            RequestBuilder = requestBuilder;
            _registry = new Dictionary<Type, Type>();
            _subViewers = new Dictionary<TargetResolutions, Type>();
            DeviceFactory = fact;
        }


        public void Register(TargetResolutions instanceType, Type viewerType)
        {
            if (!_subViewers.ContainsKey(instanceType))
            {
                _subViewers.Add(instanceType, viewerType);
            }
        }


        public IItemViewer CreateViewer(TargetResolutions instance)
        {
            //var instance = arg.GetInnerInstance();

            // var instanceKey = instance.GetType();

            if (_subViewers.ContainsKey(instance))
            {
                var instanceType = _subViewers[instance];

                return Activator.CreateInstance(instanceType) as IItemViewer;
            }


            return null;
        }



        public void Register(Type instanceType, Type viewerType)
        {
            if (!_registry.ContainsKey(instanceType))
            {
                _registry.Add(instanceType, viewerType);
            }
        }


        public IItemViewer CreateViewer(ITaggedItem instance)
        {
            //var instance = arg.GetInnerInstance();
            if (instance != null)
            {
                var instanceKey = instance.GetType();

                if (_registry.ContainsKey(instanceKey))
                {
                    var instanceType = _registry[instanceKey];

                    var v = Activator.CreateInstance(instanceType) as IItemViewer;
                    v.RequestBuilder += () =>
                        {
                            return RequestBuilder();
                        };

                    return v;
                }
            }

            return null;
        }


        public string GetConfigValue(string key)
        {
            var aps = System.Configuration.ConfigurationManager.AppSettings;
            return aps.Get(key);

            //return "";
        }
    }
}
