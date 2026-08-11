namespace WaWKSRemover
{
    partial class Form1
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
            this.groupBoxConnection = new System.Windows.Forms.GroupBox();
            this.BtnStatus = new System.Windows.Forms.Button();
            this.BtnAttach = new System.Windows.Forms.Button();
            this.groupBoxOptions = new System.Windows.Forms.GroupBox();
            this.BtnWarHudCleanup = new System.Windows.Forms.Button();
            this.BtnRemoveKillstreakN = new System.Windows.Forms.Button();
            this.BtnRemoveDogs = new System.Windows.Forms.Button();
            this.BtnRemoveArtillery = new System.Windows.Forms.Button();
            this.BtnRemoveRadar = new System.Windows.Forms.Button();
            this.TxtLog = new System.Windows.Forms.Label();
            this.groupBoxConnection.SuspendLayout();
            this.groupBoxOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxConnection
            // 
            this.groupBoxConnection.Controls.Add(this.BtnStatus);
            this.groupBoxConnection.Controls.Add(this.BtnAttach);
            this.groupBoxConnection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxConnection.Location = new System.Drawing.Point(16, 15);
            this.groupBoxConnection.Name = "groupBoxConnection";
            this.groupBoxConnection.Size = new System.Drawing.Size(450, 85);
            this.groupBoxConnection.TabIndex = 0;
            this.groupBoxConnection.TabStop = false;
            this.groupBoxConnection.Text = "Connection Status";
            // 
            // BtnStatus
            // 
            this.BtnStatus.Enabled = false;
            this.BtnStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnStatus.ForeColor = System.Drawing.Color.Red;
            this.BtnStatus.Location = new System.Drawing.Point(235, 28);
            this.BtnStatus.Name = "BtnStatus";
            this.BtnStatus.Size = new System.Drawing.Size(195, 40);
            this.BtnStatus.TabIndex = 1;
            this.BtnStatus.Text = "Game not found";
            this.BtnStatus.UseVisualStyleBackColor = true;
            // 
            // BtnAttach
            // 
            this.BtnAttach.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAttach.Location = new System.Drawing.Point(20, 28);
            this.BtnAttach.Name = "BtnAttach";
            this.BtnAttach.Size = new System.Drawing.Size(195, 40);
            this.BtnAttach.TabIndex = 0;
            this.BtnAttach.Text = "Attach to Game";
            this.BtnAttach.UseVisualStyleBackColor = true;
            this.BtnAttach.Click += new System.EventHandler(this.BtnAttach_Click);
            // 
            // groupBoxOptions
            // 
            this.groupBoxOptions.Controls.Add(this.BtnWarHudCleanup);
            this.groupBoxOptions.Controls.Add(this.BtnRemoveKillstreakN);
            this.groupBoxOptions.Controls.Add(this.BtnRemoveDogs);
            this.groupBoxOptions.Controls.Add(this.BtnRemoveArtillery);
            this.groupBoxOptions.Controls.Add(this.BtnRemoveRadar);
            this.groupBoxOptions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxOptions.Location = new System.Drawing.Point(16, 115);
            this.groupBoxOptions.Name = "groupBoxOptions";
            this.groupBoxOptions.Size = new System.Drawing.Size(450, 295);
            this.groupBoxOptions.TabIndex = 1;
            this.groupBoxOptions.TabStop = false;
            this.groupBoxOptions.Text = "HUD Removal Options";
            // 
            // BtnWarHudCleanup
            // 
            this.BtnWarHudCleanup.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnWarHudCleanup.Location = new System.Drawing.Point(75, 235);
            this.BtnWarHudCleanup.Name = "BtnWarHudCleanup";
            this.BtnWarHudCleanup.Size = new System.Drawing.Size(300, 42);
            this.BtnWarHudCleanup.TabIndex = 4;
            this.BtnWarHudCleanup.Text = "WAR HUD CLEAN UP";
            this.BtnWarHudCleanup.UseVisualStyleBackColor = true;
            this.BtnWarHudCleanup.Click += new System.EventHandler(this.BtnWarHudCleanup_Click);
            // 
            // BtnRemoveKillstreakN
            // 
            this.BtnRemoveKillstreakN.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRemoveKillstreakN.Location = new System.Drawing.Point(75, 185);
            this.BtnRemoveKillstreakN.Name = "BtnRemoveKillstreakN";
            this.BtnRemoveKillstreakN.Size = new System.Drawing.Size(300, 42);
            this.BtnRemoveKillstreakN.TabIndex = 3;
            this.BtnRemoveKillstreakN.Text = "Remove N-Streak";
            this.BtnRemoveKillstreakN.UseVisualStyleBackColor = true;
            this.BtnRemoveKillstreakN.Click += new System.EventHandler(this.BtnRemoveKillstreakN_Click);
            // 
            // BtnRemoveDogs
            // 
            this.BtnRemoveDogs.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRemoveDogs.Location = new System.Drawing.Point(75, 135);
            this.BtnRemoveDogs.Name = "BtnRemoveDogs";
            this.BtnRemoveDogs.Size = new System.Drawing.Size(300, 42);
            this.BtnRemoveDogs.TabIndex = 2;
            this.BtnRemoveDogs.Text = "Remove Dogs";
            this.BtnRemoveDogs.UseVisualStyleBackColor = true;
            this.BtnRemoveDogs.Click += new System.EventHandler(this.BtnRemoveDogs_Click);
            // 
            // BtnRemoveArtillery
            // 
            this.BtnRemoveArtillery.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRemoveArtillery.Location = new System.Drawing.Point(75, 85);
            this.BtnRemoveArtillery.Name = "BtnRemoveArtillery";
            this.BtnRemoveArtillery.Size = new System.Drawing.Size(300, 42);
            this.BtnRemoveArtillery.TabIndex = 1;
            this.BtnRemoveArtillery.Text = "Remove Artillery";
            this.BtnRemoveArtillery.UseVisualStyleBackColor = true;
            this.BtnRemoveArtillery.Click += new System.EventHandler(this.BtnRemoveArtillery_Click);
            // 
            // BtnRemoveRadar
            // 
            this.BtnRemoveRadar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRemoveRadar.Location = new System.Drawing.Point(75, 35);
            this.BtnRemoveRadar.Name = "BtnRemoveRadar";
            this.BtnRemoveRadar.Size = new System.Drawing.Size(300, 42);
            this.BtnRemoveRadar.TabIndex = 0;
            this.BtnRemoveRadar.Text = "Remove Radar";
            this.BtnRemoveRadar.UseVisualStyleBackColor = true;
            this.BtnRemoveRadar.Click += new System.EventHandler(this.BtnRemoveRadar_Click);
            // 
            // TxtLog
            // 
            this.TxtLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtLog.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtLog.Location = new System.Drawing.Point(16, 425);
            this.TxtLog.Name = "TxtLog";
            this.TxtLog.Size = new System.Drawing.Size(450, 32);
            this.TxtLog.TabIndex = 2;
            this.TxtLog.Text = "System initialized. Waiting to attach to CoDWaWMP.exe...";
            this.TxtLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 471);
            this.Controls.Add(this.TxtLog);
            this.Controls.Add(this.groupBoxOptions);
            this.Controls.Add(this.groupBoxConnection);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WaW Killstreak Remover";
            this.groupBoxConnection.ResumeLayout(false);
            this.groupBoxOptions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxConnection;
        private System.Windows.Forms.Button BtnAttach;
        private System.Windows.Forms.Button BtnStatus;
        private System.Windows.Forms.GroupBox groupBoxOptions;
        private System.Windows.Forms.Button BtnRemoveRadar;
        private System.Windows.Forms.Button BtnRemoveArtillery;
        private System.Windows.Forms.Button BtnRemoveDogs;
        private System.Windows.Forms.Button BtnRemoveKillstreakN;
        private System.Windows.Forms.Button BtnWarHudCleanup;
        private System.Windows.Forms.Label TxtLog;
    }
}