Imports Entidades
Imports BLL
Imports System.Security.Cryptography

Public Class frmRegistroUsuarios
    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click

        If MessageBox.Show("¿Desea regresar al menú principal?", "Regresar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
            frmPrincipal.Show()
        End If

    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        Dim persona = New persona()
        Dim usuario = New Usuario()
        Dim usuarioBLL As New usuarioBLL()

        Try

            If usuarioBLL.validarUsuario(txtPassword.Text) = False Then

                persona.identificacion = txtIdentificacion.Text
                persona.nombre1 = txtNombre1.Text
                persona.nombre2 = txtNombre2.Text
                persona.apellido1 = txtApellido1.Text
                persona.apellido2 = txtApellido2.Text
                persona.direccion = txtDireccion.Text
                persona.telefono = txtTelefono.Text
                persona.correo = txtCorreo.Text
                persona.edad = Convert.ToInt32(txtEdad.Text)
                If rbMasculino.Checked Then

                    persona.sexo = "Masculino"

                ElseIf rbFemenino.Checked Then

                    persona.sexo = "Femenino"

                End If
                persona.fecha_nacimiento = dtpFechaNacimiento.Value
                persona.tipo_sangre = cmbTipoSangre.SelectedItem.ToString()

                usuario.Nombre = txtUsuario.Text
                usuario.Password = hashPassword(txtPassword.Text)
                usuario.Correo = txtCorreo.Text
                usuario.TipoUsuario = cmbTipoUsuario.SelectedItem.ToString()

                usuarioBLL.registrarUsuario(usuario)

                persona.usuario_id = usuarioBLL.obtenerIDUsuario(txtUsuario.Text)

                Dim pBLL = New personaBLL()
                pBLL.registrarPersona(persona)

                MessageBox.Show("Registro guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

                dgvMostar.DataSource = pBLL.obtenerPersonas()

            Else

                MessageBox.Show("El nombre de usuario ya existe. Por favor, elija otro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtUsuario.Clear()
                txtUsuario.Focus()

            End If

        Catch
            MessageBox.Show("Ocurrió un error al guardar el registro. Por favor, intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try


    End Sub

    Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtIdentificacion.Text) OrElse
           String.IsNullOrWhiteSpace(txtNombre1.Text) OrElse
           String.IsNullOrWhiteSpace(txtApellido1.Text) OrElse
           String.IsNullOrWhiteSpace(txtDireccion.Text) OrElse
           String.IsNullOrWhiteSpace(txtTelefono.Text) OrElse
           String.IsNullOrWhiteSpace(txtCorreo.Text) OrElse
           String.IsNullOrWhiteSpace(txtEdad.Text) OrElse
           cmbTipoSangre.SelectedIndex = -1 Then
            MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Function hashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    Private Sub frmRegistroUsuarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim pBLL As New personaBLL()
        dgvMostar.DataSource = pBLL.obtenerPersonas()

    End Sub

    Public Sub LimpiarCampos()
        txtIdentificacion.Clear()
        txtNombre1.Clear()
        txtNombre2.Clear()
        txtApellido1.Clear()
        txtApellido2.Clear()
        txtDireccion.Clear()
        txtTelefono.Clear()
        txtCorreo.Clear()
        txtEdad.Clear()
        rbMasculino.Checked = False
        rbFemenino.Checked = False
        dtpFechaNacimiento.Value = DateTime.Now
        cmbTipoSangre.SelectedIndex = -1
        cmbTipoUsuario.SelectedIndex = -1
        txtUsuario.Clear()
        txtPassword.Clear()
    End Sub
End Class