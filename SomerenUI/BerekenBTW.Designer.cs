
namespace SomerenUI
{
    partial class BerekenBTW
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listViewShowBTW = new System.Windows.Forms.ListView();
            this.radioButton_Q1 = new System.Windows.Forms.RadioButton();
            this.radioButton_Q2 = new System.Windows.Forms.RadioButton();
            this.radioButton_Q3 = new System.Windows.Forms.RadioButton();
            this.radioButton_Q4 = new System.Windows.Forms.RadioButton();
            this.lbl_ShowQuarter = new System.Windows.Forms.Label();
            this.lbl_QuarterDuration = new System.Windows.Forms.Label();
            this.lbl_TotalLowBTW = new System.Windows.Forms.Label();
            this.lbl_TotalHighBTW = new System.Windows.Forms.Label();
            this.lbl_TotalBTW = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listViewShowBTW
            // 
            this.listViewShowBTW.HideSelection = false;
            this.listViewShowBTW.Location = new System.Drawing.Point(284, 28);
            this.listViewShowBTW.Name = "listViewShowBTW";
            this.listViewShowBTW.Size = new System.Drawing.Size(443, 378);
            this.listViewShowBTW.TabIndex = 0;
            this.listViewShowBTW.UseCompatibleStateImageBehavior = false;
            // 
            // radioButton_Q1
            // 
            this.radioButton_Q1.AutoSize = true;
            this.radioButton_Q1.Location = new System.Drawing.Point(84, 122);
            this.radioButton_Q1.Name = "radioButton_Q1";
            this.radioButton_Q1.Size = new System.Drawing.Size(140, 21);
            this.radioButton_Q1.TabIndex = 1;
            this.radioButton_Q1.TabStop = true;
            this.radioButton_Q1.Text = "Bereken BTW Q1";
            this.radioButton_Q1.UseVisualStyleBackColor = true;
            this.radioButton_Q1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton_Q2
            // 
            this.radioButton_Q2.AutoSize = true;
            this.radioButton_Q2.Location = new System.Drawing.Point(84, 172);
            this.radioButton_Q2.Name = "radioButton_Q2";
            this.radioButton_Q2.Size = new System.Drawing.Size(140, 21);
            this.radioButton_Q2.TabIndex = 2;
            this.radioButton_Q2.TabStop = true;
            this.radioButton_Q2.Text = "Bereken BTW Q2";
            this.radioButton_Q2.UseVisualStyleBackColor = true;
            this.radioButton_Q2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton_Q3
            // 
            this.radioButton_Q3.AutoSize = true;
            this.radioButton_Q3.Location = new System.Drawing.Point(84, 222);
            this.radioButton_Q3.Name = "radioButton_Q3";
            this.radioButton_Q3.Size = new System.Drawing.Size(140, 21);
            this.radioButton_Q3.TabIndex = 3;
            this.radioButton_Q3.TabStop = true;
            this.radioButton_Q3.Text = "Bereken BTW Q3";
            this.radioButton_Q3.UseVisualStyleBackColor = true;
            this.radioButton_Q3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // radioButton_Q4
            // 
            this.radioButton_Q4.AutoSize = true;
            this.radioButton_Q4.Location = new System.Drawing.Point(84, 272);
            this.radioButton_Q4.Name = "radioButton_Q4";
            this.radioButton_Q4.Size = new System.Drawing.Size(140, 21);
            this.radioButton_Q4.TabIndex = 4;
            this.radioButton_Q4.TabStop = true;
            this.radioButton_Q4.Text = "Bereken BTW Q4";
            this.radioButton_Q4.UseVisualStyleBackColor = true;
            this.radioButton_Q4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // lbl_ShowQuarter
            // 
            this.lbl_ShowQuarter.AutoSize = true;
            this.lbl_ShowQuarter.Location = new System.Drawing.Point(301, 42);
            this.lbl_ShowQuarter.Name = "lbl_ShowQuarter";
            this.lbl_ShowQuarter.Size = new System.Drawing.Size(46, 17);
            this.lbl_ShowQuarter.TabIndex = 5;
            this.lbl_ShowQuarter.Text = "label1";
            // 
            // lbl_QuarterDuration
            // 
            this.lbl_QuarterDuration.AutoSize = true;
            this.lbl_QuarterDuration.Location = new System.Drawing.Point(301, 124);
            this.lbl_QuarterDuration.Name = "lbl_QuarterDuration";
            this.lbl_QuarterDuration.Size = new System.Drawing.Size(46, 17);
            this.lbl_QuarterDuration.TabIndex = 6;
            this.lbl_QuarterDuration.Text = "label2";
            // 
            // lbl_TotalLowBTW
            // 
            this.lbl_TotalLowBTW.AutoSize = true;
            this.lbl_TotalLowBTW.Location = new System.Drawing.Point(301, 174);
            this.lbl_TotalLowBTW.Name = "lbl_TotalLowBTW";
            this.lbl_TotalLowBTW.Size = new System.Drawing.Size(46, 17);
            this.lbl_TotalLowBTW.TabIndex = 7;
            this.lbl_TotalLowBTW.Text = "label3";
            // 
            // lbl_TotalHighBTW
            // 
            this.lbl_TotalHighBTW.AutoSize = true;
            this.lbl_TotalHighBTW.Location = new System.Drawing.Point(301, 224);
            this.lbl_TotalHighBTW.Name = "lbl_TotalHighBTW";
            this.lbl_TotalHighBTW.Size = new System.Drawing.Size(46, 17);
            this.lbl_TotalHighBTW.TabIndex = 8;
            this.lbl_TotalHighBTW.Text = "label4";
            // 
            // lbl_TotalBTW
            // 
            this.lbl_TotalBTW.AutoSize = true;
            this.lbl_TotalBTW.Location = new System.Drawing.Point(301, 274);
            this.lbl_TotalBTW.Name = "lbl_TotalBTW";
            this.lbl_TotalBTW.Size = new System.Drawing.Size(46, 17);
            this.lbl_TotalBTW.TabIndex = 9;
            this.lbl_TotalBTW.Text = "label5";
            // 
            // BerekenBTW
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_TotalBTW);
            this.Controls.Add(this.lbl_TotalHighBTW);
            this.Controls.Add(this.lbl_TotalLowBTW);
            this.Controls.Add(this.lbl_QuarterDuration);
            this.Controls.Add(this.lbl_ShowQuarter);
            this.Controls.Add(this.radioButton_Q4);
            this.Controls.Add(this.radioButton_Q3);
            this.Controls.Add(this.radioButton_Q2);
            this.Controls.Add(this.radioButton_Q1);
            this.Controls.Add(this.listViewShowBTW);
            this.Name = "BerekenBTW";
            this.Text = "BerekenBTW";
            this.Load += new System.EventHandler(this.BerekenBTW_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listViewShowBTW;
        private System.Windows.Forms.RadioButton radioButton_Q1;
        private System.Windows.Forms.RadioButton radioButton_Q2;
        private System.Windows.Forms.RadioButton radioButton_Q3;
        private System.Windows.Forms.RadioButton radioButton_Q4;
        private System.Windows.Forms.Label lbl_ShowQuarter;
        private System.Windows.Forms.Label lbl_QuarterDuration;
        private System.Windows.Forms.Label lbl_TotalLowBTW;
        private System.Windows.Forms.Label lbl_TotalHighBTW;
        private System.Windows.Forms.Label lbl_TotalBTW;
    }
}