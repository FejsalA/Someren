using SomerenModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class BerekenBTW : Form
    {
        public BerekenBTW()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_Q1.Checked)
            {
                listViewShowBTW.Show();
                lbl_QuarterDuration.Show();
                lbl_ShowQuarter.Show();
                lbl_TotalLowBTW.Show();
                lbl_TotalHighBTW.Show();
                lbl_TotalBTW.Show();

                double btw6 = 0;
                double btw21 = 0;
                double btwTotaal = 0;

                string startDate = "2021-01-01"; 
                string endDate = "2021-03-31";

                SomerenLogic.Omzetraportage_Service omzetRaportageService = new SomerenLogic.Omzetraportage_Service();
                List<Omzetraportage> omzetRaportageList = omzetRaportageService.getInformation(startDate, endDate);

                foreach (SomerenModel.Omzetraportage o in omzetRaportageList)
                {
                    if (o.DrinkId == 1)
                    {
                        btw21 += 0.63;
                    }
                    else if (o.DrinkId == 2)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 3)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 4)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 5)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 6)
                    {
                        btw6 += 0.18;
                    }
                }
                btwTotaal = btw6 + btw21;

                lbl_ShowQuarter.Text = "Q1";
                lbl_QuarterDuration.Text = "Kwartaal loopt van: 1-1-2021 tot 31-3-2021 ";
                lbl_TotalLowBTW.Text = $"Totale afdracht BTW Laag tarief 6%: € {btw6}";
                lbl_TotalHighBTW.Text = $"Totale afdracht BTW Hoog tarief 21%: € {btw21}";
                lbl_TotalBTW.Text = $"Totale afdracht BTW: € {btwTotaal}";

                listViewShowBTW.Clear();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_Q2.Checked)
            {
                lbl_ShowQuarter.Text = "";
                lbl_QuarterDuration.Show();
                lbl_ShowQuarter.Show();
                lbl_TotalLowBTW.Show();
                lbl_TotalHighBTW.Show();
                lbl_TotalBTW.Show();
                double btw6 = 0;
                double btw21 = 0;
                double btwTotaal = 0;

                string startDate = "2021-04-01";
                string endDate = "2021-06-30";

                SomerenLogic.Omzetraportage_Service omzetRaportageService = new SomerenLogic.Omzetraportage_Service();
                List<Omzetraportage> omzetRaportageList = omzetRaportageService.getInformation(startDate, endDate);

                foreach (SomerenModel.Omzetraportage o in omzetRaportageList)
                {
                    if (o.DrinkId == 1)
                    {
                        btw21 += 0.63;
                    }
                    else if (o.DrinkId == 2)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 3)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 4)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 5)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 6)
                    {
                        btw6 += 0.18;
                    }
                }
                btwTotaal = btw6 + btw21;
                lbl_ShowQuarter.Text = "Q2";
                lbl_QuarterDuration.Text = "Kwartaal loopt van: 1-4-2021 tot 30-6-2021  ";
                lbl_TotalLowBTW.Text = $"Totale afdracht BTW Laag tarief 6%: € {btw6} ";
                lbl_TotalHighBTW.Text = $"Totale afdracht BTW Hoog tarief 21%: € {btw21} ";
                lbl_TotalBTW.Text = $"Totale afdracht BTW: € {btwTotaal}";

                listViewShowBTW.Clear();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            {
                lbl_QuarterDuration.Show();
                lbl_ShowQuarter.Show();
                lbl_TotalLowBTW.Show();
                lbl_TotalHighBTW.Show();
                lbl_TotalBTW.Show();
                double btw6 = 0;
                double btw21 = 0;
                double btwTotaal = 0;

                string startDate = "2021-07-01";
                string endDate = "2021-09-30";

                SomerenLogic.Omzetraportage_Service omzetRaportageService = new SomerenLogic.Omzetraportage_Service();
                List<Omzetraportage> omzetRaportageList = omzetRaportageService.getInformation(startDate, endDate);

                foreach (SomerenModel.Omzetraportage o in omzetRaportageList)
                {
                    if (o.DrinkId == 1)
                    {
                        btw21 += 0.63;
                    }
                    else if (o.DrinkId == 2)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 3)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 4)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 5)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 6)
                    {
                        btw6 += 0.18;
                    }
                }
                btwTotaal = btw6 + btw21;
                lbl_ShowQuarter.Text = "Q3";
                lbl_QuarterDuration.Text = "Kwartaal loopt van: 1-7-2021 tot 30-9-2021 ";
                lbl_TotalLowBTW.Text = $"Totale afdracht BTW Laag tarief 6%: € {btw6}";
                lbl_TotalHighBTW.Text = $"Totale afdracht BTW Hoog tarief 21%: € {btw21}";
                lbl_TotalBTW.Text = $"Totale afdracht BTW: € {btwTotaal}";

                listViewShowBTW.Clear();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_Q4.Checked)
            {
                lbl_QuarterDuration.Show();
                lbl_ShowQuarter.Show();
                lbl_TotalLowBTW.Show();
                lbl_TotalHighBTW.Show();
                lbl_TotalBTW.Show();
                double btw6 = 0;
                double btw21 = 0;
                double btwTotaal = 0;

                string startDate = "2021-10-01";
                string endDate = "2021-12-31";

                SomerenLogic.Omzetraportage_Service omzetRaportageService = new SomerenLogic.Omzetraportage_Service();
                List<Omzetraportage> omzetRaportageList = omzetRaportageService.getInformation(startDate, endDate);

                foreach (SomerenModel.Omzetraportage o in omzetRaportageList)
                {
                    if (o.DrinkId == 1)
                    {
                        btw21 += 0.63;
                    }
                    else if (o.DrinkId == 2)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 3)
                    {
                        btw21 += 1.05;
                    }
                    else if (o.DrinkId == 4)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 5)
                    {
                        btw6 += 0.18;
                    }
                    if (o.DrinkId == 6)
                    {
                        btw6 += 0.18;
                    }
                }
                btwTotaal = btw6 + btw21;
                lbl_ShowQuarter.Text = "Q4";
                lbl_QuarterDuration.Text = "Kwartaal loopt van: 1-10-2021 tot 31-12-2021 ";
                lbl_TotalLowBTW.Text = $"Totale afdracht BTW Laag tarief 6%: € {btw6}";
                lbl_TotalHighBTW.Text = $"Totale afdracht BTW Hoog tarief 21%: € {btw21}";
                lbl_TotalBTW.Text = $"Totale afdracht BTW: € {btwTotaal}";

                listViewShowBTW.Clear();
            }
        }

        private void BerekenBTW_Load(object sender, EventArgs e)
        {
            radioButton_Q1.Checked = true;
        }
    }
}
