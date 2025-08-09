Imports BLL
Imports System.Runtime.InteropServices
Imports System.Security.criptography
Imports System.Security.Cryptography

Public Class frmLogin
    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click

        If MessageBox.Show("¿Desea salir de la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If

    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click

        Dim usuarioBLL As New usuarioBLL()
        Dim validaLogin = usuarioBLL.loggin(txtUsuario.Text, txtPassword.Text)

        If String.IsNullOrEmpty(txtUsuario.Text) Or String.IsNullOrEmpty(txtPassword.Text) Then
            MessageBox.Show("Debe ingresar un usuario y una contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsuario.Focus()
        ElseIf validaLogin Then
            MessageBox.Show("Bienvenido", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Aquí puedes abrir el formulario principal de la aplicación
            Dim frmPrincipal As New frmPrincipal()
            frmPrincipal.Show()
            Me.Hide() ' Oculta el formulario de login
        Else
            MessageBox.Show("Usuario o contraseña incorrectos", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsuario.Clear()
            txtPassword.Clear()
            txtUsuario.Focus()
        End If



        limpiar()

    End Sub

    Private Sub txtUsuario_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsuario.KeyPress

        If e.KeyChar = ChrW(Keys.Enter) Then
            txtPassword.Focus()
            SendKeys.Send("{TAB}")
        End If

    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtUsuario.Focus()

    End Sub

    Private Sub txtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPassword.KeyPress

        If e.KeyChar = ChrW(Keys.Enter) Then
            btnIngresar.Focus()
            SendKeys.Send("{TAB}")
        End If

    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click

        If MessageBox.Show("¿Desea salir de la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If

    End Sub

    Private Sub btnMinimizar_Click(sender As Object, e As EventArgs) Handles btnMinimizar.Click

        Me.WindowState = FormWindowState.Minimized

    End Sub
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub

    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(hWnd As IntPtr, wMsg As Integer, wParam As Integer, lParam As Integer)
    End Sub

    Private Sub pnlTitulo_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlTitulo.MouseMove

        ReleaseCapture()
        SendMessage(Me.Handle, &H112, &HF012, 0)

    End Sub

    Private Sub frmLogin_MouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove

        ReleaseCapture()
        SendMessage(Me.Handle, &H112, &HF012, 0)

    End Sub

    Public Sub limpiar()
        txtUsuario.Clear()
        txtPassword.Clear()
        txtUsuario.Focus()
    End Sub

    Private Function hashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function
End Class
