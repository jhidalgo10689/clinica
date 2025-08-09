<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRegistroUsuarios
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
        Label2 = New Label()
        txtIdentificacion = New TextBox()
        rbMasculino = New RadioButton()
        btnRegresar = New Button()
        cmbTipoUsuario = New ComboBox()
        dgvMostar = New DataGridView()
        txtNombre1 = New TextBox()
        Label3 = New Label()
        txtNombre2 = New TextBox()
        Label4 = New Label()
        txtApellido1 = New TextBox()
        Label5 = New Label()
        txtApellido2 = New TextBox()
        Label6 = New Label()
        rbFemenino = New RadioButton()
        txtEdad = New TextBox()
        Label7 = New Label()
        txtCorreo = New TextBox()
        btnGuardar = New Button()
        Label8 = New Label()
        txtTelefono = New TextBox()
        Label9 = New Label()
        dtpFechaNacimiento = New DateTimePicker()
        Label10 = New Label()
        txtUsuario = New TextBox()
        Label11 = New Label()
        txtPassword = New TextBox()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        cmbTipoSangre = New ComboBox()
        txtDireccion = New TextBox()
        Label15 = New Label()
        txtContactoEmergencia = New TextBox()
        Label16 = New Label()
        Panel1.SuspendLayout()
        CType(dgvMostar, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(22), CByte(66), CByte(91))
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(900, 50)
        Panel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = Color.White
        Label1.Location = New Point(12, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(98, 15)
        Label1.TabIndex = 0
        Label1.Text = "Registro Usuarios"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 78)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 15)
        Label2.TabIndex = 1
        Label2.Text = "Identificación:"
        ' 
        ' txtIdentificacion
        ' 
        txtIdentificacion.Location = New Point(97, 75)
        txtIdentificacion.Name = "txtIdentificacion"
        txtIdentificacion.Size = New Size(141, 23)
        txtIdentificacion.TabIndex = 2
        ' 
        ' rbMasculino
        ' 
        rbMasculino.AutoSize = True
        rbMasculino.Location = New Point(678, 142)
        rbMasculino.Name = "rbMasculino"
        rbMasculino.Size = New Size(80, 19)
        rbMasculino.TabIndex = 3
        rbMasculino.TabStop = True
        rbMasculino.Text = "Masculino"
        rbMasculino.UseVisualStyleBackColor = True
        ' 
        ' btnRegresar
        ' 
        btnRegresar.Location = New Point(813, 199)
        btnRegresar.Name = "btnRegresar"
        btnRegresar.Size = New Size(75, 23)
        btnRegresar.TabIndex = 4
        btnRegresar.Text = "Regresar"
        btnRegresar.UseVisualStyleBackColor = True
        ' 
        ' cmbTipoUsuario
        ' 
        cmbTipoUsuario.FormattingEnabled = True
        cmbTipoUsuario.Items.AddRange(New Object() {"Administrador", "Usuario"})
        cmbTipoUsuario.Location = New Point(751, 72)
        cmbTipoUsuario.Name = "cmbTipoUsuario"
        cmbTipoUsuario.Size = New Size(137, 23)
        cmbTipoUsuario.TabIndex = 5
        ' 
        ' dgvMostar
        ' 
        dgvMostar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMostar.Dock = DockStyle.Bottom
        dgvMostar.Location = New Point(0, 252)
        dgvMostar.Name = "dgvMostar"
        dgvMostar.Size = New Size(900, 352)
        dgvMostar.TabIndex = 6
        ' 
        ' txtNombre1
        ' 
        txtNombre1.Location = New Point(83, 109)
        txtNombre1.Name = "txtNombre1"
        txtNombre1.Size = New Size(141, 23)
        txtNombre1.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 117)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 15)
        Label3.TabIndex = 7
        Label3.Text = "1° Nombre:"
        ' 
        ' txtNombre2
        ' 
        txtNombre2.Location = New Point(301, 109)
        txtNombre2.Name = "txtNombre2"
        txtNombre2.Size = New Size(141, 23)
        txtNombre2.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(230, 117)
        Label4.Name = "Label4"
        Label4.Size = New Size(68, 15)
        Label4.TabIndex = 9
        Label4.Text = "2° Nombre:"
        ' 
        ' txtApellido1
        ' 
        txtApellido1.Location = New Point(519, 109)
        txtApellido1.Name = "txtApellido1"
        txtApellido1.Size = New Size(141, 23)
        txtApellido1.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(448, 112)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 15)
        Label5.TabIndex = 11
        Label5.Text = "1° Apellido:"
        ' 
        ' txtApellido2
        ' 
        txtApellido2.Location = New Point(737, 112)
        txtApellido2.Name = "txtApellido2"
        txtApellido2.Size = New Size(151, 23)
        txtApellido2.TabIndex = 14
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(666, 112)
        Label6.Name = "Label6"
        Label6.Size = New Size(68, 15)
        Label6.TabIndex = 13
        Label6.Text = "2° Apellido:"
        ' 
        ' rbFemenino
        ' 
        rbFemenino.AutoSize = True
        rbFemenino.Location = New Point(781, 142)
        rbFemenino.Name = "rbFemenino"
        rbFemenino.Size = New Size(78, 19)
        rbFemenino.TabIndex = 15
        rbFemenino.TabStop = True
        rbFemenino.Text = "Femenino"
        rbFemenino.UseVisualStyleBackColor = True
        ' 
        ' txtEdad
        ' 
        txtEdad.Location = New Point(83, 138)
        txtEdad.Name = "txtEdad"
        txtEdad.Size = New Size(141, 23)
        txtEdad.TabIndex = 19
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(12, 141)
        Label7.Name = "Label7"
        Label7.Size = New Size(36, 15)
        Label7.TabIndex = 18
        Label7.Text = "Edad:"
        ' 
        ' txtCorreo
        ' 
        txtCorreo.Location = New Point(301, 138)
        txtCorreo.Name = "txtCorreo"
        txtCorreo.Size = New Size(141, 23)
        txtCorreo.TabIndex = 17
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Location = New Point(732, 199)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(75, 23)
        btnGuardar.TabIndex = 20
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(230, 141)
        Label8.Name = "Label8"
        Label8.Size = New Size(46, 15)
        Label8.TabIndex = 16
        Label8.Text = "Correo:"
        ' 
        ' txtTelefono
        ' 
        txtTelefono.Location = New Point(519, 138)
        txtTelefono.Name = "txtTelefono"
        txtTelefono.Size = New Size(141, 23)
        txtTelefono.TabIndex = 22
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(448, 141)
        Label9.Name = "Label9"
        Label9.Size = New Size(56, 15)
        Label9.TabIndex = 21
        Label9.Text = "Teléfono:"
        ' 
        ' dtpFechaNacimiento
        ' 
        dtpFechaNacimiento.Location = New Point(124, 167)
        dtpFechaNacimiento.Name = "dtpFechaNacimiento"
        dtpFechaNacimiento.Size = New Size(200, 23)
        dtpFechaNacimiento.TabIndex = 23
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(12, 167)
        Label10.Name = "Label10"
        Label10.Size = New Size(106, 15)
        Label10.TabIndex = 24
        Label10.Text = "Fecha Nacimiento:"
        ' 
        ' txtUsuario
        ' 
        txtUsuario.Location = New Point(301, 72)
        txtUsuario.Name = "txtUsuario"
        txtUsuario.Size = New Size(141, 23)
        txtUsuario.TabIndex = 26
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(244, 78)
        Label11.Name = "Label11"
        Label11.Size = New Size(50, 15)
        Label11.TabIndex = 25
        Label11.Text = "Usuario:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(521, 72)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(141, 23)
        txtPassword.TabIndex = 28
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(448, 75)
        Label12.Name = "Label12"
        Label12.Size = New Size(67, 15)
        Label12.TabIndex = 27
        Label12.Text = "Contraseña"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(668, 75)
        Label13.Name = "Label13"
        Label13.Size = New Size(77, 15)
        Label13.TabIndex = 29
        Label13.Text = "Tipo Usuario:"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(330, 173)
        Label14.Name = "Label14"
        Label14.Size = New Size(88, 15)
        Label14.TabIndex = 30
        Label14.Text = "Tipo de sangre:"
        ' 
        ' cmbTipoSangre
        ' 
        cmbTipoSangre.FormattingEnabled = True
        cmbTipoSangre.Items.AddRange(New Object() {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"})
        cmbTipoSangre.Location = New Point(424, 170)
        cmbTipoSangre.Name = "cmbTipoSangre"
        cmbTipoSangre.Size = New Size(137, 23)
        cmbTipoSangre.TabIndex = 31
        ' 
        ' txtDireccion
        ' 
        txtDireccion.Location = New Point(633, 170)
        txtDireccion.Name = "txtDireccion"
        txtDireccion.Size = New Size(255, 23)
        txtDireccion.TabIndex = 33
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(567, 173)
        Label15.Name = "Label15"
        Label15.Size = New Size(60, 15)
        Label15.TabIndex = 32
        Label15.Text = "Dirección:"
        ' 
        ' txtContactoEmergencia
        ' 
        txtContactoEmergencia.Location = New Point(142, 196)
        txtContactoEmergencia.Name = "txtContactoEmergencia"
        txtContactoEmergencia.Size = New Size(182, 23)
        txtContactoEmergencia.TabIndex = 35
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(12, 199)
        Label16.Name = "Label16"
        Label16.Size = New Size(124, 15)
        Label16.TabIndex = 34
        Label16.Text = "Contacto Emergencia:"
        ' 
        ' frmRegistroUsuarios
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(129), CByte(195), CByte(215))
        ClientSize = New Size(900, 604)
        Controls.Add(txtContactoEmergencia)
        Controls.Add(Label16)
        Controls.Add(txtDireccion)
        Controls.Add(Label15)
        Controls.Add(cmbTipoSangre)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(txtPassword)
        Controls.Add(Label12)
        Controls.Add(txtUsuario)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(dtpFechaNacimiento)
        Controls.Add(txtTelefono)
        Controls.Add(Label9)
        Controls.Add(btnGuardar)
        Controls.Add(txtEdad)
        Controls.Add(Label7)
        Controls.Add(txtCorreo)
        Controls.Add(Label8)
        Controls.Add(rbFemenino)
        Controls.Add(txtApellido2)
        Controls.Add(Label6)
        Controls.Add(txtApellido1)
        Controls.Add(Label5)
        Controls.Add(txtNombre2)
        Controls.Add(Label4)
        Controls.Add(txtNombre1)
        Controls.Add(Label3)
        Controls.Add(dgvMostar)
        Controls.Add(cmbTipoUsuario)
        Controls.Add(btnRegresar)
        Controls.Add(rbMasculino)
        Controls.Add(txtIdentificacion)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmRegistroUsuarios"
        Text = "frmRegistroUsuarios"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(dgvMostar, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtIdentificacion As TextBox
    Friend WithEvents rbMasculino As RadioButton
    Friend WithEvents btnRegresar As Button
    Friend WithEvents cmbTipoUsuario As ComboBox
    Friend WithEvents dgvMostar As DataGridView
    Friend WithEvents txtNombre1 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNombre2 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtApellido1 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtApellido2 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents rbFemenino As RadioButton
    Friend WithEvents txtEdad As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCorreo As TextBox
    Friend WithEvents btnGuardar As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents dtpFechaNacimiento As DateTimePicker
    Friend WithEvents Label10 As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents cmbTipoSangre As ComboBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtContactoEmergencia As TextBox
    Friend WithEvents Label16 As Label
End Class
