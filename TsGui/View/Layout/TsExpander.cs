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
        public TsExpander(XElement InputXml, ParentLayoutElement Parent): base(Parent)
        {
            this.UserControl.DataContext = this;
            this.LoadXml(InputXml, Parent);
        }

        public override void LoadXml(XElement InputXml, ParentLayoutElement parent)
        {
            base.LoadXml(InputXml);

            this.Header = XmlHandler.GetStringFromXml(InputXml, "Header", this.Header);

            //now read in the options and add to a dictionary for later use
            //do this last so the event subscriptions don't get setup too early (no toggles fired 
            //until everything is loaded.
            foreach (XElement x in InputXml.Elements())
            {
                switch (x.Name.ToString())
                {
                    case "Row":
                        var row = new TsRow(x, this);
                        if (row == null) { continue; }
                        this.UserControl.stackPanel.Children.Add(row.Panel);
                        break;
                    case "Column":
                        var col = new TsColumn(x, this);
                        if (col == null) { continue; }
                        this.UserControl.stackPanel.Children.Add(col.Panel);
                        break;
                    case "GuiOption":
                        var newOption = GuiFactory.CreateGuiOption(x, this);
                        if (newOption == null) { continue; }
                        this.UserControl.stackPanel.Children.Add(newOption.UserControl);
                        break;
                    default:
                        throw new Exception("Unknown element in TsExpander: " + x.Name.ToString());
                }
            }
        }
    }
}
