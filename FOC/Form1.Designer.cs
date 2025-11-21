
namespace FOC
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Pole = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.Voltage = new System.Windows.Forms.TextBox();
            this.Rs = new System.Windows.Forms.TextBox();
            this.Ls = new System.Windows.Forms.TextBox();
            this.BEmf = new System.Windows.Forms.TextBox();
            this.Inertia = new System.Windows.Forms.TextBox();
            this.Friction = new System.Windows.Forms.TextBox();
            this.Cale = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.CurrentKp = new System.Windows.Forms.TextBox();
            this.CurrentKi = new System.Windows.Forms.TextBox();
            this.SpeedKp = new System.Windows.Forms.TextBox();
            this.SpeedKi = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.BW = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.Shunt = new System.Windows.Forms.TextBox();
            this.Gain = new System.Windows.Forms.TextBox();
            this.Type = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.CurrentKpDiv = new System.Windows.Forms.TextBox();
            this.CurrentKiDiv = new System.Windows.Forms.TextBox();
            this.SpeedKpDiv = new System.Windows.Forms.TextBox();
            this.SpeedKiDiv = new System.Windows.Forms.TextBox();
            this.CurrentF = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.SpeedF = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "极对数";
            // 
            // Pole
            // 
            this.Pole.Location = new System.Drawing.Point(107, 9);
            this.Pole.Name = "Pole";
            this.Pole.Size = new System.Drawing.Size(100, 21);
            this.Pole.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(12, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "额定电压";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(12, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "电阻";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(12, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 21);
            this.label4.TabIndex = 4;
            this.label4.Text = "电感";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(12, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 21);
            this.label5.TabIndex = 5;
            this.label5.Text = "反电动势";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(12, 154);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 21);
            this.label6.TabIndex = 6;
            this.label6.Text = "转动惯量";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(12, 183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 21);
            this.label7.TabIndex = 7;
            this.label7.Text = "摩擦系数";
            // 
            // Voltage
            // 
            this.Voltage.Location = new System.Drawing.Point(107, 38);
            this.Voltage.Name = "Voltage";
            this.Voltage.Size = new System.Drawing.Size(100, 21);
            this.Voltage.TabIndex = 8;
            // 
            // Rs
            // 
            this.Rs.Location = new System.Drawing.Point(107, 67);
            this.Rs.Name = "Rs";
            this.Rs.Size = new System.Drawing.Size(100, 21);
            this.Rs.TabIndex = 9;
            // 
            // Ls
            // 
            this.Ls.Location = new System.Drawing.Point(107, 96);
            this.Ls.Name = "Ls";
            this.Ls.Size = new System.Drawing.Size(100, 21);
            this.Ls.TabIndex = 10;
            // 
            // BEmf
            // 
            this.BEmf.Location = new System.Drawing.Point(107, 125);
            this.BEmf.Name = "BEmf";
            this.BEmf.Size = new System.Drawing.Size(100, 21);
            this.BEmf.TabIndex = 11;
            // 
            // Inertia
            // 
            this.Inertia.Location = new System.Drawing.Point(107, 154);
            this.Inertia.Name = "Inertia";
            this.Inertia.Size = new System.Drawing.Size(100, 21);
            this.Inertia.TabIndex = 12;
            // 
            // Friction
            // 
            this.Friction.Location = new System.Drawing.Point(107, 183);
            this.Friction.Name = "Friction";
            this.Friction.Size = new System.Drawing.Size(100, 21);
            this.Friction.TabIndex = 13;
            // 
            // Cale
            // 
            this.Cale.Location = new System.Drawing.Point(339, 244);
            this.Cale.Name = "Cale";
            this.Cale.Size = new System.Drawing.Size(100, 23);
            this.Cale.TabIndex = 14;
            this.Cale.Text = "计算";
            this.Cale.UseVisualStyleBackColor = true;
            this.Cale.Click += new System.EventHandler(this.Cale_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(11, 369);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 21);
            this.label8.TabIndex = 15;
            this.label8.Text = "电流环Kp";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(11, 398);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 21);
            this.label9.TabIndex = 16;
            this.label9.Text = "电流环Ki";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(237, 369);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(95, 21);
            this.label10.TabIndex = 17;
            this.label10.Text = "速度环Kp";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.Location = new System.Drawing.Point(237, 398);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(95, 21);
            this.label11.TabIndex = 18;
            this.label11.Text = "速度环Ki";
            // 
            // CurrentKp
            // 
            this.CurrentKp.Location = new System.Drawing.Point(106, 369);
            this.CurrentKp.Name = "CurrentKp";
            this.CurrentKp.Size = new System.Drawing.Size(51, 21);
            this.CurrentKp.TabIndex = 19;
            // 
            // CurrentKi
            // 
            this.CurrentKi.Location = new System.Drawing.Point(106, 396);
            this.CurrentKi.Name = "CurrentKi";
            this.CurrentKi.Size = new System.Drawing.Size(51, 21);
            this.CurrentKi.TabIndex = 20;
            // 
            // SpeedKp
            // 
            this.SpeedKp.Location = new System.Drawing.Point(338, 369);
            this.SpeedKp.Name = "SpeedKp";
            this.SpeedKp.Size = new System.Drawing.Size(51, 21);
            this.SpeedKp.TabIndex = 21;
            // 
            // SpeedKi
            // 
            this.SpeedKi.Location = new System.Drawing.Point(338, 396);
            this.SpeedKi.Name = "SpeedKi";
            this.SpeedKi.Size = new System.Drawing.Size(51, 21);
            this.SpeedKi.TabIndex = 22;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.Location = new System.Drawing.Point(12, 212);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(94, 21);
            this.label12.TabIndex = 23;
            this.label12.Text = "截至频率";
            // 
            // BW
            // 
            this.BW.Location = new System.Drawing.Point(107, 212);
            this.BW.Name = "BW";
            this.BW.Size = new System.Drawing.Size(100, 21);
            this.BW.TabIndex = 24;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label13.Location = new System.Drawing.Point(12, 241);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(94, 21);
            this.label13.TabIndex = 26;
            this.label13.Text = "采样电阻";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.Location = new System.Drawing.Point(12, 270);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 21);
            this.label14.TabIndex = 27;
            this.label14.Text = "放大倍数";
            // 
            // Shunt
            // 
            this.Shunt.Location = new System.Drawing.Point(107, 241);
            this.Shunt.Name = "Shunt";
            this.Shunt.Size = new System.Drawing.Size(100, 21);
            this.Shunt.TabIndex = 28;
            // 
            // Gain
            // 
            this.Gain.Location = new System.Drawing.Point(107, 270);
            this.Gain.Name = "Gain";
            this.Gain.Size = new System.Drawing.Size(100, 21);
            this.Gain.TabIndex = 29;
            // 
            // Type
            // 
            this.Type.FormattingEnabled = true;
            this.Type.Items.AddRange(new object[] {
            "CRA-30-40",
            "CRA-40-52",
            "CRA-50-60",
            "CRA-50-70",
            "CRA-60-70",
            "CRA-60-80",
            "CRA-70-80",
            "CRA-70-90",
            "CRA-80-97",
            "CRA-80-110",
            "CRA-100-120",
            "CRA-100-142",
            "CRA-110-145",
            "CRA-110-170",
            "PG-80-88",
            "PG-100-105",
            "LS-110-170"});
            this.Type.Location = new System.Drawing.Point(339, 10);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(100, 20);
            this.Type.TabIndex = 30;
            this.Type.SelectedIndexChanged += new System.EventHandler(this.Type_SelectedIndexChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(280, 13);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 12);
            this.label15.TabIndex = 31;
            this.label15.Text = "电机型号";
            // 
            // CurrentKpDiv
            // 
            this.CurrentKpDiv.Location = new System.Drawing.Point(163, 369);
            this.CurrentKpDiv.Name = "CurrentKpDiv";
            this.CurrentKpDiv.Size = new System.Drawing.Size(43, 21);
            this.CurrentKpDiv.TabIndex = 32;
            // 
            // CurrentKiDiv
            // 
            this.CurrentKiDiv.Location = new System.Drawing.Point(163, 396);
            this.CurrentKiDiv.Name = "CurrentKiDiv";
            this.CurrentKiDiv.Size = new System.Drawing.Size(43, 21);
            this.CurrentKiDiv.TabIndex = 33;
            // 
            // SpeedKpDiv
            // 
            this.SpeedKpDiv.Location = new System.Drawing.Point(395, 369);
            this.SpeedKpDiv.Name = "SpeedKpDiv";
            this.SpeedKpDiv.Size = new System.Drawing.Size(43, 21);
            this.SpeedKpDiv.TabIndex = 34;
            // 
            // SpeedKiDiv
            // 
            this.SpeedKiDiv.Location = new System.Drawing.Point(395, 396);
            this.SpeedKiDiv.Name = "SpeedKiDiv";
            this.SpeedKiDiv.Size = new System.Drawing.Size(43, 21);
            this.SpeedKiDiv.TabIndex = 35;
            // 
            // CurrentF
            // 
            this.CurrentF.Location = new System.Drawing.Point(107, 299);
            this.CurrentF.Name = "CurrentF";
            this.CurrentF.Size = new System.Drawing.Size(100, 21);
            this.CurrentF.TabIndex = 40;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.Location = new System.Drawing.Point(12, 328);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(94, 21);
            this.label16.TabIndex = 39;
            this.label16.Text = "速度频率";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.Location = new System.Drawing.Point(12, 299);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(94, 21);
            this.label17.TabIndex = 38;
            this.label17.Text = "电流频率";
            // 
            // SpeedF
            // 
            this.SpeedF.Location = new System.Drawing.Point(106, 328);
            this.SpeedF.Name = "SpeedF";
            this.SpeedF.Size = new System.Drawing.Size(100, 21);
            this.SpeedF.TabIndex = 41;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(447, 452);
            this.Controls.Add(this.SpeedF);
            this.Controls.Add(this.CurrentF);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.SpeedKiDiv);
            this.Controls.Add(this.SpeedKpDiv);
            this.Controls.Add(this.CurrentKiDiv);
            this.Controls.Add(this.CurrentKpDiv);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.Gain);
            this.Controls.Add(this.Shunt);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.BW);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.SpeedKi);
            this.Controls.Add(this.SpeedKp);
            this.Controls.Add(this.CurrentKi);
            this.Controls.Add(this.CurrentKp);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Cale);
            this.Controls.Add(this.Friction);
            this.Controls.Add(this.Inertia);
            this.Controls.Add(this.BEmf);
            this.Controls.Add(this.Ls);
            this.Controls.Add(this.Rs);
            this.Controls.Add(this.Voltage);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Pole);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Ti5电机PID参数测试";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Pole;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Voltage;
        private System.Windows.Forms.TextBox Rs;
        private System.Windows.Forms.TextBox Ls;
        private System.Windows.Forms.TextBox BEmf;
        private System.Windows.Forms.TextBox Inertia;
        private System.Windows.Forms.TextBox Friction;
        private System.Windows.Forms.Button Cale;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox CurrentKp;
        private System.Windows.Forms.TextBox CurrentKi;
        private System.Windows.Forms.TextBox SpeedKp;
        private System.Windows.Forms.TextBox SpeedKi;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox BW;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox Shunt;
        private System.Windows.Forms.TextBox Gain;
        private System.Windows.Forms.ComboBox Type;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox CurrentKpDiv;
        private System.Windows.Forms.TextBox CurrentKiDiv;
        private System.Windows.Forms.TextBox SpeedKpDiv;
        private System.Windows.Forms.TextBox SpeedKiDiv;
        private System.Windows.Forms.TextBox CurrentF;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox SpeedF;
    }
}

