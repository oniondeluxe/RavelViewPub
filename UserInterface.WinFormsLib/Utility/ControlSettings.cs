using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Applications.Clients.Configuration
{
    public class ControlSettings
    {
        private const string REGBASE = @"SOFTWARE\Visma\NamespaceUtils";

        RegistryKey _reg;


        public string ID { get; private set; }


        private string RegPath
        {
            get
            {
                return REGBASE + "\\" + ID;
            }
        }


        public ControlSettings(string id)
        {
            ID = id;

            // --- Create reg root
            try
            {
                _reg = Registry.CurrentUser.CreateSubKey(RegPath, RegistryKeyPermissionCheck.ReadWriteSubTree);
            }
            catch
            {
            }
        }


        public void SaveControlSetting(Control ctl)
        {
            if ((ctl != null) && (_reg != null))
            {
                if (ctl is Button)
                {
                    return;
                }
                var val = ctl.Text;
                if (ctl is ComboBox)
                {
                    var selItm = (ctl as ComboBox).SelectedItem;
                    if (selItm != null)
                    {
                        val = selItm.ToString();
                    }
                }

                _reg.SetValue(ctl.Name, val);
            }
        }


        public void LoadControlSetting(Control ctl)
        {
            if ((ctl != null) && (_reg != null))
            {
                if (ctl is Button)
                {
                    return;
                }

                var curVal = _reg.GetValue(ctl.Name);
                if (curVal != null)
                {
                    if (!string.IsNullOrEmpty(curVal.ToString()))
                    {
                        if (ctl is ComboBox)
                        {
                            ctl.Tag = curVal.ToString();
                        }
                        else
                        {
                            ctl.Text = curVal.ToString();
                        }
                    }
                }
            }
        }


        public void LoadWindowLayout(Form frm)
        {
            //frm.Location = new Point(100, 100);
            //frm.Size = new Size(1600, 1400);

            var scrn = System.Windows.Forms.Screen.PrimaryScreen;
            var foundScreen = false;

            var dev = _reg.GetValue(frm.Name + ".DEVICE");
            if (dev != null)
            {
                // --- Enumerate screens
                foreach (var item in System.Windows.Forms.Screen.AllScreens)
                {
                    if (item.DeviceName.Equals(dev))
                    {
                        scrn = item;
                        foundScreen = true;
                        break;
                    }
                }
            }

            if (foundScreen)
            {
                var loc = _reg.GetValue(frm.Name + ".LOCATION");
                if (loc != null)
                {
                    frm.Location = ParsePointFromRegValue(loc);
                }
                var sz = _reg.GetValue(frm.Name + ".SIZE");
                if (sz != null)
                {
                    frm.Size = ParseSizeFromRegValue(sz);
                }
            }
        }


        public void SaveWindowLayout(Form frm)
        {
            // Last screen
            var scrn = System.Windows.Forms.Screen.FromControl(frm);

            _reg.SetValue(frm.Name + ".DEVICE", scrn.DeviceName);
            _reg.SetValue(frm.Name + ".LOCATION", frm.Location.X + ":" + frm.Location.Y);
            _reg.SetValue(frm.Name + ".SIZE", frm.Size.Width + ":" + frm.Size.Height);
        }


        private Point ParsePointFromRegValue(object val)
        {
            var parts = val.ToString().Split(":".ToCharArray());
            return new Point(Int32.Parse(parts[0]), Int32.Parse(parts[1]));
        }


        private Size ParseSizeFromRegValue(object val)
        {
            var parts = val.ToString().Split(":".ToCharArray());
            return new Size(Int32.Parse(parts[0]), Int32.Parse(parts[1]));
        }
    }
}
