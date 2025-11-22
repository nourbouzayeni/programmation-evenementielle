Public Class Form1
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvlistePatients.CellContentClick

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles lblDate.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblDate.Text = Date.Today.ToLongDateString()
        Me.BackColor = Color.Ivory

        ' Style pour le bouton Ajouter
        btnajouter.BackColor = Color.LawnGreen
        btnajouter.ForeColor = Color.White
        btnajouter.Font = New Font("Arial", 10, FontStyle.Bold)

        ' Style pour le bouton Annuler  
        Button2.BackColor = Color.Red
        Button2.ForeColor = Color.White
        Button2.Font = New Font("Arial", 10, FontStyle.Bold)
    End Sub

    Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter.Click
        ErrorProvider1.Clear()
        Dim A As Patient

        If String.IsNullOrWhiteSpace(nomtxt.Text) Then
            ErrorProvider1.SetError(nomtxt, "le nom est obligatoire")
            nomtxt.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(prenomtxt.Text) Then
            ErrorProvider1.SetError(prenomtxt, "le prenom invalide")
            prenomtxt.Focus()
            Return
        End If
        A.nom = nomtxt.Text.Trim()

        A.prenom = prenomtxt.Text.Trim()
        A.age = CInt(agetxt.Text)

        ajouterPatient(A)
        init()
        MAJ_DGV()
        MessageBox.Show("Patient ajouté avec succès!", "Succès",
                       MessageBoxButtons.OK, MessageBoxIcon.Information)
        Try

        Catch ex As Exception
            MessageBox.Show($"Erreur lors de l'ajout: {ex.Message}", "Erreur",
                       MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try




    End Sub
    Private Sub init()
        agetxt.ResetText()
        nomtxt.Clear()
        prenomtxt.Clear()
    End Sub
    Private Sub MAJ_DGV()
        dgvlistePatients.Rows.clear()
        For Each A As Patient In listePatients
            dgvlistePatients.Rows.Add(A.code, A.nom, A.prenom, A.code)
        Next
        dgvlistePatients.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue
        dgvlistePatients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvlistePatients.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)

        dgvlistePatients.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue
        Try
        Catch ex As Exception
            MessageBox.Show($"Erreur lors de la mise à jour de l'affichage: {ex.Message}", "Erreur")
        End Try
    End Sub

    Private Sub nomtxt_TextChanged(sender As Object, e As EventArgs) Handles nomtxt.TextChanged

    End Sub

    Private Sub nomtxt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles nomtxt.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso
            e.KeyChar <> " " Then
            e.Handled = True

        End If
    End Sub

    Private Sub prenomtxt_TextChanged(sender As Object, e As EventArgs) Handles prenomtxt.TextChanged

    End Sub

    Private Sub prenomtxt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles prenomtxt.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso
                   e.KeyChar <> " " Then
            e.Handled = True

        End If
    End Sub

    Private Sub btnajouter_MouseEnter(sender As Object, e As EventArgs) Handles btnajouter.MouseEnter
        btnajouter.BackColor = Color.MediumSeaGreen
        btnajouter.Cursor = Cursors.Hand
    End Sub

    Private Sub btnajouter_MouseLeave(sender As Object, e As EventArgs) Handles btnajouter.MouseLeave
        btnajouter.BackColor = Color.LawnGreen
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not String.IsNullOrWhiteSpace(nomtxt.Text) OrElse
      Not String.IsNullOrWhiteSpace(prenomtxt.Text) OrElse
      Not String.IsNullOrWhiteSpace(agetxt.Text) Then

            Dim result As DialogResult = MessageBox.Show(
                "Voulez-vous vraiment annuler ? Les données non sauvegardées seront perdues.",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If result = DialogResult.No Then
                Return
            End If
        End If

        init()
        ErrorProvider1.Clear()
        nomtxt.Focus()
    End Sub

    Private Sub Button2_MouseEnter(sender As Object, e As EventArgs) Handles Button2.MouseEnter
        Button2.BackColor = Color.RosyBrown
        Button2.Cursor = Cursors.Hand
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.BackColor = Color.Red
    End Sub
End Class

