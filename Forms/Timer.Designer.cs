namespace All_in_one_Organizer.Forms
{
    partial class Timer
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
            this.components = new System.ComponentModel.Container();
            this.label8 = new System.Windows.Forms.Label();
            this.button42 = new System.Windows.Forms.Button();
            this.button41 = new System.Windows.Forms.Button();
            this.button40 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label8.Location = new System.Drawing.Point(400, 138);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(190, 51);
            this.label8.TabIndex = 77;
            this.label8.Text = "00:00:00";
            // 
            // button42
            // 
            this.button42.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button42.Location = new System.Drawing.Point(425, 306);
            this.button42.Name = "button42";
            this.button42.Size = new System.Drawing.Size(144, 46);
            this.button42.TabIndex = 76;
            this.button42.Text = "Reset";
            this.button42.UseVisualStyleBackColor = true;
            this.button42.Click += new System.EventHandler(this.button42_Click);
            // 
            // button41
            // 
            this.button41.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button41.Location = new System.Drawing.Point(551, 235);
            this.button41.Name = "button41";
            this.button41.Size = new System.Drawing.Size(144, 46);
            this.button41.TabIndex = 75;
            this.button41.Text = "Stop";
            this.button41.UseVisualStyleBackColor = true;
            this.button41.Click += new System.EventHandler(this.button41_Click);
            // 
            // button40
            // 
            this.button40.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button40.Location = new System.Drawing.Point(299, 235);
            this.button40.Name = "button40";
            this.button40.Size = new System.Drawing.Size(144, 46);
            this.button40.TabIndex = 74;
            this.button40.Text = "Start";
            this.button40.UseVisualStyleBackColor = true;
            this.button40.Click += new System.EventHandler(this.button40_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Timer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 482);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button42);
            this.Controls.Add(this.button41);
            this.Controls.Add(this.button40);
            this.Name = "Timer";
            this.Text = "Timer";
            this.Load += new System.EventHandler(this.Timer_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button42;
        private System.Windows.Forms.Button button41;
        private System.Windows.Forms.Button button40;
        private System.Windows.Forms.Timer timer1;
    }
}