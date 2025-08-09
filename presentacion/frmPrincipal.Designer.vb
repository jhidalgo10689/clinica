<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrincipal
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label1 = New Label()
        btnMinimizar = New PictureBox()
        btnMaximizar = New PictureBox()
        btnSalir = New PictureBox()
        Panel2 = New Panel()
        Panel4 = New Panel()
        PictureBox6 = New PictureBox()
        lblDesconectarse = New Label()
        PictureBox5 = New PictureBox()
        lblConsultarCita = New Label()
        PictureBox4 = New PictureBox()
        lblAgendarCita = New Label()
        PictureBox2 = New PictureBox()
        lblConsultaUsuario = New Label()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        Panel3 = New Panel()
        PictureBox3 = New PictureBox()
        lblTipoUsuario = New Label()
        lblCorreo = New Label()
        lblUsuario = New Label()
        pnlMostrar = New Panel()
        Panel1.SuspendLayout()
        CType(btnMinimizar, ComponentModel.ISupportInitialize).BeginInit()
        CType(btnMaximizar, ComponentModel.ISupportInitialize).BeginInit()
        CType(btnSalir, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel4.SuspendLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(22), CByte(66), CByte(91))
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(btnMinimizar)
        Panel1.Controls.Add(btnMaximizar)
        Panel1.Controls.Add(btnSalir)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1146, 50)
        Panel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = Color.White
        Label1.Location = New Point(12, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(87, 15)
        Label1.TabIndex = 4
        Label1.Text = "Menú Principal"
        ' 
        ' btnMinimizar
        ' 
        btnMinimizar.Dock = DockStyle.Right
        btnMinimizar.Image = My.Resources.Resources.minimizar
        btnMinimizar.Location = New Point(960, 0)
        btnMinimizar.Name = "btnMinimizar"
        btnMinimizar.Size = New Size(62, 50)
        btnMinimizar.SizeMode = PictureBoxSizeMode.StretchImage
        btnMinimizar.TabIndex = 2
        btnMinimizar.TabStop = False
        ' 
        ' btnMaximizar
        ' 
        btnMaximizar.Dock = DockStyle.Right
        btnMaximizar.Image = My.Resources.Resources.pestanas
        btnMaximizar.Location = New Point(1022, 0)
        btnMaximizar.Name = "btnMaximizar"
        btnMaximizar.Size = New Size(62, 50)
        btnMaximizar.SizeMode = PictureBoxSizeMode.StretchImage
        btnMaximizar.TabIndex = 1
        btnMaximizar.TabStop = False
        ' 
        ' btnSalir
        ' 
        btnSalir.Dock = DockStyle.Right
        btnSalir.Image = My.Resources.Resources.cerrar
        btnSalir.Location = New Point(1084, 0)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(62, 50)
        btnSalir.SizeMode = PictureBoxSizeMode.StretchImage
        btnSalir.TabIndex = 0
        btnSalir.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Panel4)
        Panel2.Controls.Add(PictureBox5)
        Panel2.Controls.Add(lblConsultarCita)
        Panel2.Controls.Add(PictureBox4)
        Panel2.Controls.Add(lblAgendarCita)
        Panel2.Controls.Add(PictureBox2)
        Panel2.Controls.Add(lblConsultaUsuario)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(Panel3)
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 50)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(246, 604)
        Panel2.TabIndex = 1
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(25), CByte(124), CByte(165))
        Panel4.Controls.Add(PictureBox6)
        Panel4.Controls.Add(lblDesconectarse)
        Panel4.Dock = DockStyle.Bottom
        Panel4.Location = New Point(0, 560)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(246, 44)
        Panel4.TabIndex = 11
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = My.Resources.Resources.cerrar_sesion
        PictureBox6.Location = New Point(0, 3)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(41, 34)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 9
        PictureBox6.TabStop = False
        ' 
        ' lblDesconectarse
        ' 
        lblDesconectarse.AutoSize = True
        lblDesconectarse.ForeColor = Color.White
        lblDesconectarse.Location = New Point(47, 16)
        lblDesconectarse.Name = "lblDesconectarse"
        lblDesconectarse.Size = New Size(83, 15)
        lblDesconectarse.TabIndex = 10
        lblDesconectarse.Text = "Desconectarse"
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = My.Resources.Resources.busqueda
        PictureBox5.Location = New Point(12, 281)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(41, 34)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 7
        PictureBox5.TabStop = False
        ' 
        ' lblConsultarCita
        ' 
        lblConsultarCita.AutoSize = True
        lblConsultarCita.Location = New Point(59, 291)
        lblConsultarCita.Name = "lblConsultarCita"
        lblConsultarCita.Size = New Size(82, 15)
        lblConsultarCita.TabIndex = 8
        lblConsultarCita.Text = "Consultar Cita"
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = My.Resources.Resources.calendario__1_
        PictureBox4.Location = New Point(12, 229)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(41, 34)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 5
        PictureBox4.TabStop = False
        ' 
        ' lblAgendarCita
        ' 
        lblAgendarCita.AutoSize = True
        lblAgendarCita.Location = New Point(59, 239)
        lblAgendarCita.Name = "lblAgendarCita"
        lblAgendarCita.Size = New Size(76, 15)
        lblAgendarCita.TabIndex = 6
        lblAgendarCita.Text = "Agendar Cita"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.busqueda
        PictureBox2.Location = New Point(12, 176)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(41, 34)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' lblConsultaUsuario
        ' 
        lblConsultaUsuario.AutoSize = True
        lblConsultaUsuario.Location = New Point(59, 186)
        lblConsultaUsuario.Name = "lblConsultaUsuario"
        lblConsultaUsuario.Size = New Size(101, 15)
        lblConsultaUsuario.TabIndex = 4
        lblConsultaUsuario.Text = "Consultar Usuario"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.nueva_cuenta
        PictureBox1.Location = New Point(12, 121)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(41, 34)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(59, 131)
        Label2.Name = "Label2"
        Label2.Size = New Size(92, 15)
        Label2.TabIndex = 2
        Label2.Text = "Agregar Usuario"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(25), CByte(124), CByte(165))
        Panel3.Controls.Add(PictureBox3)
        Panel3.Controls.Add(lblTipoUsuario)
        Panel3.Controls.Add(lblCorreo)
        Panel3.Controls.Add(lblUsuario)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(0, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(246, 94)
        Panel3.TabIndex = 0
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.usuario
        PictureBox3.Location = New Point(3, 12)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(90, 65)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 3
        PictureBox3.TabStop = False
        ' 
        ' lblTipoUsuario
        ' 
        lblTipoUsuario.AutoSize = True
        lblTipoUsuario.ForeColor = Color.White
        lblTipoUsuario.Location = New Point(99, 62)
        lblTipoUsuario.Name = "lblTipoUsuario"
        lblTipoUsuario.Size = New Size(41, 15)
        lblTipoUsuario.TabIndex = 2
        lblTipoUsuario.Text = "Label1"
        ' 
        ' lblCorreo
        ' 
        lblCorreo.AutoSize = True
        lblCorreo.ForeColor = Color.White
        lblCorreo.Location = New Point(99, 36)
        lblCorreo.Name = "lblCorreo"
        lblCorreo.Size = New Size(41, 15)
        lblCorreo.TabIndex = 1
        lblCorreo.Text = "Label1"
        ' 
        ' lblUsuario
        ' 
        lblUsuario.AutoSize = True
        lblUsuario.ForeColor = Color.White
        lblUsuario.Location = New Point(99, 12)
        lblUsuario.Name = "lblUsuario"
        lblUsuario.Size = New Size(41, 15)
        lblUsuario.TabIndex = 0
        lblUsuario.Text = "Label1"
        ' 
        ' pnlMostrar
        ' 
        pnlMostrar.BackgroundImage = My.Resources.Resources.Diseñar_un_logo_con_
        pnlMostrar.BackgroundImageLayout = ImageLayout.Stretch
        pnlMostrar.Dock = DockStyle.Fill
        pnlMostrar.Location = New Point(246, 50)
        pnlMostrar.Name = "pnlMostrar"
        pnlMostrar.Size = New Size(900, 604)
        pnlMostrar.TabIndex = 2
        ' 
        ' frmPrincipal
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(129), CByte(195), CByte(215))
        ClientSize = New Size(1146, 654)
        Controls.Add(pnlMostrar)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmPrincipal"
        Opacity = 0.85R
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmPrincipal"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(btnMinimizar, ComponentModel.ISupportInitialize).EndInit()
        CType(btnMaximizar, ComponentModel.ISupportInitialize).EndInit()
        CType(btnSalir, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnMaximizar As PictureBox
    Friend WithEvents btnSalir As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblUsuario As Label
    Friend WithEvents pnlMostrar As Panel
    Friend WithEvents lblTipoUsuario As Label
    Friend WithEvents lblCorreo As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnMinimizar As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblConsultaUsuario As Label
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents lblConsultarCita As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents lblAgendarCita As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents lblDesconectarse As Label
    Friend WithEvents Panel4 As Panel
End Class
