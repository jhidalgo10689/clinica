Imports soporte

Public Class frmPrincipal

    Private frmn As Form = Nothing
    Private Sub frmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblUsuario.Text = "" & usuarioActivo.ususario
        lblCorreo.Text = "" & usuarioActivo.correo
        lblTipoUsuario.Text = "" & usuarioActivo.tipoUsuario

    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click

        If MessageBox.Show("¿Desea salir de la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If

    End Sub

    Private Sub btnMaximizar_Click(sender As Object, e As EventArgs) Handles btnMaximizar.Click


        If Me.WindowState = FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Normal
        Else
            Me.WindowState = FormWindowState.Maximized
        End If


    End Sub

    Private Sub btnMinimizar_Click(sender As Object, e As EventArgs) Handles btnMinimizar.Click

        Me.WindowState = FormWindowState.Minimized

    End Sub

    Private Sub gbAgregarUsuario_Enter(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

        abrirFrm(New frmRegistroUsuarios)

    End Sub

    Private Sub abrirFrm(frm As Form)

        If frmn IsNot Nothing Then
            frmn.Close()
        End If
        frmn = frm
        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        pnlMostrar.Controls.Add(frm)
        pnlMostrar.Tag = frm
        frm.BringToFront()
        frm.Show()

    End Sub


End Class