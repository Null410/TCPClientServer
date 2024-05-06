namespace TCPClient
{
    partial class SessionsForm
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
            this.sessions_dgv = new System.Windows.Forms.DataGridView();
            this.update_b = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.count_l = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.delete_current_b = new System.Windows.Forms.Button();
            this.delete_other_b = new System.Windows.Forms.Button();
            this.delete_selected_b = new System.Windows.Forms.Button();
            this.add_date_l = new System.Windows.Forms.Label();
            this.device_l = new System.Windows.Forms.Label();
            this.app_l = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.sessions_dgv)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // sessions_dgv
            // 
            this.sessions_dgv.AllowUserToAddRows = false;
            this.sessions_dgv.AllowUserToDeleteRows = false;
            this.sessions_dgv.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sessions_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel1.SetColumnSpan(this.sessions_dgv, 3);
            this.sessions_dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sessions_dgv.Location = new System.Drawing.Point(3, 179);
            this.sessions_dgv.Name = "sessions_dgv";
            this.sessions_dgv.ReadOnly = true;
            this.sessions_dgv.RowHeadersVisible = false;
            this.sessions_dgv.RowHeadersWidth = 51;
            this.sessions_dgv.RowTemplate.Height = 24;
            this.sessions_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.sessions_dgv.Size = new System.Drawing.Size(764, 143);
            this.sessions_dgv.StandardTab = true;
            this.sessions_dgv.TabIndex = 11;
            this.sessions_dgv.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.sessions_dgv_DataBindingComplete);
            this.sessions_dgv.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.sessions_dgv_RowPrePaint);
            this.sessions_dgv.SelectionChanged += new System.EventHandler(this.sessions_dgv_SelectionChanged);
            // 
            // update_b
            // 
            this.update_b.Dock = System.Windows.Forms.DockStyle.Fill;
            this.update_b.Location = new System.Drawing.Point(398, 143);
            this.update_b.Name = "update_b";
            this.update_b.Size = new System.Drawing.Size(369, 30);
            this.update_b.TabIndex = 12;
            this.update_b.Text = "Обновить";
            this.update_b.UseVisualStyleBackColor = true;
            this.update_b.Click += new System.EventHandler(this.update_b_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.count_l, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.update_b, 2, 5);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.delete_current_b, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.sessions_dgv, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.delete_other_b, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.delete_selected_b, 2, 8);
            this.tableLayoutPanel1.Controls.Add(this.add_date_l, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.device_l, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.app_l, 2, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(770, 389);
            this.tableLayoutPanel1.TabIndex = 13;
            // 
            // count_l
            // 
            this.count_l.AutoSize = true;
            this.count_l.Dock = System.Windows.Forms.DockStyle.Fill;
            this.count_l.Location = new System.Drawing.Point(3, 331);
            this.count_l.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.count_l.Name = "count_l";
            this.count_l.Size = new System.Drawing.Size(369, 16);
            this.count_l.TabIndex = 16;
            this.count_l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 98);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(369, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "Приложение";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Текущая сессия:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(369, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Дата создания (UTC):";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 70);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(369, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Устройство:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(3, 140);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(369, 36);
            this.label7.TabIndex = 0;
            this.label7.Text = "Другие сессии:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // delete_current_b
            // 
            this.delete_current_b.Dock = System.Windows.Forms.DockStyle.Fill;
            this.delete_current_b.Location = new System.Drawing.Point(398, 3);
            this.delete_current_b.Name = "delete_current_b";
            this.delete_current_b.Size = new System.Drawing.Size(369, 30);
            this.delete_current_b.TabIndex = 5;
            this.delete_current_b.Text = "Отключить";
            this.delete_current_b.UseVisualStyleBackColor = true;
            this.delete_current_b.Click += new System.EventHandler(this.delete_current_b_Click);
            // 
            // delete_other_b
            // 
            this.delete_other_b.Dock = System.Windows.Forms.DockStyle.Fill;
            this.delete_other_b.Location = new System.Drawing.Point(3, 356);
            this.delete_other_b.Name = "delete_other_b";
            this.delete_other_b.Size = new System.Drawing.Size(369, 30);
            this.delete_other_b.TabIndex = 13;
            this.delete_other_b.Text = "Отключить все другие сессии";
            this.delete_other_b.UseVisualStyleBackColor = true;
            // 
            // delete_selected_b
            // 
            this.delete_selected_b.Dock = System.Windows.Forms.DockStyle.Fill;
            this.delete_selected_b.Location = new System.Drawing.Point(398, 356);
            this.delete_selected_b.Name = "delete_selected_b";
            this.delete_selected_b.Size = new System.Drawing.Size(369, 30);
            this.delete_selected_b.TabIndex = 14;
            this.delete_selected_b.Text = "Отключить выбранную сессии";
            this.delete_selected_b.UseVisualStyleBackColor = true;
            this.delete_selected_b.Click += new System.EventHandler(this.delete_selected_b_Click);
            // 
            // add_date_l
            // 
            this.add_date_l.AutoSize = true;
            this.add_date_l.Dock = System.Windows.Forms.DockStyle.Fill;
            this.add_date_l.Location = new System.Drawing.Point(398, 36);
            this.add_date_l.Name = "add_date_l";
            this.add_date_l.Size = new System.Drawing.Size(369, 28);
            this.add_date_l.TabIndex = 15;
            this.add_date_l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // device_l
            // 
            this.device_l.AutoSize = true;
            this.device_l.Dock = System.Windows.Forms.DockStyle.Fill;
            this.device_l.Location = new System.Drawing.Point(398, 64);
            this.device_l.Name = "device_l";
            this.device_l.Size = new System.Drawing.Size(369, 28);
            this.device_l.TabIndex = 15;
            this.device_l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // app_l
            // 
            this.app_l.AutoSize = true;
            this.app_l.Dock = System.Windows.Forms.DockStyle.Fill;
            this.app_l.Location = new System.Drawing.Point(398, 92);
            this.app_l.Name = "app_l";
            this.app_l.Size = new System.Drawing.Size(369, 28);
            this.app_l.TabIndex = 15;
            this.app_l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SessionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 419);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "SessionsForm";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.Text = "Сессии";
            this.Load += new System.EventHandler(this.SessionsList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sessions_dgv)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView sessions_dgv;
        private System.Windows.Forms.Button update_b;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button delete_current_b;
        private System.Windows.Forms.Button delete_other_b;
        private System.Windows.Forms.Button delete_selected_b;
        private System.Windows.Forms.Label add_date_l;
        private System.Windows.Forms.Label device_l;
        private System.Windows.Forms.Label app_l;
        private System.Windows.Forms.Label count_l;
    }
}