using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class CaseTransistors
        {
            public string transType { get; set; }
            public string transName { get; set; }
            public string transModelName { get; set; }

            private transPrefixName[] Prefixs;
            private CaseTransistors[] transistors;
            public int Length;
            public int ErrorKod;

            public CaseTransistors(int size, string type, string tname, string modelName)
            {
                transistors = new CaseTransistors[size];
                Length = size;
                setPrefixName();
                transType = type;
                transName = tname;
                transModelName = modelName;
            }

            struct transPrefixName
            {
                public string PrefixName;
                public string PrefixText;
            }

            void setPrefixName()
            {
                Prefixs = new transPrefixName[14];
                Prefixs[0].PrefixName = "AC"; Prefixs[0].PrefixText = "Germanium small-signal AF transistor AC126";
                Prefixs[1].PrefixName = "AD"; Prefixs[1].PrefixText = "Germanium AF power transistor AD133";
                Prefixs[2].PrefixName = "AF"; Prefixs[2].PrefixText = "Germanium small-signal RF transistor AF117";
                Prefixs[3].PrefixName = "AL"; Prefixs[3].PrefixText = "Germanium RF power transistor ALZ10";
                Prefixs[4].PrefixName = "AS"; Prefixs[4].PrefixText = "Germanium switching transistor ASY28";
                Prefixs[5].PrefixName = "AU"; Prefixs[5].PrefixText = "Germanium power switching transistor AU103";
                Prefixs[6].PrefixName = "BC"; Prefixs[6].PrefixText = "Silicon, small signal transistor BC548B";
                Prefixs[7].PrefixName = "BD"; Prefixs[7].PrefixText = "Silicon, power transistor BD139";
                Prefixs[8].PrefixName = "BF"; Prefixs[8].PrefixText = "Silicon, RF (high frequency) BJT or FET BF245";
                Prefixs[9].PrefixName = "BS"; Prefixs[9].PrefixText = "Silicon, switching transistor (BJT or MOSFET) BS170";
                Prefixs[10].PrefixName = "BL"; Prefixs[10].PrefixText = "Silicon, high frequency, high power (for transmitters) BLW34";
                Prefixs[11].PrefixName = "BU"; Prefixs[11].PrefixText = "Silicon, high voltage (for CRT horizontal deflection circuits) BU508";
                Prefixs[12].PrefixName = "CF"; Prefixs[12].PrefixText = "Gallium Arsenide small-signal Microwave transistor(MESFET) CF300";
                Prefixs[13].PrefixName = "CL"; Prefixs[13].PrefixText = "Gallium Arsenide Microwave power transistor (FET) CLY10";
            }

            bool OkPrefixName(string prefix)
            {
                foreach (var p in Prefixs)
                {
                    if (p.PrefixName == prefix) return true;
                }
                return false;
            }

            bool OkIndex(int i) => i >= 0 && i < Length;

            public CaseTransistors this[int index]
            {
                get
                {
                    if (OkIndex(index))
                    {
                        ErrorKod = 0;
                        return transistors[index];
                    }
                    else
                    {
                        ErrorKod = 1;
                        return null;
                    }
                }
                set
                {
                    if (!OkIndex(index))
                    {
                        ErrorKod = 1;
                        return;
                    }
                    if (!OkPrefixName(value.transName.Substring(0, 2)))
                    {
                        ErrorKod = 2;
                        return;
                    }
                    transistors[index] = value;
                    ErrorKod = 0;
                }
            }

            public override string ToString()
            {
                return $"Транзистор {transName} Тип-{transType} Модель-{transModelName}";
            }
        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            {
                CaseTransistors MyTr = new CaseTransistors(7, "Bipolar", "AC126", "EbbersMoll");

                CaseTransistors[] transistors = new CaseTransistors[]
                {
                new CaseTransistors(1, "Field-effect", "AC126", "Gummel-Poon"),
                new CaseTransistors(1, "Field-effect", "AD133", "Gummel-Poon"),
                new CaseTransistors(1, "Schottky", "BD139", "Gummel-Poon"),
                new CaseTransistors(1, "Avalanche", "OO117", "EbbersMoll"),
                new CaseTransistors(1, "Darlington", "BLW34", "EbbersMoll"),
                new CaseTransistors(1, "Photo", "BU508", "EbbersMoll"),
                new CaseTransistors(1, "Bipolar", "CLY10", "EbbersMoll")
                };

                string sMessage = "";

                for (int i = 0; i < transistors.Length; i++)
                {
                    MyTr[i] = transistors[i];
                    if (MyTr.ErrorKod > 0)
                        sMessage += $"\n{i + 1} Транзистор не додано {transistors[i].transName} код помилки - {MyTr.ErrorKod}";
                    else
                        sMessage += $"\n{i + 1} Транзистор додано {transistors[i].transName}";
                }

                label1.Text = sMessage;

                // Виводимо інформацію про додані транзистори
                sMessage = "";
                for (int i = 0; i < MyTr.Length; i++)
                {
                    if (MyTr[i] != null)
                        sMessage += "\n" + MyTr[i].ToString();
                }
                label2.Text = sMessage;
            }
        }
    }
}
