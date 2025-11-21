using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FOC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Type.Text = "CRATI5-30-40";
            //Pole.Text = "10";
            //Voltage.Text = "48";
            //Rs.Text = "0.37";
            //Ls.Text = "0.111";
            //BEmf.Text = "6.0";
            //Inertia.Text = "0.919";
            //Friction.Text = "5.742";
            //BW.Text = "6000";
            //Shunt.Text = "0.001";
            //Gain.Text = "10";
            //CurrentF.Text = "20000";
            //SpeedF.Text = "0.5";
            //CurrentKpDiv.Text = "4096";
            //CurrentKiDiv.Text = "16384";
        }

        private void Cale_Click(object sender, EventArgs e)
        {

            Int32 D_Pole = Convert.ToInt32(Pole.Text);
            Int32 D_Voltage = Convert.ToInt32(Voltage.Text);
            Double D_Rs = Convert.ToDouble(Rs.Text);
            Double D_Ls = Convert.ToDouble(Ls.Text);
            Double D_BEmf = Convert.ToDouble(BEmf.Text);
            Double D_Inertia = Convert.ToDouble(Inertia.Text);
            Double D_Friction = Convert.ToDouble(Friction.Text);
            Double D_BW = Convert.ToDouble(BW.Text);
            Double D_Shunt = Convert.ToDouble(Shunt.Text);
            Double D_Gain = Convert.ToDouble(Gain.Text);

            Double D_CurrentFreq = Convert.ToDouble(CurrentF.Text);
            Double D_SpeedFreq = Convert.ToDouble(SpeedF.Text);

            Double D_CurrentKpDiv = Convert.ToDouble(CurrentKpDiv.Text);
            Double D_CurrentKiDiv = Convert.ToDouble(CurrentKiDiv.Text);


            Double AB = Convert.ToDouble(D_Voltage) * (D_Shunt) * D_Gain / (3.3);
            Double CurrentKpp = (int)(D_Ls * 0.001 * D_BW / AB * D_CurrentKpDiv);
            Double CurrentKii = (int)(D_Rs * D_BW / D_CurrentFreq / AB * D_CurrentKiDiv);

            CurrentKp.Text = Convert.ToString(CurrentKpp);
            CurrentKi.Text = Convert.ToString(CurrentKii);

            Double T_mech = D_Inertia / D_Friction;
            Double F_b_asr = 0.5 / T_mech * 30;
            Double K_t = 1.5 * 0.81649658 * 60 * D_BEmf / 1000 / 2 / 3.141592653;
            Double K = 65536 * D_Shunt * D_Gain / 3.3 / K_t;
            Double SpeedFreq = 0.5;

            Double SpeedKpp = (int)(D_Inertia / 1000000 * K * 2 * 3.141592653 * F_b_asr * D_Pole / 10 * 1024);
            Double SpeedKii = (int)(D_Inertia / 1000000 * K * 2 * 3.141592653 * F_b_asr * D_Pole / 10 * SpeedFreq / T_mech / 1000 * 16384);

            SpeedKp.Text = Convert.ToString(SpeedKpp);
            SpeedKi.Text = Convert.ToString(SpeedKii);
        }

        private void Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Type.Text == "CRA-30-40")
            {
                Pole.Text = "10";
                Voltage.Text = "48";
                Rs.Text = "0.26";
                Ls.Text = "0.143";
                BEmf.Text = "7.0";
                Inertia.Text = "0.008";
                Friction.Text = "1.503";
                BW.Text = "6000";
                Shunt.Text = "0.007";
                Gain.Text = "10";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else if (Type.Text == "CRA-40-52")
            {
                Pole.Text = "12";
                Voltage.Text = "48";
                Rs.Text = "0.26";
                Ls.Text = "0.143";
                BEmf.Text = "7.0";
                Inertia.Text = "0.008";
                Friction.Text = "1.503";
                BW.Text = "6000";
                Shunt.Text = "0.007";
                Gain.Text = "10";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else if (Type.Text == "CRA-50-60")
            {
                Pole.Text = "10";
                Voltage.Text = "48";
                Rs.Text = "0.37";
                Ls.Text = "0.111";
                BEmf.Text = "6.0";
                Inertia.Text = "0.919";
                Friction.Text = "5.742";
                BW.Text = "6000";
                Shunt.Text = "0.010";
                Gain.Text = "10";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else if (Type.Text == "CRA-60-80")
            {
                Pole.Text = "10";
                Voltage.Text = "48";
                Rs.Text = "0.28";
                Ls.Text = "0.141";
                BEmf.Text = "7.5";
                Inertia.Text = "2.088";
                Friction.Text = "10.234";
                BW.Text = "6000";
                Shunt.Text = "0.007";
                Gain.Text = "10";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else if (Type.Text == "CRA-100-120")
            {
                Pole.Text = "10";
                Voltage.Text = "48";
                Rs.Text = "0.10";
                Ls.Text = "0.177";
                BEmf.Text = "12.3";
                Inertia.Text = "341.368";
                Friction.Text = "59.307";
                BW.Text = "6000";
                Shunt.Text = "0.001";
                Gain.Text = "20";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else if (Type.Text == "PG-100-105")
            {
                Pole.Text = "10";
                Voltage.Text = "48";
                Rs.Text = "0.26";
                Ls.Text = "0.143";
                BEmf.Text = "7.0";
                Inertia.Text = "0.008";
                Friction.Text = "1.503";
                BW.Text = "6000";
                Shunt.Text = "0.001";
                Gain.Text = "10";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else if (Type.Text == "LS-110-170")
            {
                Pole.Text = "10";
                Voltage.Text = "48";
                Rs.Text = "0.10";
                Ls.Text = "0.131";
                BEmf.Text = "7.8";
                Inertia.Text = "20.98";
                Friction.Text = "30.727";
                BW.Text = "6000";
                Shunt.Text = "0.001";
                Gain.Text = "10";
                CurrentF.Text = "20000";
                SpeedF.Text = "0.5";
                CurrentKpDiv.Text = "4096";
                CurrentKiDiv.Text = "16384";
            }
            else
            {
                Pole.Text = "1";
                Voltage.Text = "1";
                Rs.Text = "1";
                Ls.Text = "1";
                BEmf.Text = "1";
                Inertia.Text = "1";
                Friction.Text = "1";
                BW.Text = "1";
                Shunt.Text = "1";
                Gain.Text = "1";
                CurrentF.Text = "1";
                SpeedF.Text = "1";
                CurrentKpDiv.Text = "1";
                CurrentKiDiv.Text = "1";
            }
        }
    }
}
