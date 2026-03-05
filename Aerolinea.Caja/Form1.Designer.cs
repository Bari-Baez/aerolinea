namespace Aerolinea.Caja
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblPasajero = new Label();
            txtPasajero = new TextBox();
            lblDocumento = new Label();
            txtDocumento = new TextBox();
            lblMonto = new Label();
            numMonto = new NumericUpDown();
            btnVender = new Button();
            btnSync = new Button();
            gridVentas = new DataGridView();
            lblTitulo = new Label();
            cboVuelos = new ComboBox();
            NumeroAsientos = new Label();
            cboAsiento = new ComboBox();
            btnCorte = new Button();
            ((System.ComponentModel.ISupportInitialize)numMonto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridVentas).BeginInit();
            SuspendLayout();
            // 
            // lblPasajero
            // 
            lblPasajero.AutoSize = true;
            lblPasajero.Location = new Point(35, 60);
            lblPasajero.Name = "lblPasajero";
            lblPasajero.Size = new Size(101, 15);
            lblPasajero.TabIndex = 1;
            lblPasajero.Text = "Nombre Pasajero:";
            // 
            // txtPasajero
            // 
            txtPasajero.Location = new Point(35, 80);
            txtPasajero.Name = "txtPasajero";
            txtPasajero.Size = new Size(180, 23);
            txtPasajero.TabIndex = 2;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(230, 60);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(110, 15);
            lblDocumento.TabIndex = 3;
            lblDocumento.Text = "Pasaporte / Cédula:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(230, 80);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(150, 23);
            txtDocumento.TabIndex = 4;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(400, 60);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(70, 15);
            lblMonto.TabIndex = 5;
            lblMonto.Text = "Precio Base:";
            // 
            // numMonto
            // 
            numMonto.Location = new Point(400, 80);
            numMonto.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMonto.Name = "numMonto";
            numMonto.Size = new Size(100, 23);
            numMonto.TabIndex = 6;
            // 
            // btnVender
            // 
            btnVender.BackColor = Color.ForestGreen;
            btnVender.ForeColor = Color.White;
            btnVender.Location = new Point(35, 130);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(150, 40);
            btnVender.TabIndex = 7;
            btnVender.Text = "REGISTRAR VENTA";
            btnVender.UseVisualStyleBackColor = false;
            btnVender.Click += btnVender_Click;
            // 
            // btnSync
            // 
            btnSync.BackColor = Color.RoyalBlue;
            btnSync.ForeColor = Color.White;
            btnSync.Location = new Point(200, 130);
            btnSync.Name = "btnSync";
            btnSync.Size = new Size(180, 40);
            btnSync.TabIndex = 8;
            btnSync.Text = "SINCRONIZAR CON NUBE";
            btnSync.UseVisualStyleBackColor = false;
            btnSync.Click += btnSync_Click;
            // 
            // gridVentas
            // 
            gridVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridVentas.Location = new Point(35, 190);
            gridVentas.Name = "gridVentas";
            gridVentas.Size = new Size(600, 200);
            gridVentas.TabIndex = 9;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(238, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Caja Aeropuerto (Offline)";
            // 
            // cboVuelos
            // 
            cboVuelos.FormattingEnabled = true;
            cboVuelos.Location = new Point(35, 109);
            cboVuelos.Name = "cboVuelos";
            cboVuelos.Size = new Size(121, 23);
            cboVuelos.TabIndex = 12;
            // 
            // NumeroAsientos
            // 
            NumeroAsientos.AutoSize = true;
            NumeroAsientos.Location = new Point(547, 60);
            NumeroAsientos.Name = "NumeroAsientos";
            NumeroAsientos.Size = new Size(52, 15);
            NumeroAsientos.TabIndex = 10;
            NumeroAsientos.Text = "Asientos";
            // 
            // cboAsiento
            // 
            cboAsiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAsiento.FormattingEnabled = true;
            cboAsiento.Location = new Point(547, 80);
            cboAsiento.Name = "cboAsiento";
            cboAsiento.Size = new Size(121, 23);
            cboAsiento.TabIndex = 13;
            // 
            // btnCorte
            // 
            btnCorte.Location = new Point(400, 130);
            btnCorte.Name = "btnCorte";
            btnCorte.Size = new Size(149, 40);
            btnCorte.TabIndex = 14;
            btnCorte.Text = " Corte de Caja";
            btnCorte.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 450);
            Controls.Add(btnCorte);
            Controls.Add(cboAsiento);
            Controls.Add(cboVuelos);
            Controls.Add(NumeroAsientos);
            Controls.Add(gridVentas);
            Controls.Add(btnSync);
            Controls.Add(btnVender);
            Controls.Add(numMonto);
            Controls.Add(lblMonto);
            Controls.Add(txtDocumento);
            Controls.Add(lblDocumento);
            Controls.Add(txtPasajero);
            Controls.Add(lblPasajero);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Sistema Caja";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numMonto).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPasajero;
        private System.Windows.Forms.TextBox txtPasajero;
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.TextBox txtDocumento;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown numMonto;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.Button btnSync;
        private System.Windows.Forms.DataGridView gridVentas;
        private ComboBox cboVuelos;
        private Label NumeroAsientos;
        private ComboBox cboAsiento;
        private Button btnCorte;
    }
}