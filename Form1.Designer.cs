using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace Variant3_Shchegol
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label labelTitle;
        private Label labelN;
        private TextBox textBoxN;
        private Button buttonCreate;
        private Button buttonStart;
        private Button buttonStop;
        private Label labelHint;
        private Label labelStatus;
        private Panel workPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelN = new Label();
            textBoxN = new TextBox();
            buttonCreate = new Button();
            buttonStart = new Button();
            buttonStop = new Button();
            labelHint = new Label();
            labelStatus = new Label();
            workPanel = new Panel();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitle.ForeColor = Color.FromArgb(32, 32, 32);
            labelTitle.Location = new Point(21, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(760, 35);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Варіант 3. Зміна кольору частин робочої області в окремих потоках";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelN
            // 
            labelN.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelN.Location = new Point(28, 72);
            labelN.Name = "labelN";
            labelN.Size = new Size(98, 28);
            labelN.TabIndex = 1;
            labelN.Text = "Кількість N:";
            labelN.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBoxN
            // 
            textBoxN.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxN.Location = new Point(132, 72);
            textBoxN.Name = "textBoxN";
            textBoxN.Size = new Size(70, 30);
            textBoxN.TabIndex = 2;
            textBoxN.Text = "5";
            // 
            // buttonCreate
            // 
            buttonCreate.BackColor = Color.FromArgb(52, 152, 219);
            buttonCreate.FlatStyle = FlatStyle.Flat;
            buttonCreate.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonCreate.ForeColor = Color.White;
            buttonCreate.Location = new Point(226, 68);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(120, 38);
            buttonCreate.TabIndex = 3;
            buttonCreate.Text = "Створити";
            buttonCreate.UseVisualStyleBackColor = false;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = Color.FromArgb(46, 204, 113);
            buttonStart.FlatStyle = FlatStyle.Flat;
            buttonStart.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonStart.ForeColor = Color.White;
            buttonStart.Location = new Point(362, 68);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(120, 38);
            buttonStart.TabIndex = 4;
            buttonStart.Text = "Запустити";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonStop
            // 
            buttonStop.BackColor = Color.FromArgb(231, 76, 60);
            buttonStop.FlatStyle = FlatStyle.Flat;
            buttonStop.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            buttonStop.ForeColor = Color.White;
            buttonStop.Location = new Point(498, 68);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(120, 38);
            buttonStop.TabIndex = 5;
            buttonStop.Text = "Зупинити";
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += buttonStop_Click;
            // 
            // labelHint
            // 
            labelHint.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            labelHint.ForeColor = Color.DimGray;
            labelHint.Location = new Point(28, 116);
            labelHint.Name = "labelHint";
            labelHint.Size = new Size(730, 24);
            labelHint.TabIndex = 6;
            labelHint.Text = "Натискання на окрему частину збільшує інтервал зміни кольору саме для цієї частини.";
            // 
            // labelStatus
            // 
            labelStatus.BorderStyle = BorderStyle.FixedSingle;
            labelStatus.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            labelStatus.Location = new Point(28, 147);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(730, 30);
            labelStatus.TabIndex = 7;
            labelStatus.Text = "Введіть значення N та натисніть «Створити».";
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // workPanel
            // 
            workPanel.BackColor = Color.WhiteSmoke;
            workPanel.BorderStyle = BorderStyle.FixedSingle;
            workPanel.Location = new Point(28, 192);
            workPanel.Name = "workPanel";
            workPanel.Size = new Size(730, 260);
            workPanel.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(790, 475);
            Controls.Add(workPanel);
            Controls.Add(labelStatus);
            Controls.Add(labelHint);
            Controls.Add(buttonStop);
            Controls.Add(buttonStart);
            Controls.Add(buttonCreate);
            Controls.Add(textBoxN);
            Controls.Add(labelN);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Variant 3";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}