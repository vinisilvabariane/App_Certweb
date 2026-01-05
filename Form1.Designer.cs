namespace certweb;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        panel1 = new Panel();
        panel2 = new Panel();
        button2 = new Button();
        btnPaninel = new Button();
        pictureBox1 = new PictureBox();
        button1 = new Button();
        button3 = new Button();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(127, 27, 166);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(997, 15);
        panel1.TabIndex = 0;
        panel1.Paint += panel1_Paint;
        // 
        // panel2
        // 
        panel2.BackColor = Color.FromArgb(17, 17, 17);
        panel2.Controls.Add(button3);
        panel2.Controls.Add(button1);
        panel2.Controls.Add(button2);
        panel2.Controls.Add(btnPaninel);
        panel2.Dock = DockStyle.Left;
        panel2.Location = new Point(0, 15);
        panel2.Name = "panel2";
        panel2.Size = new Size(211, 666);
        panel2.TabIndex = 1;
        panel2.Paint += panel2_Paint;
        // 
        // button2
        // 
        button2.FlatStyle = FlatStyle.Popup;
        button2.ForeColor = SystemColors.ControlLightLight;
        button2.Location = new Point(44, 191);
        button2.Name = "button2";
        button2.Size = new Size(122, 55);
        button2.TabIndex = 1;
        button2.Text = "button2";
        button2.UseVisualStyleBackColor = true;
        // 
        // btnPaninel
        // 
        btnPaninel.BackColor = Color.FromArgb(17, 17, 17);
        btnPaninel.Cursor = Cursors.Hand;
        btnPaninel.FlatAppearance.BorderSize = 9;
        btnPaninel.FlatStyle = FlatStyle.Popup;
        btnPaninel.ForeColor = SystemColors.ControlLightLight;
        btnPaninel.Location = new Point(44, 75);
        btnPaninel.Name = "btnPaninel";
        btnPaninel.Size = new Size(122, 55);
        btnPaninel.TabIndex = 0;
        btnPaninel.Text = "Painel";
        btnPaninel.UseVisualStyleBackColor = false;
        btnPaninel.Click += button1_Click_1;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
        pictureBox1.Location = new Point(217, 21);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(134, 124);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 2;
        pictureBox1.TabStop = false;
        pictureBox1.Click += pictureBox1_Click;
        // 
        // button1
        // 
        button1.FlatStyle = FlatStyle.Popup;
        button1.ForeColor = SystemColors.ControlLightLight;
        button1.Location = new Point(44, 317);
        button1.Name = "button1";
        button1.Size = new Size(122, 55);
        button1.TabIndex = 2;
        button1.Text = "button1";
        button1.UseVisualStyleBackColor = true;
        // 
        // button3
        // 
        button3.FlatStyle = FlatStyle.Popup;
        button3.ForeColor = SystemColors.ControlLightLight;
        button3.Location = new Point(44, 448);
        button3.Name = "button3";
        button3.Size = new Size(122, 55);
        button3.TabIndex = 3;
        button3.Text = "button3";
        button3.UseVisualStyleBackColor = true;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        ClientSize = new Size(997, 681);
        Controls.Add(pictureBox1);
        Controls.Add(panel2);
        Controls.Add(panel1);
        FormBorderStyle = FormBorderStyle.None;
        Name = "Form1";
        Text = "Form1";
        Load += Form1_Load;
        panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel panel1;
    private Panel panel2;
    private PictureBox pictureBox1;
    private Button button2;
    private Button btnPaninel;
    private Button button3;
    private Button button1;
}
