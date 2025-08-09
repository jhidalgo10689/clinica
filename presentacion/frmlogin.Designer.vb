<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        lblUsuario = New Label()
        btnIngresar = New Button()
        lklCrearCuenta = New LinkLabel()
        txtUsuario = New TextBox()
        btnSalir = New Button()
        txtPassword = New TextBox()
        lblPassword = New Label()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        pnlTitulo = New Panel()
        btnMinimizar = New PictureBox()
        btnCerrar = New PictureBox()
        PictureBox2 = New PictureBox()
        Panel2 = New Panel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        pnlTitulo.SuspendLayout()
        CType(btnMinimizar, ComponentModel.ISupportInitialize).BeginInit()
        CType(btnCerrar, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblUsuario
        ' 
        lblUsuario.AutoSize = True
        lblUsuario.Location = New Point(87, 291)
        lblUsuario.Name = "lblUsuario"
        lblUsuario.Size = New Size(50, 15)
        lblUsuario.TabIndex = 0
        lblUsuario.Text = "Usuario:"
        ' 
        ' btnIngresar
        ' 
        btnIngresar.Location = New Point(87, 492)
        btnIngresar.Name = "btnIngresar"
        btnIngresar.Size = New Size(75, 23)
        btnIngresar.TabIndex = 1
        btnIngresar.Text = "Ingresar"
        btnIngresar.UseVisualStyleBackColor = True
        ' 
        ' lklCrearCuenta
        ' 
        lklCrearCuenta.AutoSize = True
        lklCrearCuenta.ForeColor = Color.White
        lklCrearCuenta.LinkColor = Color.White
        lklCrearCuenta.Location = New Point(171, 16)
        lklCrearCuenta.Name = "lklCrearCuenta"
        lklCrearCuenta.Size = New Size(76, 15)
        lklCrearCuenta.TabIndex = 2
        lklCrearCuenta.TabStop = True
        lklCrearCuenta.Text = "Crear Cuenta"
        ' 
        ' txtUsuario
        ' 
        txtUsuario.BackColor = Color.FromArgb(CByte(217), CByte(220), CByte(214))
        txtUsuario.BorderStyle = BorderStyle.None
        txtUsuario.Location = New Point(87, 322)
        txtUsuario.Name = "txtUsuario"
        txtUsuario.Size = New Size(262, 16)
        txtUsuario.TabIndex = 3
        ' 
        ' btnSalir
        ' 
        btnSalir.Location = New Point(267, 492)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(75, 23)
        btnSalir.TabIndex = 4
        btnSalir.Text = "Salir"
        btnSalir.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(217), CByte(220), CByte(214))
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Location = New Point(87, 430)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(255, 16)
        txtPassword.TabIndex = 6
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(87, 399)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(60, 15)
        lblPassword.TabIndex = 5
        lblPassword.Text = "Password:"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(24, 56)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(421, 222)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(22), CByte(66), CByte(91))
        Panel1.Controls.Add(pnlTitulo)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(457, 50)
        Panel1.TabIndex = 8
        ' 
        ' pnlTitulo
        ' 
        pnlTitulo.BackColor = Color.FromArgb(CByte(22), CByte(66), CByte(91))
        pnlTitulo.Controls.Add(btnMinimizar)
        pnlTitulo.Controls.Add(btnCerrar)
        pnlTitulo.Dock = DockStyle.Top
        pnlTitulo.Location = New Point(0, 0)
        pnlTitulo.Name = "pnlTitulo"
        pnlTitulo.Size = New Size(457, 50)
        pnlTitulo.TabIndex = 9
        ' 
        ' btnMinimizar
        ' 
        btnMinimizar.Image = My.Resources.Resources.minimizar
        btnMinimizar.Location = New Point(373, 0)
        btnMinimizar.Name = "btnMinimizar"
        btnMinimizar.Size = New Size(39, 44)
        btnMinimizar.SizeMode = PictureBoxSizeMode.StretchImage
        btnMinimizar.TabIndex = 1
        btnMinimizar.TabStop = False
        ' 
        ' btnCerrar
        ' 
        btnCerrar.Image = My.Resources.Resources.cerrar
        btnCerrar.Location = New Point(415, 0)
        btnCerrar.Name = "btnCerrar"
        btnCerrar.Size = New Size(39, 44)
        btnCerrar.SizeMode = PictureBoxSizeMode.StretchImage
        btnCerrar.TabIndex = 0
        btnCerrar.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.cerrar
        PictureBox2.Location = New Point(418, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(39, 44)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 0
        PictureBox2.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(22), CByte(66), CByte(91))
        Panel2.Controls.Add(lklCrearCuenta)
        Panel2.Dock = DockStyle.Bottom
        Panel2.Location = New Point(0, 639)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(457, 50)
        Panel2.TabIndex = 9
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(129), CByte(195), CByte(215))
        ClientSize = New Size(457, 689)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        Controls.Add(txtPassword)
        Controls.Add(lblPassword)
        Controls.Add(btnSalir)
        Controls.Add(txtUsuario)
        Controls.Add(btnIngresar)
        Controls.Add(lblUsuario)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmLogin"
        Opacity = 0.85R
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        pnlTitulo.ResumeLayout(False)
        CType(btnMinimizar, ComponentModel.ISupportInitialize).EndInit()
        CType(btnCerrar, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblUsuario As Label
    Friend WithEvents btnIngresar As Button
    Friend WithEvents lklCrearCuenta As LinkLabel
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents btnSalir As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlTitulo As Panel
    Friend WithEvents btnMinimizar As PictureBox
    Friend WithEvents btnCerrar As PictureBox
    Friend WithEvents PictureBox2 As PictureBox

End Class
