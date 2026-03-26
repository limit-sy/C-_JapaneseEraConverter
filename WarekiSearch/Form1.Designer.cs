namespace WarekiSearch
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            seirekiInput = new TextBox();
            warekiLabel = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(183, 33);
            button1.Name = "button1";
            button1.Size = new Size(94, 38);
            button1.TabIndex = 1;
            button1.Text = "変換";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // seirekiInput
            // 
            seirekiInput.Location = new Point(35, 39);
            seirekiInput.Name = "seirekiInput";
            seirekiInput.Size = new Size(125, 27);
            seirekiInput.TabIndex = 0;
            // 
            // warekiLabel
            // 
            warekiLabel.AutoSize = true;
            warekiLabel.Location = new Point(301, 42);
            warekiLabel.Name = "warekiLabel";
            warekiLabel.Size = new Size(39, 20);
            warekiLabel.TabIndex = 2;
            warekiLabel.Text = "和暦";
            warekiLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 126);
            Controls.Add(warekiLabel);
            Controls.Add(button1);
            Controls.Add(seirekiInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox seirekiInput;
        private Button button1;
        private Label warekiLabel;
    }
}
