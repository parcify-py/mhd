namespace MHDollololo;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        figo = new System.Windows.Forms.ComboBox();
        zastavka = new System.Windows.Forms.ComboBox();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        datagrid = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)datagrid).BeginInit();
        SuspendLayout();
        // 
        // figo
        // 
        figo.FormattingEnabled = true;
        figo.Location = new System.Drawing.Point(162, 93);
        figo.Name = "figo";
        figo.Size = new System.Drawing.Size(315, 23);
        figo.TabIndex = 0;
        // 
        // zastavka
        // 
        zastavka.DisplayMember = "Nazev";
        zastavka.FormattingEnabled = true;
        zastavka.Location = new System.Drawing.Point(164, 147);
        zastavka.Name = "zastavka";
        zastavka.Size = new System.Drawing.Size(315, 23);
        zastavka.TabIndex = 1;
        zastavka.ValueMember = "id";
        zastavka.SelectedIndexChanged += zastavka_SelectedIndexChanged_1;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)238));
        label1.Location = new System.Drawing.Point(23, 82);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(79, 26);
        label1.TabIndex = 2;
        label1.Text = "Linka";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)238));
        label2.Location = new System.Drawing.Point(23, 136);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(124, 26);
        label2.TabIndex = 3;
        label2.Text = "Zastavka";
        // 
        // datagrid
        // 
        datagrid.Location = new System.Drawing.Point(53, 235);
        datagrid.Name = "datagrid";
        datagrid.Size = new System.Drawing.Size(447, 195);
        datagrid.TabIndex = 4;
        datagrid.CellContentClick += datagrid_CellContentClick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(datagrid);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(zastavka);
        Controls.Add(figo);
        Text = "Form1";
        Load += Form1_Load_1;
        ((System.ComponentModel.ISupportInitialize)datagrid).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridView datagrid;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox figo;
    private System.Windows.Forms.ComboBox zastavka;
    private System.Windows.Forms.Label label1;

    #endregion
}