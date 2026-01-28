Public Class LoginForm
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsuario.Text = "admin" And txtContraseña.Text = "12345" Then
            frmPrincipal.Show()
            Me.Hide()
        Else
            MessageBox.Show("Usuario o contraseña incorrectos", "Error",
MessageBoxButtons.OK, MessageBoxIcon.Error)
            MessageBox.Show("Intente de nuevo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtContraseña.Clear()
            txtContraseña.Focus()
        End If
    End Sub

    Private Sub txtContraseña_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtContraseña.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnLogin.PerformClick()
        End If
    End Sub
End Class
