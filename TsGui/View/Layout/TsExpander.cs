using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using TsGui.View.GuiOptions;

namespace TsGui.View.Layout
{
    public class TsExpander : ParentLayoutElement
    {
        public List<IGuiOption> Options = new List<IGuiOption>();
        public TsExpanderUI UserControl { get; private set; } = new TsExpanderUI();


        public string _header;
        public string Header
        {
            get { return this._header; }
            set
            {
                this._header = value;
                this.OnPropertyChanged(this, "Header");
            }
        }

        //constructors
        public TsExpander(ParentLayoutElement Parent, XElement InputXml)
        {
            this.UserControl.DataContext = this;
            this.LoadXml(InputXml, Parent);
        }

        public override void LoadXml(XElement InputXml, ParentLayoutElement parent)
        {
            base.LoadXml(InputXml);

            this.Header = XmlHandler.GetStringFromXml(InputXml, "Header", this.Header);

            IGuiOption newOption;

            //now read in the options and add to a dictionary for later use
            //do this last so the event subscriptions don't get setup too early (no toggles fired 
            //until everything is loaded.
            foreach (XElement x in InputXml.Elements())
            {
                if (x.Name == "GuiOption")
                {
                    newOption = GuiFactory.CreateGuiOption(x, this);
                    if (newOption == null) { continue; }
                    this.Options.Add(newOption);
                    this.UserControl.stackPanel.Children.Add(newOption.UserControl);
                }
                else if (x.Name == "Container")
                {
                    new UIContainer(this, x);
                }
            }
        }
    }
}
